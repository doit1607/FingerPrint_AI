// Modal functionality
const modal = document.getElementById('serviceModal');
const addServiceBtn = document.getElementById('addServiceBtn');
const closeModal = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const serviceForm = document.getElementById('serviceForm');
const modalTitle = document.getElementById('modalTitle');

// Open modal for adding service
addServiceBtn.addEventListener('click', () => {
    modalTitle.textContent = 'Add New Service';
    serviceForm.reset();
    document.getElementById('serviceId').value = '';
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

// Edit service
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async () => {
        const serviceId = btn.dataset.id;
        
        try {
            const response = await fetch(`/Admin/GetService?id=${serviceId}`);
            const result = await response.json();
            
            if (result.success) {
                modalTitle.textContent = 'Edit Service';
                document.getElementById('serviceId').value = result.data.id;
                document.getElementById('serviceName').value = result.data.name;
                document.getElementById('serviceDescription').value = result.data.description;
                document.getElementById('serviceCategory').value = result.data.category;
                document.getElementById('servicePrice').value = result.data.price;
                document.getElementById('servicePricing').value = result.data.pricingModel;
                document.getElementById('serviceStatus').value = result.data.status;
                document.getElementById('serviceIcon').value = result.data.iconClass;
                document.getElementById('serviceFeatures').value = result.data.features.join('\n');
                modal.classList.add('active');
            } else {
                showNotification('Error loading service data', 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Failed to load service data', 'error');
        }
    });
});

// Save service (Create or Update)
serviceForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const serviceId = document.getElementById('serviceId').value;
    const isEdit = serviceId !== '';
    
    const featuresText = document.getElementById('serviceFeatures').value;
    const features = featuresText.split('\n').filter(f => f.trim() !== '');
    
    const data = {
        name: document.getElementById('serviceName').value,
        description: document.getElementById('serviceDescription').value,
        category: document.getElementById('serviceCategory').value,
        price: parseFloat(document.getElementById('servicePrice').value),
        pricingModel: document.getElementById('servicePricing').value,
        status: document.getElementById('serviceStatus').value,
        iconClass: document.getElementById('serviceIcon').value,
        features: features
    };
    
    if (isEdit) {
        data.id = parseInt(serviceId);
    }
    
    const url = isEdit ? '/Admin/UpdateService' : '/Admin/CreateService';
    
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
        showNotification('Failed to save service', 'error');
    }
});

// Delete service
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', async () => {
        if (confirm('Are you sure you want to delete this service? This action cannot be undone.')) {
            const serviceId = btn.dataset.id;
            
            try {
                const response = await fetch(`/Admin/DeleteService?id=${serviceId}`, {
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
                showNotification('Failed to delete service', 'error');
            }
        }
    });
});

// Toggle service status
document.querySelectorAll('.btn-toggle').forEach(btn => {
    btn.addEventListener('click', async () => {
        const serviceId = btn.dataset.id;
        
        try {
            const response = await fetch(`/Admin/ToggleServiceStatus?id=${serviceId}`, {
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
const categoryFilter = document.getElementById('categoryFilter');
const statusFilter = document.getElementById('statusFilter');

categoryFilter.addEventListener('change', applyFilters);
statusFilter.addEventListener('change', applyFilters);

function applyFilters() {
    const searchTerm = searchInput.value;
    const category = categoryFilter.value;
    const status = statusFilter.value;
    
    const url = new URL(window.location.href);
    url.searchParams.set('searchTerm', searchTerm);
    url.searchParams.set('categoryFilter', category);
    url.searchParams.set('statusFilter', status);
    url.searchParams.set('page', '1');
    
    window.location.href = url.toString();
}

// Notification helper
function showNotification(message, type = 'info') {
    alert(message);
}