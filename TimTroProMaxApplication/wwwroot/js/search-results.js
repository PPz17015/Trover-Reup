// Search Results Page JavaScript

document.addEventListener('DOMContentLoaded', function() {
    // Initialize search results page
    initializeSearchResults();
    
    // Setup event listeners
    setupEventListeners();
    
    // Load search results based on URL parameters
    loadSearchResults();
});

function initializeSearchResults() {
    // Get URL parameters
    const urlParams = new URLSearchParams(window.location.search);
    const location = urlParams.get('location') || '';
    const price = urlParams.get('price') || '';
    const area = urlParams.get('area') || '';
    const roomType = urlParams.get('room_type') || '';
    const amenities = urlParams.getAll('amenities[]') || [];
    
    // Update search query display
    updateSearchQuery(location, price, area, roomType, amenities);
    
    // Apply filters from URL
    applyFiltersFromURL(price, area, roomType, amenities);
}

function updateSearchQuery(location, price, area, roomType, amenities) {
    const searchSubtitle = document.getElementById('searchSubtitle');
    const searchQuery = document.getElementById('searchQuery');
    
    let queryParts = [];
    
    if (location) queryParts.push(`"${location}"`);
    if (price) {
        const priceText = getPriceText(price);
        queryParts.push(priceText);
    }
    if (area) {
        const areaText = getAreaText(area);
        queryParts.push(areaText);
    }
    if (roomType) {
        const roomText = getRoomTypeText(roomType);
        queryParts.push(roomText);
    }
    if (amenities.length > 0) {
        const amenitiesText = amenities.map(a => getAmenityText(a)).join(', ');
        queryParts.push(amenitiesText);
    }
    
    const queryText = queryParts.length > 0 ? queryParts.join(' • ') : 'Tất cả bất động sản';
    searchQuery.textContent = queryText;
}

function getPriceText(price) {
    const priceMap = {
        '0-2': 'Dưới 2 triệu',
        '2-5': '2-5 triệu',
        '5-10': '5-10 triệu',
        '10+': 'Trên 10 triệu'
    };
    return priceMap[price] || price;
}

function getAreaText(area) {
    const areaMap = {
        '0-20': 'Dưới 20m²',
        '20-30': '20-30m²',
        '30-50': '30-50m²',
        '50+': 'Trên 50m²'
    };
    return areaMap[area] || area;
}

function getRoomTypeText(roomType) {
    const roomMap = {
        'studio': 'Studio',
        '1br': '1 phòng ngủ',
        '2br': '2 phòng ngủ',
        '3br+': '3+ phòng ngủ'
    };
    return roomMap[roomType] || roomType;
}

function getAmenityText(amenity) {
    const amenityMap = {
        'wifi': 'WiFi',
        'ac': 'Máy lạnh',
        'parking': 'Chỗ để xe',
        'elevator': 'Thang máy'
    };
    return amenityMap[amenity] || amenity;
}

function applyFiltersFromURL(price, area, roomType, amenities) {
    // Apply price filter
    if (price) {
        const priceSlider = document.getElementById('priceRange');
        const priceValue = document.getElementById('priceValue');
        const priceNum = parseInt(price.split('-')[1] || price.split('+')[0]);
        priceSlider.value = priceNum;
        priceValue.textContent = priceNum + ' triệu';
    }
    
    // Apply area filter
    if (area) {
        const areaCheckbox = document.querySelector(`input[value="${area}"]`);
        if (areaCheckbox) areaCheckbox.checked = true;
    }
    
    // Apply room type filter
    if (roomType) {
        const roomCheckbox = document.querySelector(`input[value="${roomType}"]`);
        if (roomCheckbox) roomCheckbox.checked = true;
    }
    
    // Apply amenities filter
    amenities.forEach(amenity => {
        const amenityCheckbox = document.querySelector(`input[value="${amenity}"]`);
        if (amenityCheckbox) amenityCheckbox.checked = true;
    });
}

function setupEventListeners() {
    // Price range slider
    const priceSlider = document.getElementById('priceRange');
    const priceValue = document.getElementById('priceValue');
    
    if (priceSlider && priceValue) {
        priceSlider.addEventListener('input', function() {
            priceValue.textContent = this.value + ' triệu';
            filterResults();
        });
    }
    
    // Filter checkboxes
    const filterCheckboxes = document.querySelectorAll('.filter-sidebar input[type="checkbox"]');
    filterCheckboxes.forEach(checkbox => {
        checkbox.addEventListener('change', filterResults);
    });
    
    // Sort select
    const sortSelect = document.getElementById('sortSelect');
    if (sortSelect) {
        sortSelect.addEventListener('change', sortResults);
    }
    
    // View toggle buttons
    const viewButtons = document.querySelectorAll('.view-btn');
    viewButtons.forEach(button => {
        button.addEventListener('click', function() {
            const view = this.dataset.view;
            toggleView(view);
            
            // Update active button
            viewButtons.forEach(btn => btn.classList.remove('active'));
            this.classList.add('active');
        });
    });
    
    // Clear filters button
    const clearFiltersBtn = document.querySelector('.clear-filters-btn');
    if (clearFiltersBtn) {
        clearFiltersBtn.addEventListener('click', clearFilters);
    }
    
    // Pagination
    setupPagination();
}

