// ✅ LOAD THEME - CHỈ light/dark
(function() {
    const savedTheme = localStorage.getItem('adminTheme') || 'light';
    
    // Apply theme immediately
    document.documentElement.setAttribute('data-theme', savedTheme);
    
    if (document.body) {
        document.body.setAttribute('data-theme', savedTheme);
    } else {
        document.addEventListener('DOMContentLoaded', function() {
            document.body.setAttribute('data-theme', savedTheme);
        });
    }
})();