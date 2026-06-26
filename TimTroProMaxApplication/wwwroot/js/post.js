document.addEventListener('DOMContentLoaded', () => {
    const steps = ['1', '2', '3'];
    let current = 1;
    const prevBtn = document.getElementById('prevStep');
    const nextBtn = document.getElementById('nextStep');

    function updateSteps() {
        console.log(`Updating to step ${current}`);
        document.querySelectorAll('.step')
            .forEach(s => s.classList.toggle('active', s.dataset.step == current));
        document.querySelectorAll('.step-content')
            .forEach(c => c.classList.toggle('hidden', c.id !== `step-${current}`));
        prevBtn.disabled = current === 1;
        // Ẩn thanh điều hướng chính khi ở bước 3 (review), dùng nút riêng
        const mainNav = document.getElementById('mainNav');
        const reviewNav = document.getElementById('reviewActions');
        
        if (mainNav) {
            mainNav.style.display = current === 3 ? 'none' : 'block';
            console.log(`Step ${current}: Main nav display = ${mainNav.style.display}`);
        }
        
        if (reviewNav) {
            reviewNav.style.display = current === 3 ? 'flex' : 'none';
            console.log(`Step ${current}: Review nav display = ${reviewNav.style.display}`);
        }
        nextBtn.textContent = 'Tiếp';
    }

    prevBtn.addEventListener('click', () => { if (current > 1) { current--; updateSteps(); } });
    nextBtn.addEventListener('click', () => {
        if (current < 3) {
            current++;
            console.log(`Next button clicked, moving to step ${current}`);
            if (current === 3) buildPreview();
            updateSteps();
        }
    });

    // ==== Image Upload (support click + drag&drop + keep FileList in input) ====
    const selectImages = document.getElementById('selectImages');
    const imageInput = document.getElementById('imageInput');
    const gallery = document.getElementById('gallery');
    const uploadArea = document.getElementById('uploadArea');
    const files = []; // {file, objectUrl, cloudinaryUrl, publicId, isUploading}

    if (selectImages) selectImages.addEventListener('click', () => imageInput.click());

    if (imageInput) {
        imageInput.addEventListener('change', (e) => {
            handleFiles(e.target.files);
            syncInputFileList();
        });
    }

    if (uploadArea) {
        ['dragenter', 'dragover'].forEach(evt => uploadArea.addEventListener(evt, (e) => {
            e.preventDefault(); e.stopPropagation(); uploadArea.classList.add('drag');
        }));
        ['dragleave', 'drop'].forEach(evt => uploadArea.addEventListener(evt, (e) => {
            e.preventDefault(); e.stopPropagation(); uploadArea.classList.remove('drag');
        }));
        uploadArea.addEventListener('drop', (e) => {
            handleFiles(e.dataTransfer.files);
            syncInputFileList();
        });
    }

    function handleFiles(list) {
        Array.from(list).forEach(f => {
            if (!f.type.startsWith('image/')) return;
            if (files.length >= 12) return;
            if (f.size > 3 * 1024 * 1024) return; // ignore >3MB
            
            const fileObj = { 
                file: f, 
                objectUrl: URL.createObjectURL(f),
                cloudinaryUrl: null,
                publicId: null,
                isUploading: false
            };
            files.push(fileObj);
            
            // Upload to Cloudinary immediately
            uploadToCloudinary(fileObj);
        });
        renderGallery();
    }

    function syncInputFileList() {
        if (!imageInput) return;
        const dt = new DataTransfer();
        files.forEach(f => dt.items.add(f.file));
        imageInput.files = dt.files;
    }

    function renderGallery() {
        if (!gallery) return;
        gallery.innerHTML = files.map((f, idx) => `
      <div class="gallery-item ${f.isUploading ? 'uploading' : ''} ${f.uploadError ? 'error' : ''}">
        <img src="${f.cloudinaryUrl || f.objectUrl}" alt="img-${idx}">
        ${f.isUploading ? '<div class="upload-progress">Đang upload...</div>' : ''}
        ${f.uploadError ? `<div class="upload-error">Lỗi: ${f.uploadError}</div>` : ''}
        <button type="button" class="remove" data-idx="${idx}" ${f.isUploading ? 'disabled' : ''}>X</button>
        ${f.uploadError ? `<button type="button" class="retry" data-idx="${idx}">Thử lại</button>` : ''}
      </div>`).join('');
        
        gallery.querySelectorAll('.remove').forEach(btn => btn.addEventListener('click', () => {
            const i = parseInt(btn.dataset.idx, 10);
            removeImage(i);
        }));
        
        gallery.querySelectorAll('.retry').forEach(btn => btn.addEventListener('click', () => {
            const i = parseInt(btn.dataset.idx, 10);
            retryUpload(i);
        }));
    }

    async function uploadToCloudinary(fileObj) {
        fileObj.isUploading = true;
        fileObj.uploadError = null;
        renderGallery();

        try {
            const formData = new FormData();
            formData.append('file', fileObj.file);

            const response = await fetch('/api/image/upload', {
                method: 'POST',
                body: formData,
                headers: {
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                }
            });

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}: ${response.statusText}`);
            }

            const result = await response.json();

            if (result.success) {
                fileObj.cloudinaryUrl = result.url;
                fileObj.publicId = result.publicId;
                fileObj.uploadError = null;
                // Clean up object URL immediately since we now have Cloudinary URL
                if (fileObj.objectUrl) {
                    URL.revokeObjectURL(fileObj.objectUrl);
                    fileObj.objectUrl = null;
                }
            } else {
                throw new Error(result.error || 'Upload failed');
            }
        } catch (error) {
            console.error('Upload error:', error);
            fileObj.uploadError = error.message;
            // Keep the object URL for preview even if upload fails
            // Don't cleanup objectURL here as user might want to retry
        } finally {
            fileObj.isUploading = false;
            renderGallery();
        }
    }

    async function retryUpload(index) {
        const fileObj = files[index];
        if (fileObj && !fileObj.isUploading) {
            await uploadToCloudinary(fileObj);
        }
    }

    async function removeImage(index) {
        const fileObj = files[index];
        
        // If image was uploaded to Cloudinary, delete it
        if (fileObj.publicId) {
            try {
                await fetch(`/api/image/delete/${fileObj.publicId}`, {
                    method: 'DELETE',
                    headers: {
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                    }
                });
            } catch (error) {
                console.error('Error deleting from Cloudinary:', error);
            }
        }

        // Clean up object URL if exists
        if (fileObj.objectUrl) {
            URL.revokeObjectURL(fileObj.objectUrl);
        }

        files.splice(index, 1);
        renderGallery();
        syncInputFileList();
    }

    // ==== Preview Builder ====
    function buildPreview() {
        const form = document.getElementById('postForm');
        const fd = new FormData(form);
        const get = (k) => {
            const v = fd.get(k);
            return v == null ? '' : v.toString().trim();
        };

        // Field names (note: they are prefixed with Input.)
        const price = get('Input.Price');
        const title = get('Input.Title') || '(Chưa đặt tiêu đề)';
        const area = get('Input.Area');
        const street = get('Input.StreetAddress');
        const maxOcc = get('Input.MaxOccupants');
        const gender = get('Input.GenderPref');
        const desc = get('Input.Description');
        const electricity = get('Input.ElectricityPrice');
        const water = get('Input.WaterPrice');
        const internet = fd.get('Input.InternetIncluded') === 'true';
        const pet = fd.get('Input.PetAllowed') === 'true';
        const furnished = fd.get('Input.Furnished') === 'true';

        const provinceSelect = document.getElementById('provinceSelect');
        const wardSelect = document.getElementById('wardSelect');
        const provinceName = provinceSelect && provinceSelect.selectedIndex > 0
            ? provinceSelect.options[provinceSelect.selectedIndex].text
            : '';
        const wardName = wardSelect && wardSelect.selectedIndex > 0
            ? wardSelect.options[wardSelect.selectedIndex].text
            : '';

        const listingTypeSelect = form.querySelector('select[name="Input.ListingTypeId"]');
        const listingTypeName = listingTypeSelect && listingTypeSelect.selectedIndex >= 0
            ? listingTypeSelect.options[listingTypeSelect.selectedIndex].text
            : '';

        const addressLine = [street, wardName, provinceName].filter(Boolean).join(', ');

        // Amenities (many-to-many)
        const amenityLabels = [];
        form.querySelectorAll('input[name="Input.AmenityIds"]:checked').forEach(cb => {
            const label = cb.parentElement;
            if (label) amenityLabels.push(label.textContent.trim());
        });

        // Feature chips
        const chips = [];
        if (area) chips.push(`<span class="chip"><i class="fas fa-ruler-combined"></i> ${area} m²</span>`);
        if (maxOcc) chips.push(`<span class="chip"><i class="fas fa-users"></i> Tối đa ${maxOcc}</span>`);
        if (gender === 'M') chips.push('<span class="chip"><i class="fas fa-mars"></i> Nam</span>');
        if (gender === 'F') chips.push('<span class="chip"><i class="fas fa-venus"></i> Nữ</span>');
        if (internet) chips.push('<span class="chip"><i class="fas fa-wifi"></i> Internet</span>');
        if (pet) chips.push('<span class="chip"><i class="fas fa-paw"></i> Thú cưng</span>');
        if (furnished) chips.push('<span class="chip"><i class="fas fa-couch"></i> Nội thất</span>');
        if (electricity) chips.push(`<span class="chip"><i class="fas fa-bolt"></i> Điện ${electricity}</span>`);
        if (water) chips.push(`<span class="chip"><i class="fas fa-tint"></i> Nước ${water}</span>`);

        const firstImg = files[0]
            ? (files[0].cloudinaryUrl || files[0].objectUrl)
            : 'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=400&h=300&fit=crop';

        const preview = document.getElementById('preview');
        if (!preview) return;

        preview.innerHTML = `
      <style>
        .preview-card { display:flex; gap:18px; background:#fff; border:1px solid #e5e7eb; border-radius:10px; padding:18px; }
        .preview-card img { width:300px; height:220px; object-fit:cover; border-radius:8px; }
        .preview-title { margin:0 0 6px; font-size:20px; font-weight:600; line-height:1.3; }
        .preview-price { font-size:22px; font-weight:700; color:#dc2626; margin-bottom:6px; }
        .preview-address { font-size:14px; color:#555; margin-bottom:10px; display:flex; gap:6px; align-items:center; }
        .chip { display:inline-flex; align-items:center; gap:4px; background:#f1f5f9; color:#334155; padding:4px 10px; border-radius:20px; font-size:12px; font-weight:500; }
        .chip i { font-size:12px; }
        .chip-group { display:flex; flex-wrap:wrap; gap:8px; margin-bottom:12px; }
        .amenities { display:flex; flex-wrap:wrap; gap:6px; margin-top:4px; }
        .amenities span { background:#eef2ff; color:#4338ca; font-size:11px; padding:4px 8px; border-radius:14px; }
        .preview-desc { font-size:14px; color:#444; line-height:1.5; margin-top:8px; white-space:pre-wrap; }
        .preview-meta { font-size:12px; color:#6b7280; margin-bottom:4px; }
      </style>
      <div class="preview-card">
        <div class="preview-media">
          <img src="${firstImg}" alt="Hình đại diện">
        </div>
        <div class="preview-body">
          <div class="preview-price">${price ? price : '—'}  / tháng</div>
          <h2 class="preview-title">${escapeHtml(title)}</h2>
          <div class="preview-meta">
            ${listingTypeName ? `<span>${escapeHtml(listingTypeName)}</span>` : ''}
          </div>
          <div class="preview-address"><i class="fas fa-map-marker-alt"></i><span>${escapeHtml(addressLine || '(Chưa nhập địa chỉ)')}</span></div>
          <div class="chip-group">
            ${chips.join('')}
          </div>
          ${amenityLabels.length
                ? `<div><strong style="font-size:13px;">Tiện nghi thêm:</strong>
                 <div class="amenities">
                   ${amenityLabels.map(a => `<span>${escapeHtml(a)}</span>`).join('')}
                 </div>
               </div>`
                : ''
            }
          <div class="preview-desc">${escapeHtml(desc || '').substring(0, 600)}</div>
        </div>
      </div>
    `;
    }

    function escapeHtml(str) {
        return str
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    // Payment step buttons (still simple)
    const backToEdit = document.getElementById('backToEdit');
    if (backToEdit) backToEdit.addEventListener('click', () => { current = 2; updateSteps(); });

    // Complete post button
    const confirmPost = document.getElementById('confirmPost');
    if (confirmPost) {
        confirmPost.addEventListener('click', (e) => {
            e.preventDefault();
            handlePostSubmission();
        });
    }

    // Handle post submission
    function handlePostSubmission() {
        const form = document.getElementById('postForm');
        if (!form) return;

        // Show loading state
        const originalText = confirmPost.textContent;
        confirmPost.textContent = 'Đang đăng bài...';
        confirmPost.disabled = true;

        // Validate required fields
        const requiredFields = [
            'Input.Title',
            'Input.Price',
            'Input.Area',
            'Input.StreetAddress',
            'Input.MaxOccupants',
            'Input.Description'
        ];

        let isValid = true;
        const errors = [];

        requiredFields.forEach(fieldName => {
            const field = form.querySelector(`[name="${fieldName}"]`);
            if (!field || !field.value.trim()) {
                isValid = false;
                const label = form.querySelector(`label[for="${field.id}"]`) || 
                             field.closest('.form-group')?.querySelector('label');
                errors.push(`${label ? label.textContent : fieldName}: Bắt buộc nhập`);
            }
        });

        // Check if at least one image is selected and uploaded
        if (files.length === 0) {
            isValid = false;
            errors.push('Vui lòng chọn ít nhất một hình ảnh');
        } else {
            // Check if any images are still uploading
            const stillUploading = files.some(f => f.isUploading);
            if (stillUploading) {
                isValid = false;
                errors.push('Vui lòng đợi upload ảnh hoàn tất');
            }
            
            // Check if any images failed to upload
            const failedUploads = files.filter(f => !f.isUploading && !f.cloudinaryUrl);
            if (failedUploads.length > 0) {
                isValid = false;
                errors.push(`${failedUploads.length} ảnh upload thất bại. Vui lòng thử lại hoặc xóa ảnh lỗi`);
            }
            
            // Check if we have at least one successfully uploaded image
            const successfulUploads = files.filter(f => f.cloudinaryUrl);
            if (successfulUploads.length === 0) {
                isValid = false;
                errors.push('Không có ảnh nào upload thành công');
            }
        }

        if (!isValid) {
            alert('Vui lòng điền đầy đủ thông tin bắt buộc:\n' + errors.join('\n'));
            confirmPost.textContent = originalText;
            confirmPost.disabled = false;
            return;
        }

        // Add form submission event listener to handle response
        form.addEventListener('submit', function(e) {
            // The form will be submitted normally, but we can add additional handling here if needed
            console.log('Form is being submitted...');
        });

        // Set Cloudinary URLs before submitting
        const cloudinaryUrls = files
            .filter(f => f.cloudinaryUrl)
            .map(f => f.cloudinaryUrl)
            .join(',');
        
        const cloudinaryInput = document.getElementById('cloudinaryUrls');
        if (cloudinaryInput) {
            cloudinaryInput.value = cloudinaryUrls;
        }

        // Submit the form
        form.submit();
    }

    // Khởi tạo: ẩn thanh điều hướng riêng ở bước 3
    const reviewNav = document.getElementById('reviewActions');
    if (reviewNav) {
        reviewNav.style.display = 'none';
        console.log('Initial: Review nav hidden');
    }
    
    // Khởi tạo: hiển thị thanh điều hướng chính
    const mainNav = document.getElementById('mainNav');
    if (mainNav) {
        mainNav.style.display = 'block';
        console.log('Initial: Main nav shown');
    }
    
    // Cleanup objectURLs when page unloads to prevent memory leaks
    window.addEventListener('beforeunload', () => {
        files.forEach(f => {
            if (f.objectUrl) {
                URL.revokeObjectURL(f.objectUrl);
                f.objectUrl = null;
            }
        });
    });
    
    // Cleanup objectURLs when navigating away from the page
    window.addEventListener('pagehide', () => {
        files.forEach(f => {
            if (f.objectUrl) {
                URL.revokeObjectURL(f.objectUrl);
                f.objectUrl = null;
            }
        });
    });
    
    updateSteps();
});