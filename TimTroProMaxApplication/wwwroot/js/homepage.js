/**
 * Homepage JavaScript
 * Handles homepage functionality and interactions
 */

class HomepageManager {
    constructor() {
        this.init();
        this.bindEvents();
    }

    init() {
        // Initialize elements
        this.header = document.getElementById('header');
        this.mobileMenuToggle = document.getElementById('mobileMenuToggle');
        this.searchForm = document.getElementById('searchForm');
        this.searchTabs = document.querySelectorAll('.search-tab');
        this.toggleFilters = document.getElementById('toggleFilters');
        this.advancedFilters = document.getElementById('advancedFilters');
        this.backToTop = document.getElementById('backToTop');
        this.userMenu = document.querySelector('.user-menu');
        console.log('Looking for user menu...', this.userMenu);

        // Fallback: try again after a short delay
        if (!this.userMenu) {
            setTimeout(() => {
                this.userMenu = document.querySelector('.user-menu');
                console.log('Retry looking for user menu...', this.userMenu);
                if (this.userMenu) {
                    this.setupUserMenu();
                }
            }, 100);
        }

        // Initialize state
        this.isFiltersOpen = false;
        this.currentSearchType = 'room';

        // Initialize scroll handler
        this.handleScroll();
    }

    bindEvents() {
        // Header scroll effect
        window.addEventListener('scroll', () => this.handleScroll());

        // Mobile menu toggle
        if (this.mobileMenuToggle) {
            this.mobileMenuToggle.addEventListener('click', () => this.toggleMobileMenu());
        }

        // Search form submission
        if (this.searchForm) {
            this.searchForm.addEventListener('submit', (e) => this.handleSearch(e));
        }

        // Search tabs
        this.searchTabs.forEach(tab => {
            tab.addEventListener('click', (e) => this.handleSearchTab(e));
        });

        // Toggle advanced filters
        if (this.toggleFilters) {
            this.toggleFilters.addEventListener('click', () => this.toggleAdvancedFilters());
        }

        // Back to top button
        if (this.backToTop) {
            this.backToTop.addEventListener('click', () => this.scrollToTop());
        }

        // Global click handlers
        document.addEventListener('click', (e) => {
            this.handleUserMenuClick(e);
            this.handleNavbarDropdownClick(e);
        });

        // Setup user menu
        this.setupUserMenu();

        // Setup navbar dropdowns
        this.setupNavbarDropdowns();

        // Property favorite buttons
        this.setupPropertyFavorites();

        // Smooth scrolling for anchor links
        this.setupSmoothScrolling();

        // Lazy loading for images
        this.setupLazyLoading();

        // Initialize animations
        this.setupAnimations();
    }

    // Scroll handler
    handleScroll() {
        const scrollY = window.scrollY;

        // Header scroll effect
        if (this.header) {
            if (scrollY > 100) {
                this.header.classList.add('scrolled');
            } else {
                this.header.classList.remove('scrolled');
            }
        }

        // Back to top button
        if (this.backToTop) {
            if (scrollY > 500) {
                this.backToTop.classList.add('show');
            } else {
                this.backToTop.classList.remove('show');
            }
        }
    }

    // Mobile menu toggle
    toggleMobileMenu() {
        const nav = document.querySelector('.nav');
        if (nav) {
            nav.classList.toggle('mobile-open');
        }

        // Animate hamburger menu
        this.mobileMenuToggle.classList.toggle('active');
    }

    // Search form handler
    handleSearch(e) {
        e.preventDefault();

        const formData = new FormData(this.searchForm);
        const searchData = {
            type: this.currentSearchType,
            location: formData.get('location') || document.querySelector('.search-input').value,
            price: formData.get('price') || document.querySelector('.search-select').value,
            area: formData.get('area'),
            roomType: formData.get('roomType'),
            amenities: Array.from(document.querySelectorAll('input[type="checkbox"]:checked')).map(cb => cb.value)
        };

        // Validate search data
        if (!searchData.location) {
            this.showSearchError('Vui lòng nhập địa điểm tìm kiếm');
            return;
        }

        // Show loading state
        this.setSearchLoading(true);

        // Simulate search
        setTimeout(() => {
            this.performSearch(searchData);
            this.setSearchLoading(false);
        }, 1000);
    }

