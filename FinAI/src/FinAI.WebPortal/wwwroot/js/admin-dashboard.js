// ========================================
// ADMIN DASHBOARD JAVASCRIPT
// ========================================

// ✅ KIỂM TRA CHART.JS CHỈ KHI CÓ CANVAS ELEMENT
document.addEventListener('DOMContentLoaded', function () {
    // Theme Management
    loadTheme();

    // Sidebar Toggle
    const sidebar = document.querySelector('.sidebar');
    const toggleBtn = document.querySelector('.toggle-btn');
    const mainContent = document.getElementById('mainContent');

    if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
            sidebar?.classList.toggle('collapsed');
        });
    }

    // ✅ SIMPLE THEME TOGGLE - Light/Dark only
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = document.getElementById('themeIcon');

    if (themeToggle && themeIcon) {
        themeToggle.addEventListener('click', () => {
            const currentTheme = document.body.getAttribute('data-theme');
            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
            
            applyTheme(newTheme);
            updateThemeIcon(newTheme);
        });
    }

    // ✅ CHỈ INIT CHARTS KHI CÓ CANVAS ELEMENTS
    const revenueCanvas = document.getElementById('revenueChart');
    const activityCanvas = document.getElementById('activityChart');

    if (revenueCanvas || activityCanvas) {
        // Kiểm tra Chart.js đã load chưa
        if (typeof Chart === 'undefined') {
            console.warn('⚠️ Chart.js not loaded. Charts will not be rendered.');
            return;
        }

        console.log('✅ Chart.js loaded successfully');

        // Init Revenue Chart
        if (revenueCanvas) {
            const revenueCtx = revenueCanvas.getContext('2d');
            new Chart(revenueCtx, {
                type: 'line',
                data: {
                    labels: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
                    datasets: [{
                        label: 'Revenue',
                        data: [12000, 19000, 15000, 25000, 22000, 30000, 28000],
                        borderColor: '#667eea',
                        backgroundColor: 'rgba(102, 126, 234, 0.1)',
                        tension: 0.4,
                        fill: true
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false }
                    },
                    scales: {
                        y: { beginAtZero: true }
                    }
                }
            });
        }

        // Init Activity Chart
        if (activityCanvas) {
            const activityCtx = activityCanvas.getContext('2d');
            new Chart(activityCtx, {
                type: 'bar',
                data: {
                    labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun'],
                    datasets: [{
                        label: 'Active Users',
                        data: [450, 520, 480, 600, 580, 650],
                        backgroundColor: 'rgba(102, 126, 234, 0.8)',
                        borderRadius: 8
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false }
                    },
                    scales: {
                        y: { beginAtZero: true }
                    }
                }
            });
        }
    }
});

// ✅ Theme Functions
function loadTheme() {
    const savedTheme = localStorage.getItem('adminTheme') || 'light';
    applyTheme(savedTheme);
    updateThemeIcon(savedTheme);
}

function applyTheme(theme) {
    document.body.setAttribute('data-theme', theme);
    localStorage.setItem('adminTheme', theme);
}

function updateThemeIcon(theme) {
    const themeIcon = document.getElementById('themeIcon');
    if (themeIcon) {
        if (theme === 'dark') {
            themeIcon.className = 'bi bi-sun-fill'; // Sun icon for dark mode
        } else {
            themeIcon.className = 'bi bi-moon-fill'; // Moon icon for light mode
        }
    }
}

// ✅ Keep this for backward compatibility
function changeTheme(theme) {
    applyTheme(theme);
    updateThemeIcon(theme);
}