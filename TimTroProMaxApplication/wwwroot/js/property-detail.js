// Property Detail Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    // Initialize property detail page
    initializePropertyDetail();
    
    // Setup event listeners
    setupEventListeners();
    
    // Load property data
    loadPropertyData();
});

function initializePropertyDetail() {
    // Get property ID from URL
    const urlParams = new URLSearchParams(window.location.search);
    const propertyId = urlParams.get('id');
    
    if (propertyId) {
        console.log('Loading property ID:', propertyId);
        // Load property data based on ID
    }
}

function setupEventListeners() {
    // Contact form submission
    const contactForm = document.getElementById('contactForm');
    if (contactForm) {
        contactForm.addEventListener('submit', handleContactFormSubmit);
    }
    
    // Owner action buttons
    const ownerActionBtns = document.querySelectorAll('.owner-actions .btn');
    ownerActionBtns.forEach(btn => {
        btn.addEventListener('click', function() {
            const action = this.textContent.trim();
            handleOwnerAction(action);
        });
    });
    
    // Quick contact options
    const contactOptions = document.querySelectorAll('.contact-option');
    contactOptions.forEach(option => {
        option.addEventListener('click', function() {
            const contactType = this.querySelector('span').textContent.trim();
            handleQuickContact(contactType);
        });
    });
    
    // Related properties
    const relatedProperties = document.querySelectorAll('.related-property');
    relatedProperties.forEach(property => {
        property.addEventListener('click', function() {
            // Navigate to related property detail
            console.log('Navigate to related property');
        });
    });
}

function loadPropertyData() {
    // Mock property data - in real app, this would come from API
    const propertyData = {
        id: 1,
        title: 'Phòng trọ đẹp, gần trung tâm Q1',
        price: '2.5 triệu/tháng',
        location: '123 Đường Nguyễn Huệ, Quận 1, TP.HCM',
        area: '25m²',
        rooms: '1 phòng ngủ',
        bathrooms: '1 phòng tắm',
        floor: 'Tầng 3',
        postedDate: '2 giờ trước',
        views: 156,
        amenities: ['WiFi miễn phí', 'Máy lạnh', 'Chỗ để xe', 'Thang máy', 'Bảo vệ 24/7', 'Camera an ninh'],
        features: {
            bedrooms: '1 phòng',
            bathrooms: '1 phòng',
            area: '25m²',
            floor: 'Tầng 3',
            postedDate: '2 giờ trước',
            views: '156 lượt'
        },
        owner: {
            name: 'Anh Minh',
            avatar: 'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=60&h=60&fit=crop&crop=face',
            rating: 4.9,
            reviews: 23,
            phone: '0909 123 456'
        },
        images: [
            'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800&h=500&fit=crop',
            'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800&h=500&fit=crop',
            'https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800&h=500&fit=crop',
            'https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800&h=500&fit=crop',
            'https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800&h=500&fit=crop'
        ],
        description: `Phòng trọ đẹp, thoáng mát, gần trung tâm Quận 1. Phòng được trang bị đầy đủ nội thất hiện đại, phù hợp cho sinh viên và nhân viên văn phòng.

Đặc điểm nổi bật:
• Vị trí thuận lợi, gần các trường đại học và khu văn phòng
• Phòng rộng rãi, có cửa sổ thoáng mát
• Nội thất đầy đủ: giường, tủ quần áo, bàn học, ghế
• Khu vực chung có bếp, phòng giặt, sân phơi
• An ninh tốt, có camera và bảo vệ 24/7
• Gần các tiện ích: siêu thị, nhà thuốc, ngân hàng

Điều kiện thuê:
• Đặt cọc 1 tháng tiền nhà
• Hợp đồng tối thiểu 6 tháng
• Không chung chủ, tự do sinh hoạt
• Ưu tiên người thuê lâu dài`
    };
    
    // Update page content with property data
    updatePropertyContent(propertyData);
}