function loadSearchResults() {
    // Simulate loading search results
    const propertiesGrid = document.getElementById('propertiesGrid');
    const resultsCount = document.getElementById('resultsCount');
    
    // Mock data for demonstration
    const mockProperties = generateMockProperties();
    
    // Display results
    displayProperties(mockProperties);
    
    // Update results count
    resultsCount.textContent = `${mockProperties.length} kết quả`;
}

function generateMockProperties() {
    // This would normally come from an API
    return [
        {
            id: 1,
            title: 'Phòng trọ đẹp, gần trung tâm Q1',
            price: '2.5 triệu/tháng',
            location: 'Quận 1, TP.HCM',
            area: '25m²',
            rooms: '1 phòng ngủ',
            amenities: ['WiFi', 'Máy lạnh'],
            image: 'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=400&h=300&fit=crop',
            owner: 'Anh Minh',
            ownerAvatar: 'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=40&h=40&fit=crop&crop=face',
            time: '2 giờ trước',
            badges: ['VIP', 'Mới']
        },
        {
            id: 2,
            title: 'Căn hộ 2PN, view sông',
            price: '8.5 triệu/tháng',
            location: 'Quận 7, TP.HCM',
            area: '65m²',
            rooms: '2 phòng ngủ',
            amenities: ['Chỗ để xe', 'Thang máy'],
            image: 'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=400&h=300&fit=crop',
            owner: 'Chị Lan',
            ownerAvatar: 'https://images.unsplash.com/photo-1494790108755-2616b612b786?w=40&h=40&fit=crop&crop=face',
            time: '5 giờ trước',
            badges: ['HOT']
        },
        {
            id: 3,
            title: 'Nhà 3 tầng, sân vườn',
            price: '15 triệu/tháng',
            location: 'Quận 2, TP.HCM',
            area: '120m²',
            rooms: '4 phòng ngủ',
            amenities: ['Sân vườn', 'Chỗ để xe'],
            image: 'https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=400&h=300&fit=crop',
            owner: 'Anh Tuấn',
            ownerAvatar: 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=40&h=40&fit=crop&crop=face',
            time: '1 ngày trước',
            badges: ['VIP']
        },
        {
            id: 4,
            title: 'Căn hộ mini full nội thất',
            price: '3.2 triệu/tháng',
            location: 'Quận Bình Thạnh, TP.HCM',
            area: '30m²',
            rooms: 'Studio',
            amenities: ['WiFi', 'Máy lạnh'],
            image: 'https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=400&h=300&fit=crop',
            owner: 'Chị Hương',
            ownerAvatar: 'https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=40&h=40&fit=crop&crop=face',
            time: '3 giờ trước',
            badges: ['Mới']
        }
    ];
}

function displayProperties(properties) {
    const propertiesGrid = document.getElementById('propertiesGrid');
    
    if (!propertiesGrid) return;
    
    propertiesGrid.innerHTML = properties.map(property => `
        <div class="property-card" onclick="viewProperty(${property.id})">
            <div class="property-image">
                <img src="${property.image}" alt="${property.title}">
                <div class="property-badges">
                    ${property.badges.map(badge => `<span class="badge badge-${badge.toLowerCase()}">${badge}</span>`).join('')}
                </div>
                <button class="property-favorite" onclick="event.stopPropagation(); toggleFavorite(${property.id})">
                    <i class="far fa-heart"></i>
                </button>
            </div>
            <div class="property-content">
                <div class="property-price">${property.price}</div>
                <h3 class="property-title">${property.title}</h3>
                <div class="property-location">
                    <i class="fas fa-map-marker-alt"></i>
                    ${property.location}
                </div>
                <div class="property-features">
                    <span class="feature-item">
                        <i class="fas fa-bed"></i>
                        ${property.rooms}
                    </span>
                    <span class="feature-item">
                        <i class="fas fa-ruler-combined"></i>
                        ${property.area}
                    </span>
                    ${property.amenities.slice(0, 1).map(amenity => `
                        <span class="feature-item">
                            <i class="fas fa-${getAmenityIcon(amenity)}"></i>
                            ${amenity}
                        </span>
                    `).join('')}
                </div>
                <div class="property-footer">
                    <div class="property-owner">
                        <img src="${property.ownerAvatar}" alt="${property.owner}" class="owner-avatar">
                        <span class="owner-name">${property.owner}</span>
                    </div>
                    <div class="property-time">${property.time}</div>
                </div>
            </div>
        </div>
    `).join('');
}

