// wwwroot/js/alphanumeric-validator.js

(function ($) {
    // Add custom validation method
    $.validator.addMethod("alphanumeric", function (value, element, params) {
        // Allow empty values (let [Required] handle that)
        if (!value || value.trim() === '') {
            return true;
        }

        // Check if value contains only letters and numbers
        var alphanumericRegex = /^[a-zA-Z0-9]+$/;
        return alphanumericRegex.test(value);
    });

    // Register the unobtrusive adapter
    $.validator.unobtrusive.adapters.add("alphanumeric", [], function (options) {
        options.rules["alphanumeric"] = true;
        options.messages["alphanumeric"] = options.message;
    });
})(jQuery);