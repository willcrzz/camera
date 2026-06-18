(function($) {
    "use strict";

    // Sidebar toggle
    document.getElementById('sidebarToggle')?.addEventListener('click', function(e) {
        e.preventDefault();
        document.getElementById('layoutSidenav_nav')?.classList.toggle('sb-sidenav-toggled');
    });

    // Auto-resolve sidebar toggle on resize
    window.addEventListener('resize', function() {
        if (window.innerWidth > 992) {
            document.getElementById('layoutSidenav_nav')?.classList.remove('sb-sidenav-toggled');
        }
    });

    // Toast notification helper
    window.showToast = function(message, type) {
        type = type || 'info';
        var toast = document.createElement('div');
        toast.className = 'toast align-items-center text-white bg-' + type + ' border-0 position-fixed bottom-0 end-0 m-3';
        toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', 'assertive');
        toast.setAttribute('aria-atomic', 'true');
        toast.innerHTML = '<div class="d-flex"><div class="toast-body">' + message + '</div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div>';
        document.body.appendChild(toast);
        var bsToast = new bootstrap.Toast(toast);
        bsToast.show();
        toast.addEventListener('hidden.bs.toast', function() {
            toast.remove();
        });
    };

    // Confirm dialog helper
    window.confirmAction = function(message) {
        return confirm(message || 'Tem certeza?');
    };

    // Auto-close alerts
    document.querySelectorAll('.alert-dismissible').forEach(function(alert) {
        setTimeout(function() {
            var bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        }, 5000);
    });

    // Tooltips
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function(el) {
        new bootstrap.Tooltip(el);
    });

})(jQuery);