function updatePropertyContent(data) {
    // Update title
    document.title = `${data.title} - TimTro ProMax`;
    
    // Update property title
    const titleElement = document.querySelector('.property-title');
    if (titleElement) {
        titleElement.textContent = data.title;
    }
    
    // Update location
    const locationElement = document.querySelector('.property-location span');
    if (locationElement) {
        locationElement.textContent = data.location;
    }
    
    // Update price
    const priceElement = document.querySelector('.price-amount');
    if (priceElement) {
        priceElement.textContent = data.price;
    }
    
    // Update features
    updatePropertyFeatures(data.features);
    
    // Update amenities
    updateAmenities(data.amenities);
    
    // Update description
    updateDescription(data.description);
    
    // Update owner info
    updateOwnerInfo(data.owner);
    
    // Update images
    updateImages(data.images);
}

function updatePropertyFeatures(features) {
    const featureItems = document.querySelectorAll('.feature-item');
    
    featureItems.forEach((item, index) => {
        const valueElement = item.querySelector('.feature-value');
        if (valueElement) {
            const values = Object.values(features);
            if (values[index]) {
                valueElement.textContent = values[index];
            }
        }
    });
}

function updateAmenities(amenities) {
    const amenitiesGrid = document.querySelector('.amenities-grid');
    if (amenitiesGrid) {
        amenitiesGrid.innerHTML = amenities.map(amenity => `
            <div class="amenity-item">
                <i class="fas fa-${getAmenityIcon(amenity)}"></i>
                <span>${amenity}</span>
            </div>
        `).join('');
    }
}

function getAmenityIcon(amenity) {
    const iconMap = {
        'WiFi miễn phí': 'wifi',
        'Máy lạnh': 'snowflake',
        'Chỗ để xe': 'car',
        'Thang máy': 'elevator',
        'Bảo vệ 24/7': 'shield-alt',
        'Camera an ninh': 'camera'
    };
    return iconMap[amenity] || 'check';
}

function updateDescription(description) {
    const descriptionContent = document.querySelector('.description-content');
    if (descriptionContent) {
        // Convert line breaks to HTML
        const formattedDescription = description
            .replace(/\n\n/g, '</p><p>')
            .replace(/\n• /g, '</li><li>')
            .replace(/\n([^•])/g, '<br>$1');
        
        descriptionContent.innerHTML = `<p>${formattedDescription}</p>`;
    }
}

function updateOwnerInfo(owner) {
    // Update owner name
    const ownerNameElement = document.querySelector('.owner-name');
    if (ownerNameElement) {
        ownerNameElement.textContent = owner.name;
    }
    
    // Update owner avatar
    const ownerAvatarElement = document.querySelector('.owner-avatar');
    if (ownerAvatarElement) {
        ownerAvatarElement.src = owner.avatar;
        ownerAvatarElement.alt = owner.name;
    }
    
    // Update rating
    const ratingTextElement = document.querySelector('.rating-text');
    if (ratingTextElement) {
        ratingTextElement.textContent = `${owner.rating}/5 (${owner.reviews} đánh giá)`;
    }
}

function updateImages(images) {
    // Update main image
    const mainImage = document.getElementById('mainImage');
    if (mainImage && images.length > 0) {
        mainImage.src = images[0];
        mainImage.alt = 'Property main image';
    }
    
    // Update thumbnails
    const thumbnails = document.querySelectorAll('.thumbnail img');
    thumbnails.forEach((thumbnail, index) => {
        if (images[index]) {
            thumbnail.src = images[index];
            thumbnail.alt = `Thumbnail ${index + 1}`;
        }
    });
}

function changeMainImage(thumbnail) {
    const mainImage = document.getElementById('mainImage');
    const thumbnailImg = thumbnail.querySelector('img');
    
    if (mainImage && thumbnailImg) {
        mainImage.src = thumbnailImg.src;
        
        // Update active thumbnail
        document.querySelectorAll('.thumbnail').forEach(t => t.classList.remove('active'));
        thumbnail.classList.add('active');
    }
}

function openFullscreenGallery() {
    // Implement fullscreen gallery functionality
    console.log('Opening fullscreen gallery');
    // This would open a modal with fullscreen image gallery
}

function toggleFavorite() {
    const favoriteBtn = document.querySelector('.favorite-btn');
    const icon = favoriteBtn.querySelector('i');
    const text = favoriteBtn.querySelector('span');
    
    if (favoriteBtn.classList.contains('active')) {
        // Remove from favorites
        favoriteBtn.classList.remove('active');
        icon.className = 'far fa-heart';
        text.textContent = 'Yêu thích';
        console.log('Removed from favorites');
    } else {
        // Add to favorites
        favoriteBtn.classList.add('active');
        icon.className = 'fas fa-heart';
        text.textContent = 'Đã yêu thích';
        console.log('Added to favorites');
    }
}

