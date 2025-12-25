// Modal functionality
const modal = document.getElementById('userModal');
const addUserBtn = document.getElementById('addUserBtn');
const closeModal = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const userForm = document.getElementById('userForm');
const modalTitle = document.getElementById('modalTitle');
const passwordGroup = document.getElementById('passwordGroup');

// Open modal for adding user
addUserBtn.addEventListener('click', () => {
    modalTitle.textContent = 'Add New User';
    userForm.reset();
    document.getElementById('userId').value = '';
    passwordGroup.style.display = 'block';
    document.getElementById('password').required = true;
    modal.classList.add('active');
});

// Close modal
closeModal.addEventListener('click', () => modal.classList.remove('active'));
cancelBtn.addEventListener('click', () => modal.classList.remove('active'));

// Close modal on outside click
modal.addEventListener('click', (e) => {
    if (e.target === modal) {
        modal.classList.remove('active');
    }
});

// Edit user
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async () => {
        const userId = btn.dataset.id;

        try {
            const response = await fetch(`/Admin/GetUser?id=${userId}`);
            const result = await response.json();

            if (result.success) {
                modalTitle.textContent = 'Edit User';
                document.getElementById('userId').value = result.data.id;
                document.getElementById('fullName').value = result.data.fullName;
                document.getElementById('email').value = result.data.email;
                document.getElementById('role').value = result.data.role;
                document.getElementById('status').value = result.data.status;
                passwordGroup.style.display = 'none';
                document.getElementById('password').required = false;
                modal.classList.add('active');
            } else {
                showNotification('Error loading user data', 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Failed to load user data', 'error');
        }
    });
});

// Save user (Create or Update)
userForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const userId = document.getElementById('userId').value;
    const isEdit = userId !== '';

    const data = {
        fullName: document.getElementById('fullName').value,
        email: document.getElementById('email').value,
        role: document.getElementById('role').value,
        status: document.getElementById('status').value
    };

    if (isEdit) {
        data.id = parseInt(userId);
    } else {
        data.password = document.getElementById('password').value;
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
            const response = await fetch(`/Admin/ToggleStatus?id=${userId}`, {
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
            showNotification('Failed to update status', 'error');
        }
    });
});

// Search functionality
const searchInput = document.getElementById('searchInput');
let searchTimeout;

searchInput.addEventListener('input', () => {
    clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => {
        applyFilters();
    }, 500);
});

// Filter functionality
const roleFilter = document.getElementById('roleFilter');
const statusFilter = document.getElementById('statusFilter');

roleFilter.addEventListener('change', applyFilters);
statusFilter.addEventListener('change', applyFilters);

function applyFilters() {
    const searchTerm = searchInput.value;
    const role = roleFilter.value;
    const status = statusFilter.value;

    const url = new URL(window.location.href);
    url.searchParams.set('searchTerm', searchTerm);
    url.searchParams.set('roleFilter', role);
    url.searchParams.set('statusFilter', status);
    url.searchParams.set('page', '1');

    window.location.href = url.toString();
}

// Notification helper
function showNotification(message, type = 'info') {
    // Simple alert for now - you can replace with a fancy notification library
    alert(message);
}