// User Management JavaScript - FIX LOAD USER DATA

// Modal functionality
const modal = document.getElementById('userModal');
const addUserBtn = document.getElementById('addUserBtn');
const closeModal = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const userForm = document.getElementById('userForm');
const modalTitle = document.getElementById('modalTitle');

// Open modal for adding user
if (addUserBtn) {
    addUserBtn.addEventListener('click', () => {
        modalTitle.textContent = 'Add New User';
        userForm.reset();
        document.getElementById('userId').value = '';
        modal.classList.add('active');
    });
}

// Close modal
if (closeModal) {
    closeModal.addEventListener('click', () => {
        modal.classList.remove('active');
    });
}

if (cancelBtn) {
    cancelBtn.addEventListener('click', () => {
        modal.classList.remove('active');
    });
}

// Close modal on outside click
if (modal) {
    modal.addEventListener('click', (e) => {
        if (e.target === modal) {
            modal.classList.remove('active');
        }
    });
}

// Edit user - FIX LOAD DATA
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async () => {
        const userId = btn.dataset.id;
        console.log('Loading user with ID:', userId); // ✅ Debug log
        
        try {
            const response = await fetch(`/Admin/GetUser?id=${userId}`);
            console.log('Response status:', response.status); // ✅ Debug log
            
            const result = await response.json();
            console.log('Response data:', result); // ✅ Debug log
            
            if (result.success) {
                const user = result.data;
                modalTitle.textContent = 'Edit User';
                
                // ✅ Populate form fields
                document.getElementById('userId').value = user.id;
                document.getElementById('userName').value = user.name || '';
                document.getElementById('userEmail').value = user.email || '';
                document.getElementById('userPhone').value = user.phone || '';
                document.getElementById('userRole').value = user.role || 'User';
                document.getElementById('userStatus').value = user.status || 'Active';
                
                modal.classList.add('active');
            } else {
                console.error('Failed to load user:', result.message);
                showNotification(result.message || 'Failed to load user data', 'error');
            }
        } catch (error) {
            console.error('Error loading user:', error);
            showNotification('Failed to load user data. Check console for details.', 'error');
        }
    });
});

// Save user (Create or Update)
if (userForm) {
    userForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        
        const userId = document.getElementById('userId').value;
        const isEdit = userId !== '';
        
        const data = {
            name: document.getElementById('userName').value,
            email: document.getElementById('userEmail').value,
            phone: document.getElementById('userPhone').value,
            role: document.getElementById('userRole').value,
            status: document.getElementById('userStatus').value
        };
        
        if (isEdit) {
            data.id = parseInt(userId);
        }
        
        const url = isEdit ? '/Admin/UpdateUser' : '/Admin/CreateUser';
        
        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data)
            });
            
            const result = await response.json();
            
            if (result.success) {
                showNotification(result.message, 'success');
                setTimeout(() => location.reload(), 1000);
            } else {
                showNotification(result.message, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Failed to save user', 'error');
        }
    });
}

// Delete user
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', async () => {
        if (confirm('Are you sure you want to delete this user? This action cannot be undone.')) {
            const userId = btn.dataset.id;
            
            try {
                const response = await fetch(`/Admin/DeleteUser?id=${userId}`, {
                    method: 'POST'
                });
                
                const result = await response.json();
                
                if (result.success) {
                    showNotification(result.message, 'success');
                    setTimeout(() => location.reload(), 1000);
                } else {
                    showNotification(result.message, 'error');
                }
            } catch (error) {
                console.error('Error:', error);
                showNotification('Failed to delete user', 'error');
            }
        }
    });
});

// Toggle user status
document.querySelectorAll('.btn-toggle').forEach(btn => {
    btn.addEventListener('click', async () => {
        const userId = btn.dataset.id;
        
        try {
            const response = await fetch(`/Admin/ToggleUserStatus?id=${userId}`, {
                method: 'POST'
            });
            
            const result = await response.json();
            
            if (result.success) {
                showNotification(result.message, 'success');
                setTimeout(() => location.reload(), 1000);
            } else {
                showNotification(result.message, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Failed to toggle user status', 'error');
        }
    });
});

// Search functionality
const searchInput = document.getElementById('searchInput');
let searchTimeout;

if (searchInput) {
    searchInput.addEventListener('input', () => {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(() => {
            applyFilters();
        }, 500);
    });
}

// Filter functionality
const roleFilter = document.getElementById('roleFilter');
const statusFilter = document.getElementById('statusFilter');

if (roleFilter) {
    roleFilter.addEventListener('change', applyFilters);
}

if (statusFilter) {
    statusFilter.addEventListener('change', applyFilters);
}

function applyFilters() {
    const searchTerm = searchInput ? searchInput.value : '';
    const role = roleFilter ? roleFilter.value : 'All';
    const status = statusFilter ? statusFilter.value : 'All';
    
    const url = new URL(window.location.href);
    url.searchParams.set('searchTerm', searchTerm);
    url.searchParams.set('roleFilter', role);
    url.searchParams.set('statusFilter', status);
    url.searchParams.set('page', '1');
    
    window.location.href = url.toString();
}

// Notification helper
function showNotification(message, type = 'info') {
    const icon = type === 'success' ? '✅' : type === 'error' ? '❌' : 'ℹ️';
    alert(`${icon} ${message}`);
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    console.log('User management page loaded');
});