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

// Close modal on outside click - DISABLED to prevent accidental data loss
// if (modal) {
//     modal.addEventListener('click', (e) => {
//         if (e.target === modal) {
//             modal.classList.remove('active');
//         }
//     });
// }

// Edit user - FIX LOAD DATA
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async () => {
        const userId = btn.dataset.id;
        if (!userId) {
            showNotification('Invalid user id', 'error');
            return;
        }

        try {
            // Call correct route: /Admin/GetUser/{id}
            const response = await fetch(`/Admin/GetUser/${encodeURIComponent(userId)}`, {
                credentials: 'same-origin'
            });

            if (!response.ok) {
                const text = await response.text();
                console.error('GetUser error:', response.status, text);
                showNotification('Failed to load user data', 'error');
                return;
            }

            const result = await response.json();

            if (!result || !result.success) {
                showNotification(result?.message || 'Failed to load user', 'error');
                return;
            }

            const user = result.data;
            if (!user) {
                showNotification('User data is empty', 'error');
                return;
            }

            modalTitle.textContent = 'Edit User';

            // Support both camelCase and PascalCase returned properties
            const id = user.id ?? user.Id ?? user.userId ?? user.UserId;
            const fullName = user.fullName ?? user.FullName ?? '';
            const email = user.email ?? user.Email ?? '';
            const phoneNumber = user.phoneNumber ?? user.PhoneNumber ?? '';
            const role = user.role ?? user.Role ?? 'User';
            const status = user.status ?? user.Status ?? 'Active';

            document.getElementById('userId').value = id;
            document.getElementById('userName').value = fullName;
            document.getElementById('userEmail').value = email;
            document.getElementById('userPhone').value = phoneNumber;
            document.getElementById('userRole').value = role;
            document.getElementById('userStatus').value = status;

            modal.classList.add('active');
        } catch (error) {
            console.error(error);
            showNotification('Error loading user data', 'error');
        }
    });
});

// Save user (Create or Update)
if (userForm) {
    userForm.addEventListener('submit', async (e) => {
        e.preventDefault();

        const userId = document.getElementById('userId').value;
        const isEdit = !!userId;

        const data = {
            fullName: document.getElementById('userName').value.trim(),
            email: document.getElementById('userEmail').value.trim(),
            phoneNumber: document.getElementById('userPhone').value.trim(),
            role: document.getElementById('userRole').value,
            status: document.getElementById('userStatus').value
        };

        if (!data.fullName || !data.email) {
            showNotification('Full name and email are required', 'error');
            return;
        }

        if (isEdit) {
            // Ensure payload property name matches server model (Id)
            data.id = userId;
        }

        const url = isEdit ? '/Admin/UpdateUser' : '/Admin/CreateUser';

        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data),
                credentials: 'same-origin'
            });

            const result = await response.json();

            if (result.success) {
                showNotification(result.message, 'success');
                setTimeout(() => location.reload(), 800);
            } else {
                showNotification(result.message || 'Failed to save user', 'error');
            }
        } catch (error) {
            console.error(error);
            showNotification('Failed to save user', 'error');
        }
    });
}

// Delete user
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', async () => {
        if (!confirm('Are you sure you want to deactivate this user?')) return;

        const userId = btn.dataset.id;

        try {
            const response = await fetch('/Admin/DeactivateUser', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(userId),
                credentials: 'same-origin'
            });

            const result = await response.json();

            if (result.success) {
                showNotification(result.message, 'success');

                // Update UI immediately
                const row = document.querySelector(`tr[data-user-id="${userId}"]`);
                if (row) {
                    const statusCell = row.querySelector('td:nth-child(4)');
                    if (statusCell) statusCell.innerHTML = `<span class="badge-warning">Inactive</span>`;
                }
            } else {
                showNotification(result.message, 'error');
            }
        } catch (error) {
            console.error(error);
            showNotification('Failed to deactivate user', 'error');
        }
    });
});

// Toggle user status
document.querySelectorAll('.btn-toggle').forEach(btn => {
    btn.addEventListener('click', async () => {
        const userId = btn.dataset.id;

        try {
            const response = await fetch(`/Admin/ToggleUserStatus?id=${encodeURIComponent(userId)}`, {
                method: 'POST',
                credentials: 'same-origin'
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