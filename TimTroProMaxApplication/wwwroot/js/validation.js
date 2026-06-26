/**
 * Validation utilities for forms
 */

// Validation rules
const ValidationRules = {
    required: (value) => value && value.trim().length > 0,
    email: (value) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value),
    phone: (value) => /^[0-9+\-\s()]+$/.test(value) && value.replace(/\D/g, '').length >= 10,
    minLength: (value, min) => value && value.length >= min,
    maxLength: (value, max) => value && value.length <= max,
    password: (value) => {
        if (!value) return false;
        // At least 8 characters, 1 uppercase, 1 lowercase, 1 number, 1 special char
        const regex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/;
        return regex.test(value);
    }
};

// Error messages
const ErrorMessages = {
    required: (field) => `${field} là bắt buộc`,
    email: () => 'Email không hợp lệ',
    phone: () => 'Số điện thoại không hợp lệ',
    minLength: (field, min) => `${field} phải có ít nhất ${min} ký tự`,
    maxLength: (field, max) => `${field} không được quá ${max} ký tự`,
    password: () => 'Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt',
    confirmPassword: () => 'Mật khẩu xác nhận không khớp'
};

// Validate field with rules
function validateField(field, rules = {}) {
    const value = field.value.trim();
    const fieldName = getFieldName(field);
    let isValid = true;
    let errorMessage = '';

    // Clear existing error
    clearFieldError(field);

    // Check each rule
    for (const [rule, ruleValue] of Object.entries(rules)) {
        if (!isValid) break;

        switch (rule) {
            case 'required':
                if (!ValidationRules.required(value)) {
                    isValid = false;
                    errorMessage = ErrorMessages.required(fieldName);
                }
                break;
            case 'email':
                if (value && !ValidationRules.email(value)) {
                    isValid = false;
                    errorMessage = ErrorMessages.email();
                }
                break;
            case 'phone':
                if (value && !ValidationRules.phone(value)) {
                    isValid = false;
                    errorMessage = ErrorMessages.phone();
                }
                break;
            case 'minLength':
                if (value && !ValidationRules.minLength(value, ruleValue)) {
                    isValid = false;
                    errorMessage = ErrorMessages.minLength(fieldName, ruleValue);
                }
                break;
            case 'maxLength':
                if (value && !ValidationRules.maxLength(value, ruleValue)) {
                    isValid = false;
                    errorMessage = ErrorMessages.maxLength(fieldName, ruleValue);
                }
                break;
            case 'password':
                if (value && !ValidationRules.password(value)) {
                    isValid = false;
                    errorMessage = ErrorMessages.password();
                }
                break;
            case 'confirmPassword':
                const passwordField = document.querySelector('input[name*="Password"]:not([name*="Confirm"])');
                if (passwordField && value !== passwordField.value) {
                    isValid = false;
                    errorMessage = ErrorMessages.confirmPassword();
                }
                break;
        }
    }

    if (!isValid) {
        showFieldError(field, errorMessage);
    }

    return isValid;
}

// Get field name for display
function getFieldName(field) {
    const label = field.parentElement.querySelector('label') || 
                 field.parentElement.parentElement.querySelector('label');
    return label ? label.textContent.replace('*', '').trim() : 'Trường này';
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

// Validate form with rules
function validateForm(form, rules = {}) {
    let isFormValid = true;
    const fields = form.querySelectorAll('input[required], input[data-validate]');

    fields.forEach(field => {
        const fieldRules = getFieldRules(field, rules);
        if (!validateField(field, fieldRules)) {
            isFormValid = false;
        }
    });

    return isFormValid;
}

// Get rules for specific field
function getFieldRules(field, globalRules) {
    const fieldName = field.name;
    const fieldRules = {};

    // Add required rule if field is required
    if (field.hasAttribute('required')) {
        fieldRules.required = true;
    }

    // Add email rule for email fields
    if (fieldName.includes('Email') || field.type === 'email') {
        fieldRules.email = true;
    }

    // Add phone rule for phone fields
    if (fieldName.includes('Phone') || field.type === 'tel') {
        fieldRules.phone = true;
    }

    // Add password rules for password fields
    if (fieldName.includes('Password') && !fieldName.includes('Confirm')) {
        fieldRules.password = true;
        fieldRules.minLength = 8;
    }

    // Add confirm password rule
    if (fieldName.includes('ConfirmPassword')) {
        fieldRules.confirmPassword = true;
    }

    // Add min/max length rules
    if (field.hasAttribute('minlength')) {
        fieldRules.minLength = parseInt(field.getAttribute('minlength'));
    }
    if (field.hasAttribute('maxlength')) {
        fieldRules.maxLength = parseInt(field.getAttribute('maxlength'));
    }

    // Merge with global rules
    return { ...fieldRules, ...globalRules };
}

// Initialize validation for form
function initFormValidation(form, rules = {}) {
    const inputs = form.querySelectorAll('input[required], input[data-validate]');
    
    inputs.forEach(input => {
        // Validate on blur
        input.addEventListener('blur', function() {
            const fieldRules = getFieldRules(this, rules);
            validateField(this, fieldRules);
        });

        // Clear error on focus
        input.addEventListener('focus', function() {
            clearFieldError(this);
        });
    });

    // Validate on submit
    form.addEventListener('submit', function(e) {
        if (!validateForm(this, rules)) {
            e.preventDefault();
            return false;
        }
    });
}

// Export functions
window.Validation = {
    validateField,
    validateForm,
    initFormValidation,
    clearFieldError,
    showFieldError,
    ValidationRules,
    ErrorMessages
};