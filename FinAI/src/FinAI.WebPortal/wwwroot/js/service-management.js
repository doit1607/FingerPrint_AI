// ===== STATE MANAGEMENT =====
let allServices = [];
let filteredServices = [];

// ===== DEBUG: Check modal exists =====
document.addEventListener('DOMContentLoaded', () => {
    console.log('🔍 Checking modal...');
    const modal = document.getElementById('serviceModal');
    console.log('Modal element:', modal);

    const form = document.getElementById('serviceForm');
    console.log('Form element:', form);

    const addBtn = document.getElementById('addServiceBtn');
    console.log('Add button:', addBtn);

    if (!modal) {
        console.error('❌ MODAL NOT FOUND!');
        return;
    }

    if (!form) {
        console.error('❌ FORM NOT FOUND!');
        return;
    }

    console.log('✅ All elements found!');

    // Initialize event listeners
    initializeEventListeners();

    // Load services from API
    loadServices();
});

// ===== INITIALIZE EVENT LISTENERS =====
function initializeEventListeners() {
    // Form submit
    const form = document.getElementById('serviceForm');
    if (form) {
        form.addEventListener('submit', handleFormSubmit);
    }

    // Add service button
    const addServiceBtn = document.getElementById('addServiceBtn');
    if (addServiceBtn) {
        addServiceBtn.addEventListener('click', () => {
            console.log('➕ Add button clicked');
            resetForm();

            const modalTitle = document.getElementById('modalTitle');
            if (modalTitle) {
                modalTitle.textContent = 'Thêm Dịch Vụ Mới';
            }

            openModal();
        });
    }

    // Close modal buttons
    const closeModalBtn = document.getElementById('closeModal');
    const cancelBtn = document.getElementById('cancelBtn');

    if (closeModalBtn) {
        closeModalBtn.addEventListener('click', () => {
            console.log('❌ Close button clicked');
            closeModal();
        });
    }

    if (cancelBtn) {
        cancelBtn.addEventListener('click', () => {
            console.log('🚫 Cancel button clicked');
            closeModal();
        });
    }

    // Close on outside click
    const modal = document.getElementById('serviceModal');
    if (modal) {
        modal.addEventListener('click', (e) => {
            if (e.target === modal) {
                console.log('🖱️ Clicked outside modal');
                closeModal();
            }
        });
    }

    // Search
    const searchInput = document.getElementById('searchInput');
    if (searchInput) {
        let searchTimeout;
        searchInput.addEventListener('input', () => {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => applyFilters(), 500);
        });
    }

    // Status filter
    const statusFilter = document.getElementById('statusFilter');
    if (statusFilter) {
        statusFilter.addEventListener('change', applyFilters);
    }

    // Edit buttons from rendered HTML
    document.querySelectorAll('.btn-edit').forEach(btn => {
        btn.addEventListener('click', () => {
            const id = btn.getAttribute('data-id');
            console.log('✏️ Edit button clicked for ID:', id);
            editService(id);
        });
    });

    // Delete buttons
    document.querySelectorAll('.btn-delete').forEach(btn => {
        btn.addEventListener('click', () => {
            const id = btn.getAttribute('data-id');
            console.log('🗑️ Delete button clicked for ID:', id);
            deleteService(id);
        });
    });

    // Toggle buttons
    document.querySelectorAll('.btn-toggle').forEach(btn => {
        btn.addEventListener('click', () => {
            const id = btn.getAttribute('data-id');
            console.log('🔄 Toggle button clicked for ID:', id);
            toggleServiceStatus(id);
        });
    });
}

// ===== RESET FORM =====
function resetForm() {
    const form = document.getElementById('serviceForm');
    if (form) {
        form.reset();
    }

    // Reset hidden serviceId
    const serviceIdInput = document.getElementById('serviceId');
    if (serviceIdInput) {
        serviceIdInput.value = '';
    }
}

// ===== OPEN MODAL =====
function openModal() {
    console.log('📂 Opening modal...');
    const modal = document.getElementById('serviceModal');
    if (modal) {
        modal.classList.add('active');
        console.log('✅ Modal opened, classes:', modal.className);
    } else {
        console.error('❌ Modal element not found!');
    }
}

// ===== CLOSE MODAL =====
function closeModal() {
    console.log('📁 Closing modal...');
    const modal = document.getElementById('serviceModal');
    if (modal) {
        modal.classList.remove('active');
        console.log('✅ Modal closed');
    }
}

// ===== LOAD ALL SERVICES =====
async function loadServices() {
    try {
        showLoadingSpinner();
        const response = await fetch('/Admin/GetAllServices');
        const result = await response.json();

        if (result.success) {
            allServices = result.data;
            filteredServices = allServices;
            renderServicesTable();
            updateStatistics();
        } else {
            showNotification(result.message || 'Không thể tải danh sách dịch vụ', 'error');
        }
    } catch (error) {
        console.error('Error loading services:', error);
        showNotification('Lỗi khi tải danh sách dịch vụ', 'error');
    } finally {
        hideLoadingSpinner();
    }
}