function getAmenityIcon(amenity) {
    const iconMap = {
        'WiFi': 'wifi',
        'Máy lạnh': 'snowflake',
        'Chỗ để xe': 'car',
        'Thang máy': 'elevator',
        'Sân vườn': 'tree'
    };
    return iconMap[amenity] || 'check';
}

function filterResults() {
    // Get current filter values
    const price = document.getElementById('priceRange').value;
    const areaCheckboxes = document.querySelectorAll('.filter-group:nth-child(2) input[type="checkbox"]:checked');
    const amenityCheckboxes = document.querySelectorAll('.filter-group:nth-child(3) input[type="checkbox"]:checked');
    
    // Apply filters to results
    // This would normally make an API call with the filter parameters
    console.log('Filtering results:', { price, area: Array.from(areaCheckboxes).map(cb => cb.value), amenities: Array.from(amenityCheckboxes).map(cb => cb.value) });
    
    // For demo, just reload the results
    loadSearchResults();
}

function sortResults() {
    const sortSelect = document.getElementById('sortSelect');
    const sortBy = sortSelect.value;
    
    console.log('Sorting by:', sortBy);
    
    // This would normally make an API call with the sort parameter
    // For demo, just reload the results
    loadSearchResults();
}

function toggleView(view) {
    const propertiesGrid = document.getElementById('propertiesGrid');
    const searchLayout = document.getElementById('searchLayout');
    const mapPanel = document.getElementById('mapPanel');

    if (!propertiesGrid || !searchLayout || !mapPanel) return;

    // Remove existing view classes
    propertiesGrid.classList.remove('grid-view', 'list-view', 'map-view');

    // Toggle layout for map view
    if (view === 'map') {
        searchLayout.classList.add('map-open');
        mapPanel.setAttribute('aria-hidden', 'false');
    } else {
        searchLayout.classList.remove('map-open');
        mapPanel.setAttribute('aria-hidden', 'true');
    }

    // Add new view class
    propertiesGrid.classList.add(`${view}-view`);
}

function clearFilters() {
    // Reset price slider
    const priceSlider = document.getElementById('priceRange');
    const priceValue = document.getElementById('priceValue');
    if (priceSlider && priceValue) {
        priceSlider.value = 10;
        priceValue.textContent = '10 triệu';
    }
    
    // Uncheck all checkboxes
    const checkboxes = document.querySelectorAll('.filter-sidebar input[type="checkbox"]');
    checkboxes.forEach(checkbox => {
        checkbox.checked = false;
    });
    
    // Reload results
    loadSearchResults();
}

function setupPagination() {
    const paginationNumbers = document.querySelectorAll('.pagination-number');
    const prevBtn = document.querySelector('.pagination-btn.prev');
    const nextBtn = document.querySelector('.pagination-btn.next');
    
    paginationNumbers.forEach(number => {
        number.addEventListener('click', function() {
            // Remove active class from all numbers
            paginationNumbers.forEach(n => n.classList.remove('active'));
            // Add active class to clicked number
            this.classList.add('active');
            
            // Update pagination state
            updatePaginationState(parseInt(this.textContent));
        });
    });
    
    if (prevBtn) {
        prevBtn.addEventListener('click', function() {
            const activeNumber = document.querySelector('.pagination-number.active');
            const currentPage = parseInt(activeNumber.textContent);
            if (currentPage > 1) {
                const prevNumber = document.querySelector(`.pagination-number:nth-child(${currentPage})`);
                if (prevNumber) prevNumber.click();
            }
        });
    }
    
    if (nextBtn) {
        nextBtn.addEventListener('click', function() {
            const activeNumber = document.querySelector('.pagination-number.active');
            const currentPage = parseInt(activeNumber.textContent);
            const lastNumber = document.querySelector('.pagination-number:last-child');
            const maxPage = parseInt(lastNumber.textContent);
            if (currentPage < maxPage) {
                const nextNumber = document.querySelector(`.pagination-number:nth-child(${currentPage + 2})`);
                if (nextNumber) nextNumber.click();
            }
        });
    }
}

function updatePaginationState(page) {
    const prevBtn = document.querySelector('.pagination-btn.prev');
    const nextBtn = document.querySelector('.pagination-btn.next');
    const lastNumber = document.querySelector('.pagination-number:last-child');
    const maxPage = parseInt(lastNumber.textContent);
    
    // Update prev button
    if (prevBtn) {
        prevBtn.disabled = page === 1;
    }
    
    // Update next button
    if (nextBtn) {
        nextBtn.disabled = page === maxPage;
    }
    
    // Load results for the page
    console.log('Loading page:', page);
    // This would normally make an API call for the specific page
}

function viewProperty(propertyId) {
    // Navigate to property detail page
    window.location.href = `property-detail.html?id=${propertyId}`;
}

function toggleFavorite(propertyId) {
    // Toggle favorite status
    console.log('Toggle favorite for property:', propertyId);
    // This would normally make an API call to update favorite status
}
