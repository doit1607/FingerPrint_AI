// Sidebar Toggle
const sidebar = document.getElementById('sidebar');
const sidebarToggle = document.getElementById('sidebarToggle');
const mainContent = document.getElementById('mainContent');

// Handle sidebar toggle for all screen sizes
if (sidebarToggle && sidebar) {
    sidebarToggle.addEventListener('click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        
        if (window.innerWidth <= 480) {
            // Mobile: Toggle 'open' class
            sidebar.classList.toggle('open');
        } else {
            // Desktop/Tablet: Toggle 'collapsed' class
            sidebar.classList.toggle('collapsed');
        }
    });

    // Close sidebar when clicking outside on mobile
    if (window.innerWidth <= 480) {
        document.addEventListener('click', (e) => {
            if (!sidebar.contains(e.target) && !sidebarToggle.contains(e.target) && sidebar.classList.contains('open')) {
                sidebar.classList.remove('open');
            }
        });
    }

    // Handle window resize
    window.addEventListener('resize', () => {
        if (window.innerWidth > 480) {
            sidebar.classList.remove('open');
        } else {
            sidebar.classList.remove('collapsed');
        }
    });
}

// Theme Switcher
const themeToggle = document.getElementById('themeToggle');
const themeMenu = document.getElementById('themeMenu');
const themeOptions = document.querySelectorAll('.theme-option');

// Load saved theme from localStorage
const savedTheme = localStorage.getItem('adminTheme') || 'purple';
document.body.setAttribute('data-theme', savedTheme);

// Update active theme option
function updateActiveTheme(theme) {
    themeOptions.forEach(option => {
        if (option.getAttribute('data-theme') === theme) {
            option.classList.add('active');
        } else {
            option.classList.remove('active');
        }
    });
}

updateActiveTheme(savedTheme);

// Toggle theme menu
if (themeToggle && themeMenu) {
    themeToggle.addEventListener('click', (e) => {
        e.preventDefault();
        e.stopPropagation();
        themeMenu.classList.toggle('active');
    });

    // Close theme menu when clicking outside
    document.addEventListener('click', (e) => {
        if (!themeMenu.contains(e.target) && !themeToggle.contains(e.target)) {
            themeMenu.classList.remove('active');
        }
    });

    // Handle theme selection
    themeOptions.forEach(option => {
        option.addEventListener('click', (e) => {
            e.preventDefault();
            const theme = option.getAttribute('data-theme');
            
            // Update body theme
            document.body.setAttribute('data-theme', theme);
            
            // Save to localStorage
            localStorage.setItem('adminTheme', theme);
            
            // Update active state
            updateActiveTheme(theme);
            
            // Update charts colors
            updateChartsTheme(theme);
            
            // Close menu
            themeMenu.classList.remove('active');
            
            // Show notification
            showThemeNotification(theme);
        });
    });
}

// Theme notification
function showThemeNotification(theme) {
    const notification = document.createElement('div');
    notification.style.cssText = `
        position: fixed;
        bottom: 30px;
        right: 30px;
        background: var(--primary-color);
        color: white;
        padding: 15px 25px;
        border-radius: 10px;
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
        z-index: 10000;
        font-weight: 500;
        animation: slideIn 0.3s ease;
    `;
    notification.textContent = `Theme changed to ${theme.charAt(0).toUpperCase() + theme.slice(1)}`;
    
    document.body.appendChild(notification);
    
    setTimeout(() => {
        notification.style.animation = 'slideOut 0.3s ease';
        setTimeout(() => notification.remove(), 300);
    }, 2000);
}

// Add animation styles
const style = document.createElement('style');
style.textContent = `
    @keyframes slideIn {
        from {
            transform: translateX(400px);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
    @keyframes slideOut {
        from {
            transform: translateX(0);
            opacity: 1;
        }
        to {
            transform: translateX(400px);
            opacity: 0;
        }
    }
`;
document.head.appendChild(style);

// Get theme color
function getThemeColor(theme) {
    const colors = {
        purple: '#667eea',
        blue: '#2196F3',
        green: '#4CAF50',
        orange: '#FF9800',
        red: '#F44336',
        dark: '#424242'
    };
    return colors[theme] || colors.purple;
}

