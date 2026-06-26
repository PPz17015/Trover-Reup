/**
 * Authentication JavaScript for Razor Pages
 * Simple functionality for auth pages
 */

document.addEventListener('DOMContentLoaded', function () {
    // Initialize password toggles
    initPasswordToggles();

    // Initialize form validation
    initFormValidation();

    // Initialize loading states
    initLoadingStates();
});

// Password toggle functionality
function initPasswordToggles() {
    const toggleButtons = document.querySelectorAll('.input-toggle');

    toggleButtons.forEach(button => {
        button.addEventListener('click', function () {
            const input = this.parentElement.querySelector('input');
            const icon = this.querySelector('i');

            if (input.type === 'password') {
                input.type = 'text';
                icon.classList.remove('fa-eye');
                icon.classList.add('fa-eye-slash');
            } else {
                input.type = 'password';
                icon.classList.remove('fa-eye-slash');
                icon.classList.add('fa-eye');
            }
        });
    });
}

// Form validation
function initFormValidation() {
    const forms = document.querySelectorAll('.auth-form');

    forms.forEach(form => {
        form.addEventListener('submit', function (e) {
            if (!validateForm(this)) {
        e.preventDefault();
            }
        });

        // Real-time validation
        const inputs = form.querySelectorAll('input[required]');
        inputs.forEach(input => {
            input.addEventListener('blur', function () {
                validateField(this);
            });
        });
    });
}

// Validate individual field
function validateField(field) {
    const value = field.value.trim();
    const fieldName = field.name;
    let isValid = true;
    let errorMessage = '';

    // Remove existing error
    clearFieldError(field);

    // Required validation
    if (field.hasAttribute('required') && !value) {
        isValid = false;
        errorMessage = getFieldLabel(field) + ' là bắt buộc';
    }

    // Email validation
    if (fieldName.includes('Email') && value && !isValidEmail(value)) {
        isValid = false;
        errorMessage = 'Email không hợp lệ';
    }

    // Password validation
    if (fieldName.includes('Password') && value) {
        if (value.length < 8) {
            isValid = false;
            errorMessage = 'Mật khẩu phải có ít nhất 8 ký tự';
        } else if (!isValidPassword(value)) {
            isValid = false;
            errorMessage = 'Mật khẩu phải có chữ hoa, chữ thường và số';
        }
    }

    // Phone validation
    if (fieldName.includes('Phone') && value && !isValidPhone(value)) {
            isValid = false;
        errorMessage = 'Số điện thoại không hợp lệ';
    }

    if (!isValid) {
        showFieldError(field, errorMessage);
        }

        return isValid;
    }

// Validate entire form
function validateForm(form) {
    const inputs = form.querySelectorAll('input[required]');
    let isFormValid = true;

    inputs.forEach(input => {
        if (!validateField(input)) {
            isFormValid = false;
        }
    });

    return isFormValid;
}

// Show field error
function showFieldError(field, message) {
    const errorElement = field.parentElement.querySelector('.form-error') ||
        field.parentElement.parentElement.querySelector('.form-error');

    if (errorElement) {
        errorElement.textContent = message;
        errorElement.classList.add('show');
    }

    field.classList.add('error');
}

// Clear field error
function clearFieldError(field) {
    const errorElement = field.parentElement.querySelector('.form-error') ||
        field.parentElement.parentElement.querySelector('.form-error');

    if (errorElement) {
        errorElement.textContent = '';
        errorElement.classList.remove('show');
    }

    field.classList.remove('error');
}

// Get field label
function getFieldLabel(field) {
    const label = field.parentElement.querySelector('label') ||
        field.parentElement.parentElement.querySelector('label');
    return label ? label.textContent.replace('*', '').trim() : 'Trường này';
}

// Email validation
function isValidEmail(email) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }

// Password validation
function isValidPassword(password) {
    const hasLower = /[a-z]/.test(password);
    const hasUpper = /[A-Z]/.test(password);
    const hasNumber = /\d/.test(password);
    return hasLower && hasUpper && hasNumber;
}

// Phone validation
function isValidPhone(phone) {
    const phoneRegex = /^[0-9+\-\s()]+$/;
    return phoneRegex.test(phone) && phone.replace(/\D/g, '').length >= 10;
}

// Loading states
function initLoadingStates() {
    const forms = document.querySelectorAll('.auth-form');

    forms.forEach(form => {
        form.addEventListener('submit', function () {
            const submitBtn = this.querySelector('button[type="submit"]');
            if (submitBtn) {
                setButtonLoading(submitBtn, true);
                }
            });
        });
    }

// Set button loading state
function setButtonLoading(button, loading) {
            if (loading) {
                button.classList.add('loading');
                button.disabled = true;
            } else {
                button.classList.remove('loading');
                button.disabled = false;
    }
}

// Show toast notification
function showToast(message, type = 'info') {
    const toastContainer = document.getElementById('toastContainer');
    if (!toastContainer) return;

        const toast = document.createElement('div');
        toast.className = `toast ${type}`;
        toast.innerHTML = `
            <span>${message}</span>
            <button class="toast-close" onclick="this.parentElement.remove()">×</button>
        `;
        
    toastContainer.appendChild(toast);
        
    // Show toast
        setTimeout(() => toast.classList.add('show'), 100);
        
        // Auto remove after 5 seconds
        setTimeout(() => {
            toast.classList.remove('show');
            setTimeout(() => toast.remove(), 300);
        }, 5000);
    }

// Show success message
function showSuccess(message) {
    showToast(message, 'success');
}

// Show error message
function showError(message) {
    showToast(message, 'error');
}

// Show warning message
function showWarning(message) {
    showToast(message, 'warning');
}

// Show info message
function showInfo(message) {
    showToast(message, 'info');
}

// Utility functions
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

// Export functions for global use
window.AuthUtils = {
    showToast,
    showSuccess,
    showError,
    showWarning,
    showInfo,
    setButtonLoading,
    validateForm,
    validateField
};