    // Perform search
    performSearch(searchData) {
        // In a real app, this would make an API call
        console.log('Searching for:', searchData);

        // Show success message
        this.showSearchSuccess(`Tìm thấy 1,234 kết quả cho "${searchData.location}"`);

        // Redirect to search results page
        const searchParams = new URLSearchParams();
        if (searchData.location) searchParams.set('location', searchData.location);
        if (searchData.price) searchParams.set('price', searchData.price);
        if (searchData.area) searchParams.set('area', searchData.area);
        if (searchData.roomType) searchParams.set('room_type', searchData.roomType);
        if (searchData.amenities && searchData.amenities.length > 0) {
            searchData.amenities.forEach(amenity => {
                searchParams.append('amenities[]', amenity);
            });
        }

        // Redirect to search results page
        window.location.href = `Hero/search/search-results.html?${searchParams.toString()}`;
    }

    // Search tab handler
    handleSearchTab(e) {
        e.preventDefault();

        // Remove active class from all tabs
        this.searchTabs.forEach(tab => tab.classList.remove('active'));

        // Add active class to clicked tab
        e.target.classList.add('active');

        // Update search type
        this.currentSearchType = e.target.dataset.type;

        // Update search form based on type
        this.updateSearchForm(this.currentSearchType);
    }

    // Update search form based on type
    updateSearchForm(type) {
        const searchInput = document.querySelector('.search-input');
        const searchSelect = document.querySelector('.search-select');

        switch (type) {
            case 'room':
                searchInput.placeholder = 'Tỉnh/Thành phố, Quận/Huyện';
                break;
            case 'apartment':
                searchInput.placeholder = 'Tìm căn hộ theo vị trí';
                break;
            case 'house':
                searchInput.placeholder = 'Tìm nhà nguyên căn';
                break;
        }
    }

    // Toggle advanced filters
    toggleAdvancedFilters() {
        this.isFiltersOpen = !this.isFiltersOpen;

        if (this.advancedFilters) {
            this.advancedFilters.classList.toggle('show');
        }

        if (this.toggleFilters) {
            const icon = this.toggleFilters.querySelector('.fa-chevron-down');
            if (icon) {
                icon.style.transform = this.isFiltersOpen ? 'rotate(180deg)' : 'rotate(0deg)';
            }
        }
    }

    // Set search loading state
    setSearchLoading(loading) {
        const searchBtn = document.querySelector('.search-btn');
        if (searchBtn) {
            if (loading) {
                searchBtn.disabled = true;
                searchBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang tìm kiếm...';
            } else {
                searchBtn.disabled = false;
                searchBtn.innerHTML = '<i class="fas fa-search"></i> Tìm kiếm';
            }
        }
    }

    // Show search error
    showSearchError(message) {
        this.showToast(message, 'error');
    }

    // Show search success
    showSearchSuccess(message) {
        this.showToast(message, 'success');
    }

    // Setup property favorites
    setupPropertyFavorites() {
        const favoriteBtns = document.querySelectorAll('.property-favorite');

        favoriteBtns.forEach(btn => {
            btn.addEventListener('click', (e) => {
                e.preventDefault();
                this.toggleFavorite(btn);
            });
        });
    }

    // Toggle favorite
    toggleFavorite(btn) {
        const icon = btn.querySelector('i');

        if (icon.classList.contains('far')) {
            // Add to favorites
            icon.classList.remove('far');
            icon.classList.add('fas');
            btn.style.background = 'var(--primary-color)';
            btn.style.color = 'white';

            this.showToast('Đã thêm vào danh sách yêu thích', 'success');
        } else {
            // Remove from favorites
            icon.classList.remove('fas');
            icon.classList.add('far');
            btn.style.background = 'rgba(255, 255, 255, 0.9)';
            btn.style.color = 'var(--text-primary)';

            this.showToast('Đã xóa khỏi danh sách yêu thích', 'info');
        }
    }