// Update charts with theme colors
function updateChartsTheme(theme) {
    const themeColor = getThemeColor(theme);
    
    // Update revenue chart if exists
    if (window.revenueChartInstance) {
        window.revenueChartInstance.data.datasets[0].borderColor = themeColor;
        window.revenueChartInstance.data.datasets[0].backgroundColor = `${themeColor}1A`;
        window.revenueChartInstance.options.plugins.tooltip.borderColor = themeColor;
        window.revenueChartInstance.update();
    }
    
    // Update activity chart if exists
    if (window.activityChartInstance) {
        window.activityChartInstance.data.datasets[0].backgroundColor[0] = themeColor;
        window.activityChartInstance.update();
    }
}

// Revenue Chart
const revenueCtx = document.getElementById('revenueChart');
if (revenueCtx) {
    const currentTheme = document.body.getAttribute('data-theme') || 'purple';
    const themeColor = getThemeColor(currentTheme);
    
    window.revenueChartInstance = new Chart(revenueCtx, {
        type: 'line',
        data: {
            labels: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            datasets: [{
                label: 'Revenue',
                data: [12000, 19000, 15000, 25000, 22000, 30000, 28000],
                borderColor: themeColor,
                backgroundColor: `${themeColor}1A`,
                tension: 0.4,
                fill: true,
                borderWidth: 3
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: false
                },
                tooltip: {
                    mode: 'index',
                    intersect: false,
                    backgroundColor: 'rgba(0, 0, 0, 0.8)',
                    padding: 12,
                    titleColor: '#fff',
                    bodyColor: '#fff',
                    borderColor: themeColor,
                    borderWidth: 1
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        callback: function(value) {
                            return '$' + value.toLocaleString();
                        }
                    },
                    grid: {
                        color: 'rgba(0, 0, 0, 0.05)'
                    }
                },
                x: {
                    grid: {
                        display: false
                    }
                }
            }
        }
    });
}

// Activity Chart
const activityCtx = document.getElementById('activityChart');
if (activityCtx) {
    const currentTheme = document.body.getAttribute('data-theme') || 'purple';
    const themeColor = getThemeColor(currentTheme);
    
    window.activityChartInstance = new Chart(activityCtx, {
        type: 'doughnut',
        data: {
            labels: ['Active Users', 'Inactive Users', 'New Users'],
            datasets: [{
                data: [850, 234, 200],
                backgroundColor: [
                    themeColor,
                    '#dc3545',
                    '#28a745'
                ],
                borderWidth: 0
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        padding: 15,
                        font: {
                            size: 12
                        }
                    }
                },
                tooltip: {
                    backgroundColor: 'rgba(0, 0, 0, 0.8)',
                    padding: 12,
                    titleColor: '#fff',
                    bodyColor: '#fff'
                }
            }
        }
    });
}

// Active navigation highlighting
const navItems = document.querySelectorAll('.nav-item');
const currentPath = window.location.pathname;

navItems.forEach(item => {
    const itemHref = item.getAttribute('href');
    if (itemHref && itemHref === currentPath) {
        navItems.forEach(nav => nav.classList.remove('active'));
        item.classList.add('active');
    }
});

// Smooth scroll for tables
const tables = document.querySelectorAll('.table-responsive');
tables.forEach(table => {
    table.style.scrollBehavior = 'smooth';
});

// Auto-update stats (simulate real-time updates)
function updateStats() {
    const statValues = document.querySelectorAll('.stat-content h3');
    statValues.forEach(stat => {
        const currentValue = parseInt(stat.textContent.replace(/[^0-9]/g, ''));
        if (!isNaN(currentValue)) {
            const change = Math.floor(Math.random() * 10) - 5;
            const newValue = currentValue + change;
            if (newValue > 0) {
                const prefix = stat.textContent.match(/^\$/);
                stat.textContent = prefix ? '$' + newValue.toLocaleString() : newValue.toLocaleString();
            }
        }
    });
}

// Update stats every 30 seconds (optional - uncomment to enable)
// setInterval(updateStats, 30000);