// ===== RENDER SERVICES TABLE =====
function renderServicesTable() {
    const tbody = document.getElementById('servicesTableBody');
    if (!tbody) {
        console.warn('⚠️ Table body not found, skipping render');
        return;
    }

    if (filteredServices.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center py-5">
                    <div class="empty-state">
                        <i class="bi bi-inbox" style="font-size: 3rem; color: #ccc;"></i>
                        <p class="text-muted">Không tìm thấy dịch vụ nào</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = filteredServices.map((service, index) => `
        <tr data-service-id="${service.serviceId}">
            <td class="text-center">${index + 1}</td>
            <td class="text-center">
                <span style="font-size: 24px;">${service.iconClass || '⭐'}</span>
            </td>
            <td>
                <div>
                    <strong>${escapeHtml(service.serviceName)}</strong>
                    <br>
                    <small class="text-muted">${escapeHtml(service.serviceSlug)}</small>
                </div>
            </td>
            <td>
                <span class="text-truncate d-inline-block" style="max-width: 200px;">
                    ${truncateText(service.description || 'Chưa có mô tả', 60)}
                </span>
            </td>
            <td class="text-end">
                <span class="badge bg-success">${service.formattedPrice}</span>
            </td>
            <td class="text-center">
                <span class="badge bg-info">${service.featureCount} tính năng</span>
            </td>
            <td class="text-center">
                ${service.isPopular ? '<span class="badge bg-warning mb-1">⭐ Phổ biến</span><br>' : ''}
                ${service.isActive
            ? '<span class="badge bg-success">Hoạt động</span>'
            : '<span class="badge bg-secondary">Tạm dừng</span>'}
            </td>
            <td class="text-center">
                <div class="btn-group">
                    <button class="btn btn-sm btn-primary" onclick="editService(${service.serviceId})">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button class="btn btn-sm btn-${service.isActive ? 'warning' : 'success'}" 
                            onclick="toggleServiceStatus(${service.serviceId})">
                        <i class="bi bi-power"></i>
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="deleteService(${service.serviceId})">
                        <i class="bi bi-trash"></i>
                    </button>
                </div>
            </td>
        </tr>
    `).join('');
}

// ===== EDIT SERVICE (FIXED) =====
async function editService(id) {
    console.log('✏️ Editing service ID:', id);
    try {
        const response = await fetch(`/Admin/GetServiceDetail/${id}`);
        const result = await response.json();

        if (result.success) {
            const service = result.data;

            const serviceIdInput = document.getElementById('serviceId');
            const serviceNameInput = document.getElementById('serviceName');
            const serviceDescInput = document.getElementById('serviceDescription');
            const serviceIconInput = document.getElementById('serviceIcon');
            const servicePriceInput = document.getElementById('servicePrice');
            const serviceCurrencyInput = document.getElementById('serviceCurrency');
            const displayOrderInput = document.getElementById('displayOrder');
            const isPopularInput = document.getElementById('serviceIsFeatured');
            const serviceFeaturesInput = document.getElementById('serviceFeatures');
            const serviceStatusInput = document.getElementById('serviceStatus');

            // Populate form với null check
            if (serviceIdInput) serviceIdInput.value = service.serviceId || '';
            if (serviceNameInput) serviceNameInput.value = service.serviceName || '';
            if (serviceDescInput) serviceDescInput.value = service.description || '';
            if (serviceIconInput) serviceIconInput.value = service.iconClass || '⭐';
            if (servicePriceInput) servicePriceInput.value = service.price || 0;
            if (serviceCurrencyInput) serviceCurrencyInput.value = service.currency || 'VNĐ';
            if (displayOrderInput) displayOrderInput.value = service.displayOrder || 0;
            if (isPopularInput) isPopularInput.checked = service.isPopular || false;
            if (serviceStatusInput) {
                serviceStatusInput.value = service.isActive ? 'Active' : 'Inactive';
            }
            // Features
            if (serviceFeaturesInput) {
                const features = service.features || [];
                serviceFeaturesInput.value = features.join('\n');
            }

            // Update modal title
            const modalTitle = document.getElementById('modalTitle');
            if (modalTitle) {
                modalTitle.textContent = 'Chỉnh Sửa Dịch Vụ';
            }

            // Open modal
            openModal();
        } else {
            showNotification(result.message || 'Không thể tải thông tin dịch vụ', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Lỗi khi tải thông tin dịch vụ', 'error');
    }
}

// ===== FORM SUBMIT HANDLER (FIXED) =====
async function handleFormSubmit(e) {
    e.preventDefault();
    console.log('Form submitted');

    const serviceId = document.getElementById('serviceId')?.value || '';
    const serviceName = document.getElementById('serviceName')?.value.trim() || '';
    const serviceDesc = document.getElementById('serviceDescription')?.value.trim() || '';
    const serviceIcon = document.getElementById('serviceIcon')?.value.trim() || '⭐';
    const servicePrice = parseFloat(document.getElementById('servicePrice')?.value) || 0;
    const serviceCurrency = document.getElementById('serviceCurrency')?.value.trim() || 'VNĐ';
    const displayOrder = parseInt(document.getElementById('displayOrder')?.value) || 0;
    const isPopular = document.getElementById('serviceIsFeatured')?.checked || false;
    const featuresText = document.getElementById('serviceFeatures')?.value || '';
    const serviceStatus = document.getElementById('serviceStatus')?.value || 'Active';
    const isActive = serviceStatus === 'Active';
    const isEdit = serviceId !== '';
    const features = featuresText.split('\n').filter(f => f.trim() !== '');

    if (features.length === 0) {
        showNotification('Vui lòng thêm ít nhất 1 tính năng', 'warning');
        return;
    }

    const data = {
        ServiceName: serviceName,
        Description: serviceDesc,
        IconClass: serviceIcon,
        Price: servicePrice,
        Currency: serviceCurrency,
        Features: features,
        IsPopular: isPopular,
        DisplayOrder: displayOrder,
        IsActive : isActive
    };

    if (!data.ServiceName) {
        showNotification('Vui lòng nhập tên dịch vụ', 'warning');
        return;
    }

    if (data.Price <= 0) {
        showNotification('Giá dịch vụ phải lớn hơn 0', 'warning');
        return;
    }

    const url = isEdit ? `/Admin/UpdateExistingService/${serviceId}` : '/Admin/CreateNewService';
    const method = isEdit ? 'PUT' : 'POST';

    try {
        showLoadingSpinner();
        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });

        const result = await response.json();

        if (result.success) {
            showNotification(result.message, 'success');
            closeModal();
            resetForm();
            await loadServices();
        } else {
            showNotification(result.message || 'Lỗi khi lưu dịch vụ', 'error');
        }
    } catch (error) {
        console.error('Error saving service:', error);
        showNotification('Lỗi khi lưu dịch vụ', 'error');
    } finally {
        hideLoadingSpinner();
    }
}

// ===== DELETE SERVICE =====
async function deleteService(id) {
    if (!confirm('⚠️ Bạn có chắc chắn muốn xóa dịch vụ này?\n\nHành động này không thể hoàn tác!')) {
        return;
    }

    try {
        showLoadingSpinner();
        const response = await fetch(`/Admin/DeleteExistingService/${id}`, {
            method: 'DELETE'
        });

        const result = await response.json();

        if (result.success) {
            showNotification(result.message, 'success');
            await loadServices();
        } else {
            showNotification(result.message || 'Không thể xóa dịch vụ', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Lỗi khi xóa dịch vụ', 'error');
    } finally {
        hideLoadingSpinner();
    }
}

// ===== TOGGLE SERVICE STATUS =====
async function toggleServiceStatus(id) {
    try {
        showLoadingSpinner();
        const response = await fetch(`/Admin/ToggleServiceActiveStatus/${id}`, {
            method: 'POST'
        });

        const result = await response.json();

        if (result.success) {
            showNotification(result.message, 'success');
            await loadServices();
        } else {
            showNotification(result.message || 'Không thể thay đổi trạng thái', 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Lỗi khi thay đổi trạng thái', 'error');
    } finally {
        hideLoadingSpinner();
    }
}

// ===== SEARCH & FILTER =====
function applyFilters() {
    const searchInput = document.getElementById('searchInput');
    const statusFilter = document.getElementById('statusFilter');

    const searchTerm = searchInput ? searchInput.value.toLowerCase() : '';
    const status = statusFilter ? statusFilter.value : 'All';

    filteredServices = allServices.filter(service => {
        const matchSearch = !searchTerm ||
            service.serviceName.toLowerCase().includes(searchTerm) ||
            (service.description && service.description.toLowerCase().includes(searchTerm));

        const matchStatus = status === 'All' ||
            (status === 'Active' && service.isActive) ||
            (status === 'Inactive' && !service.isActive);

        return matchSearch && matchStatus;
    });

    renderServicesTable();
    updateStatistics();
}

// ===== STATISTICS =====
function updateStatistics() {
    const totalServices = allServices.length;
    const activeServices = allServices.filter(s => s.isActive).length;

    const totalEl = document.getElementById('totalServices');
    const activeEl = document.getElementById('activeServices');

    if (totalEl) totalEl.textContent = totalServices;
    if (activeEl) activeEl.textContent = activeServices;
}

// ===== HELPER FUNCTIONS =====
function truncateText(text, maxLength) {
    if (!text || text.length <= maxLength) return text || '';
    return text.substring(0, maxLength) + '...';
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function showLoadingSpinner() {
    const spinner = document.getElementById('loadingSpinner');
    if (spinner) spinner.style.display = 'flex';
}

function hideLoadingSpinner() {
    const spinner = document.getElementById('loadingSpinner');
    if (spinner) spinner.style.display = 'none';
}

function showNotification(message, type = 'info') {
    const icons = {
        success: '✅',
        error: '❌',
        warning: '⚠️',
        info: 'ℹ️'
    };

    alert(`${icons[type] || icons.info} ${message}`);
}

// Make functions globally accessible
window.editService = editService;
window.deleteService = deleteService;
window.toggleServiceStatus = toggleServiceStatus;