    // Setup smooth scrolling
    setupSmoothScrolling() {
        const links = document.querySelectorAll('a[href^="#"]');

        links.forEach(link => {
            link.addEventListener('click', (e) => {
                e.preventDefault();

                const targetId = link.getAttribute('href').substring(1);
                const targetElement = document.getElementById(targetId);

                if (targetElement) {
                    targetElement.scrollIntoView({
                        behavior: 'smooth',
                        block: 'start'
                    });
                }
            });
        });
    }

    // Setup lazy loading
    setupLazyLoading() {
        const images = document.querySelectorAll('img[data-src]');

        if ('IntersectionObserver' in window) {
            const imageObserver = new IntersectionObserver((entries, observer) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        const img = entry.target;
                        img.src = img.dataset.src;
                        img.classList.remove('lazy');
                        imageObserver.unobserve(img);
                    }
                });
            });

            images.forEach(img => imageObserver.observe(img));
        } else {
            // Fallback for older browsers
            images.forEach(img => {
                img.src = img.dataset.src;
                img.classList.remove('lazy');
            });
        }
    }

    // Setup animations
    setupAnimations() {
        // Animate elements on scroll
        const animatedElements = document.querySelectorAll('.category-card, .property-card, .feature-card, .testimonial-card');

        if ('IntersectionObserver' in window) {
            const animationObserver = new IntersectionObserver((entries) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('fade-in');
                        animationObserver.unobserve(entry.target);
                    }
                });
            }, {
                threshold: 0.1,
                rootMargin: '0px 0px -50px 0px'
            });

            animatedElements.forEach(el => animationObserver.observe(el));
        }
    }

    // Scroll to top
    scrollToTop() {
        window.scrollTo({
            top: 0,
            behavior: 'smooth'
        });
    }

    // Toast notification
    showToast(message, type = 'info') {
        // Create toast element
        const toast = document.createElement('div');
        toast.className = `toast ${type}`;
        toast.innerHTML = `
            <div class="toast-content">
                <i class="fas fa-${this.getToastIcon(type)}"></i>
                <span>${message}</span>
            </div>
            <button class="toast-close" onclick="this.parentElement.remove()">
                <i class="fas fa-times"></i>
            </button>
        `;

        // Add to page
        document.body.appendChild(toast);

        // Show toast
        setTimeout(() => toast.classList.add('show'), 100);

        // Auto remove
        setTimeout(() => {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 300);
        }, 5000);
    }

    // Get toast icon based on type
    getToastIcon(type) {
        const icons = {
            success: 'check-circle',
            error: 'exclamation-circle',
            warning: 'exclamation-triangle',
            info: 'info-circle'
        };
        return icons[type] || 'info-circle';
    }

    // Search suggestions
    setupSearchSuggestions() {
        const searchInput = document.querySelector('.search-input');
        if (!searchInput) return;

        const suggestions = [
            'Quận 1, TP.HCM',
            'Quận 2, TP.HCM',
            'Quận 3, TP.HCM',
            'Quận 7, TP.HCM',
            'Quận Bình Thạnh, TP.HCM',
            'Quận Gò Vấp, TP.HCM',
            'Quận Tân Bình, TP.HCM',
            'Quận Phú Nhuận, TP.HCM',
            'Quận 10, TP.HCM',
            'Quận 11, TP.HCM'
        ];

        let currentSuggestionIndex = -1;
        let suggestionContainer = null;

        searchInput.addEventListener('input', (e) => {
            const value = e.target.value.toLowerCase();

            if (value.length < 2) {
                this.hideSuggestions();
                return;
            }

            const filteredSuggestions = suggestions.filter(suggestion =>
                suggestion.toLowerCase().includes(value)
            );

            this.showSuggestions(filteredSuggestions, searchInput);
        });

        searchInput.addEventListener('keydown', (e) => {
            if (!suggestionContainer) return;

            const suggestions = suggestionContainer.querySelectorAll('.suggestion-item');

            switch (e.key) {
                case 'ArrowDown':
                    e.preventDefault();
                    currentSuggestionIndex = Math.min(currentSuggestionIndex + 1, suggestions.length - 1);
                    this.highlightSuggestion(suggestions, currentSuggestionIndex);
                    break;
                case 'ArrowUp':
                    e.preventDefault();
                    currentSuggestionIndex = Math.max(currentSuggestionIndex - 1, -1);
                    this.highlightSuggestion(suggestions, currentSuggestionIndex);
                    break;
                case 'Enter':
                    e.preventDefault();
                    if (currentSuggestionIndex >= 0) {
                        const selectedSuggestion = suggestions[currentSuggestionIndex];
                        searchInput.value = selectedSuggestion.textContent;
                        this.hideSuggestions();
                    }
                    break;
                case 'Escape':
                    this.hideSuggestions();
                    break;
            }
        });

        // Hide suggestions when clicking outside
        document.addEventListener('click', (e) => {
            if (!searchInput.contains(e.target) && !suggestionContainer?.contains(e.target)) {
                this.hideSuggestions();
            }
        });
    }

    // Show search suggestions
    showSuggestions(suggestions, input) {
        this.hideSuggestions();

        if (suggestions.length === 0) return;

        suggestionContainer = document.createElement('div');
        suggestionContainer.className = 'search-suggestions';

        suggestions.forEach(suggestion => {
            const item = document.createElement('div');
            item.className = 'suggestion-item';
            item.textContent = suggestion;
            item.addEventListener('click', () => {
                input.value = suggestion;
                this.hideSuggestions();
            });
            suggestionContainer.appendChild(item);
        });

        input.parentElement.appendChild(suggestionContainer);
    }

    // Hide search suggestions
    hideSuggestions() {
        const existing = document.querySelector('.search-suggestions');
        if (existing) {
            existing.remove();
        }
    }

    // Highlight suggestion
    highlightSuggestion(suggestions, index) {
        suggestions.forEach((suggestion, i) => {
            suggestion.classList.toggle('highlighted', i === index);
        });
    }

    // Initialize search suggestions
    initSearchSuggestions() {
        this.setupSearchSuggestions();
    }

    // Navbar dropdown methods
    setupNavbarDropdowns() {
        const dropdowns = document.querySelectorAll('.nav-item.dropdown');
        console.log('Found navbar dropdowns:', dropdowns.length);

        dropdowns.forEach(dropdown => {
            const link = dropdown.querySelector('.nav-link');
            const menu = dropdown.querySelector('.dropdown-menu');

            if (link && menu) {
                console.log('Setting up dropdown:', link.textContent.trim());

                // Toggle dropdown on click
                link.addEventListener('click', (e) => {
                    e.preventDefault();
                    e.stopPropagation();
                    console.log('Dropdown clicked:', link.textContent.trim());

                    // Close other dropdowns
                    dropdowns.forEach(other => {
                        if (other !== dropdown) {
                            other.classList.remove('active');
                        }
                    });

                    // Toggle current dropdown
                    dropdown.classList.toggle('active');
                });

                // Close dropdown when clicking outside (handled globally)
            }
        });
    }

    // User menu methods
    setupUserMenu() {
        if (this.userMenu) {
            console.log('Setting up user menu:', this.userMenu);
            const userInfo = this.userMenu.querySelector('.user-info');
            if (userInfo) {
                console.log('User info found:', userInfo);
                userInfo.addEventListener('click', (e) => {
                    e.stopPropagation();
                    console.log('User info clicked');
                    this.toggleUserMenu();
                });
            } else {
                console.log('User info not found');
            }
        } else {
            console.log('User menu not found in setupUserMenu');
        }
    }

    handleUserMenuClick(e) {
        if (this.userMenu) {
            const userDropdown = this.userMenu.querySelector('.user-dropdown');
            const userInfo = this.userMenu.querySelector('.user-info');

            if (userDropdown && userInfo) {
                // If clicking outside the user menu, close it
                if (!this.userMenu.contains(e.target)) {
                    this.closeUserMenu();
                }
            }
        }
    }

    handleNavbarDropdownClick(e) {
        const dropdowns = document.querySelectorAll('.nav-item.dropdown');
        dropdowns.forEach(dropdown => {
            if (!dropdown.contains(e.target)) {
                dropdown.classList.remove('active');
            }
        });
    }

    closeUserMenu() {
        if (this.userMenu) {
            this.userMenu.classList.remove('user-menu-open');
        }
    }

    openUserMenu() {
        if (this.userMenu) {
            this.userMenu.classList.add('user-menu-open');
        }
    }

    toggleUserMenu() {
        console.log('toggleUserMenu called');
        if (this.userMenu) {
            const isOpen = this.userMenu.classList.contains('user-menu-open');
            console.log('User menu is open:', isOpen);
            if (isOpen) {
                this.closeUserMenu();
            } else {
                this.openUserMenu();
            }
        } else {
            console.log('User menu not found in toggleUserMenu');
        }
    }
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    const homepage = new HomepageManager();

    // Initialize search suggestions
    homepage.initSearchSuggestions();

    // Add CSS for search suggestions
    const style = document.createElement('style');
    style.textContent = `
        .search-suggestions {
            position: absolute;
            top: 100%;
            left: 0;
            right: 0;
            background: white;
            border: 1px solid var(--border-color);
            border-top: none;
            border-radius: 0 0 var(--border-radius) var(--border-radius);
            box-shadow: var(--shadow-md);
            z-index: 1000;
            max-height: 200px;
            overflow-y: auto;
        }
        
        .suggestion-item {
            padding: 0.75rem 1rem;
            cursor: pointer;
            transition: var(--transition);
            border-bottom: 1px solid var(--border-color);
        }
        
        .suggestion-item:last-child {
            border-bottom: none;
        }
        
        .suggestion-item:hover,
        .suggestion-item.highlighted {
            background: var(--bg-secondary);
            color: var(--primary-color);
        }
        
        .toast {
            position: fixed;
            top: 2rem;
            right: 2rem;
            background: white;
            border-radius: var(--border-radius);
            box-shadow: var(--shadow-lg);
            padding: 1rem 1.5rem;
            display: flex;
            align-items: center;
            gap: 1rem;
            z-index: 10000;
            transform: translateX(100%);
            transition: var(--transition);
            min-width: 300px;
        }
        
        .toast.show {
            transform: translateX(0);
        }
        
        .toast.success {
            border-left: 4px solid var(--success-color);
        }
        
        .toast.error {
            border-left: 4px solid var(--error-color);
        }
        
        .toast.warning {
            border-left: 4px solid var(--warning-color);
        }
        
        .toast.info {
            border-left: 4px solid var(--accent-color);
        }
        
        .toast-content {
            display: flex;
            align-items: center;
            gap: 0.5rem;
            flex: 1;
        }
        
        .toast-close {
            background: none;
            border: none;
            cursor: pointer;
            color: var(--text-secondary);
            padding: 0.25rem;
            border-radius: 4px;
            transition: var(--transition);
        }
        
        .toast-close:hover {
            background: var(--bg-secondary);
            color: var(--text-primary);
        }
        
        .mobile-menu-toggle.active span:nth-child(1) {
            transform: rotate(45deg) translate(5px, 5px);
        }
        
        .mobile-menu-toggle.active span:nth-child(2) {
            opacity: 0;
        }
        
        .mobile-menu-toggle.active span:nth-child(3) {
            transform: rotate(-45deg) translate(7px, -6px);
        }
        
        .nav.mobile-open {
            display: block;
            position: absolute;
            top: 100%;
            left: 0;
            right: 0;
            background: white;
            box-shadow: var(--shadow-lg);
            padding: 1rem;
        }
        
        .nav.mobile-open .nav-list {
            flex-direction: column;
            gap: 1rem;
        }
        
        .nav.mobile-open .user-actions {
            display: flex;
            margin-top: 1rem;
            padding-top: 1rem;
            border-top: 1px solid var(--border-color);
        }
        
        @media (max-width: 768px) {
            .toast {
                top: 1rem;
                right: 1rem;
                left: 1rem;
                min-width: auto;
            }
        }
    `;
    document.head.appendChild(style);
}

// Export for use in other scripts
window.HomepageManager = HomepageManager;
