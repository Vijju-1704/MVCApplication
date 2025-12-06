// Custom validation rule: Valid Indian phone number (strict 10 digits, starts with 6-9)
$.validator.addMethod("indianphone", function (value, element) {
    // Remove all spaces, dashes, parentheses
    var cleanValue = value.replace(/[\s()-]/g, '');

    // Must be exactly 10 digits and start with 6, 7, 8, or 9
    return this.optional(element) || /^[6-9]\d{9}$/.test(cleanValue);
}, "Please enter a valid 10-digit Indian mobile number (must start with 6, 7, 8, or 9)");

// Real-time phone number validation feedback
$('#PhoneNumber').on('keyup', function () {
    var phone = $(this).val().replace(/[\s()-]/g, '');

    $('.phone-indicator').remove();

    if (phone.length > 0) {
        if (/^[6-9]\d{9}$/.test(phone)) {
            $(this).after('<div class="phone-indicator small mt-1 text-success">✓ Valid Indian mobile number</div>');
            $(this).removeClass('is-invalid').addClass('is-valid');
        } else if (phone.length < 10) {
            $(this).after('<div class="phone-indicator small mt-1 text-warning">' + phone.length + '/10 digits entered</div>');
            $(this).removeClass('is-valid is-invalid');
        } else if (phone.length > 10) {
            $(this).after('<div class="phone-indicator small mt-1 text-danger">✗ Too many digits (maximum 10 digits allowed)</div>');
            $(this).removeClass('is-valid').addClass('is-invalid');
        } else if (!/^[6-9]/.test(phone)) {
            $(this).after('<div class="phone-indicator small mt-1 text-danger">✗ Must start with 6, 7, 8, or 9</div>');
            $(this).removeClass('is-valid').addClass('is-invalid');
        } else {
            $(this).after('<div class="phone-indicator small mt-1 text-danger">✗ Invalid mobile number</div>');
            $(this).removeClass('is-valid').addClass('is-invalid');
        }
    } else {
        $(this).removeClass('is-valid is-invalid');
    }
});