function shareProperty() {
    if (navigator.share) {
        navigator.share({
            title: document.querySelector('.property-title').textContent,
            text: 'Xem bất động sản này trên TimTro ProMax',
            url: window.location.href
        });
    } else {
        // Fallback: copy to clipboard
        navigator.clipboard.writeText(window.location.href).then(() => {
            showNotification('Đã sao chép link vào clipboard', 'success');
        });
    }
}

function reportProperty() {
    // Show report modal or redirect to report page
    console.log('Report property');
    showNotification('Cảm ơn bạn đã báo cáo. Chúng tôi sẽ xem xét.', 'info');
}

function handleContactFormSubmit(e) {
    e.preventDefault();
    
    const formData = new FormData(e.target);
    const contactData = {
        name: formData.get('name'),
        phone: formData.get('phone'),
        message: formData.get('message')
    };
    
    // Validate form
    if (!contactData.name || !contactData.phone) {
        showNotification('Vui lòng điền đầy đủ thông tin bắt buộc', 'error');
        return;
    }
    
    // Simulate sending message
    console.log('Sending contact message:', contactData);
    
    // Show success message
    showNotification('Tin nhắn đã được gửi thành công!', 'success');
    
    // Reset form
    e.target.reset();
}

function handleOwnerAction(action) {
    switch (action) {
        case 'Gọi ngay':
            // Make phone call
            const phoneNumber = '0909123456'; // This would come from property data
            window.location.href = `tel:${phoneNumber}`;
            break;
        case 'Chat':
            // Open chat
            console.log('Opening chat');
            break;
        default:
            console.log('Unknown action:', action);
    }
}

function handleQuickContact(contactType) {
    switch (contactType) {
        case 'Gọi điện':
            const phoneNumber = '0909123456';
            window.location.href = `tel:${phoneNumber}`;
            break;
        case 'Messenger':
            // Open Facebook Messenger
            console.log('Opening Messenger');
            break;
        case 'Zalo':
            // Open Zalo
            console.log('Opening Zalo');
            break;
        default:
            console.log('Unknown contact type:', contactType);
    }
}

function showNotification(message, type = 'info') {
    // Create notification element
    const notification = document.createElement('div');
    notification.className = `notification notification-${type}`;
    notification.innerHTML = `
        <div class="notification-content">
            <i class="fas fa-${getNotificationIcon(type)}"></i>
            <span>${message}</span>
        </div>
    `;
    
    // Add styles
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: ${getNotificationColor(type)};
        color: white;
        padding: 1rem 1.5rem;
        border-radius: 8px;
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
        z-index: 1000;
        display: flex;
        align-items: center;
        gap: 0.5rem;
        font-size: 0.9rem;
        max-width: 300px;
        animation: slideIn 0.3s ease;
    `;
    
    // Add to page
    document.body.appendChild(notification);
    
    // Remove after 3 seconds
    setTimeout(() => {
        notification.style.animation = 'slideOut 0.3s ease';
        setTimeout(() => {
            if (notification.parentNode) {
                notification.parentNode.removeChild(notification);
            }
        }, 300);
    }, 3000);
}

function getNotificationIcon(type) {
    const iconMap = {
        'success': 'check-circle',
        'error': 'exclamation-circle',
        'warning': 'exclamation-triangle',
        'info': 'info-circle'
    };
    return iconMap[type] || 'info-circle';
}

function getNotificationColor(type) {
    const colorMap = {
        'success': '#27ae60',
        'error': '#e74c3c',
        'warning': '#f39c12',
        'info': '#3498db'
    };
    return colorMap[type] || '#3498db';
}

// Add CSS animations
const style = document.createElement('style');
style.textContent = `
    @keyframes slideIn {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
    
    @keyframes slideOut {
        from {
            transform: translateX(0);
            opacity: 1;
        }
        to {
            transform: translateX(100%);
            opacity: 0;
        }
    }
`;
document.head.appendChild(style);
