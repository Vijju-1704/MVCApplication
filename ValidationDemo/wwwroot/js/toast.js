const Toast = {
    container: null,

    init() {
        // Create container if it doesn't exist
        if (!this.container) {
            this.container = document.createElement('div');
            this.container.className = 'toast-container';
            document.body.appendChild(this.container);
        }
    },

    show(message, type = 'info', duration = 3000) {
        this.init();

        // Create toast element
        const toast = document.createElement('div');
        toast.className = `toast toast-${type}`;

        // Get icon based on type
        const icon = this.getIcon(type);

        // Get title based on type
        const title = this.getTitle(type);

        // Build toast HTML
        toast.innerHTML = `
            <div class="toast-icon">${icon}</div>
            <div class="toast-content">
                <div class="toast-title">${title}</div>
                <div class="toast-message">${message}</div>
            </div>
            <button class="toast-close" onclick="Toast.close(this.parentElement)">×</button>
            <div class="toast-progress"></div>
        `;

        // Add to container
        this.container.appendChild(toast);

        // Auto close after duration
        setTimeout(() => {
            this.close(toast);
        }, duration);
    },

    close(toast) {
        toast.classList.add('hiding');
        setTimeout(() => {
            if (toast.parentElement) {
                toast.parentElement.removeChild(toast);
            }
        }, 300);
    },

    getIcon(type) {
        const icons = {
            success: '✓',
            error: '✕',
            warning: '⚠',
            info: 'ℹ'
        };
        return icons[type] || icons.info;
    },

    getTitle(type) {
        const titles = {
            success: 'Success',
            error: 'Error',
            warning: 'Warning',
            info: 'Information'
        };
        return titles[type] || titles.info;
    },

    // Shorthand methods
    success(message, duration) {
        this.show(message, 'success', duration);
    },

    error(message, duration) {
        this.show(message, 'error', duration);
    },

    warning(message, duration) {
        this.show(message, 'warning', duration);
    },

    info(message, duration) {
        this.show(message, 'info', duration);
    }
};

// Auto-show toasts from TempData on page load
document.addEventListener('DOMContentLoaded', function () {
    // Check for success message
    const successMessage = document.querySelector('[data-toast-success]');
    if (successMessage) {
        Toast.success(successMessage.getAttribute('data-toast-success'));
    }

    // Check for error message
    const errorMessage = document.querySelector('[data-toast-error]');
    if (errorMessage) {
        Toast.error(errorMessage.getAttribute('data-toast-error'));
    }

    // Check for warning message
    const warningMessage = document.querySelector('[data-toast-warning]');
    if (warningMessage) {
        Toast.warning(warningMessage.getAttribute('data-toast-warning'));
    }

    // Check for info message
    const infoMessage = document.querySelector('[data-toast-info]');
    if (infoMessage) {
        Toast.info(infoMessage.getAttribute('data-toast-info'));
    }
});