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
        if (revenueCanvas && window.dashboardData) {
            const revenueCtx = revenueCanvas.getContext('2d');

            new Chart(revenueCtx, {
                type: 'line',
                data: {
                    labels: dashboardData.revenueLabels,
                    datasets: [{
                        label: 'Revenue',
                        data: dashboardData.revenueData,
                        borderColor: '#667eea',
                        backgroundColor: 'rgba(102, 126, 234, 0.1)',
                        tension: 0.4,
                        fill: true
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: { legend: { display: false } },
                    scales: { y: { beginAtZero: true } }
                }
            });
        }

        // Init Activity Chart
        if (activityCanvas && window.dashboardData) {
            const activityCtx = activityCanvas.getContext('2d');

            new Chart(activityCtx, {
                type: 'bar',
                data: {
                    labels: dashboardData.activityLabels,
                    datasets: [{
                        label: 'Messages',
                        data: dashboardData.activityData,
                        backgroundColor: 'rgba(102, 126, 234, 0.8)',
                        borderRadius: 8
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: { legend: { display: false } },
                    scales: { y: { beginAtZero: true } }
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