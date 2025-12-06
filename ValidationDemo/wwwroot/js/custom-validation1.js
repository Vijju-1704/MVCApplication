// Custom validation rule: Email with regex (stricter validation)
$.validator.addMethod("customemail", function (value, element) {
    // RFC 5322 compliant email regex (simplified version)
    var emailRegex = /^[a-zA-Z0-9.!#$%&'*+\/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$/;
    return this.optional(element) || emailRegex.test(value);
}, "Please enter a valid email address");

// Real-time email validation feedback
$('#Email').on('keyup', function () {
    var email = $(this).val().trim();
    var emailRegex = /^[a-zA-Z0-9.!#$%&'*+\/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$/;

    $('.email-indicator').remove();

    if (email.length > 0) {
        if (email.indexOf(' ') !== -1) {
            $(this).after('<div class="email-indicator small mt-1 text-danger">✗ Email cannot contain spaces</div>');
            $(this).removeClass('is-valid').addClass('is-invalid');
        } else if (!email.includes('@')) {
            $(this).after('<div class="email-indicator small mt-1 text-warning">Email must contain @ symbol</div>');
            $(this).removeClass('is-valid is-invalid');
        } else if ((email.match(/@/g) || []).length > 1) {
            $(this).after('<div class="email-indicator small mt-1 text-danger">✗ Email cannot have multiple @ symbols</div>');
            $(this).removeClass('is-valid').addClass('is-invalid');
        } else if (emailRegex.test(email)) {
            $(this).after('<div class="email-indicator small mt-1 text-success">✓ Valid email address</div>');
            $(this).removeClass('is-invalid').addClass('is-valid');
        } else {
            $(this).after('<div class="email-indicator small mt-1 text-danger">✗ Invalid email format</div>');
            $(this).removeClass('is-valid').addClass('is-invalid');
        }
    } else {
        $(this).removeClass('is-valid is-invalid');
    }
});