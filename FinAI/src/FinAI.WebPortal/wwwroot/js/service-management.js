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

    // Close on outside click - DISABLED to prevent accidental data loss
    // const modal = document.getElementById('serviceModal');
    // if (modal) {
    //     modal.addEventListener('click', (e) => {
    //         if (e.target === modal) {
    //             console.log('🖱️ Clicked outside modal');
    //             closeModal();
    //         }
    //     });
    // }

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

// ===== RENDER SERVICES GRID =====
function renderServicesTable() {
    const grid = document.getElementById('servicesGrid');
    if (!grid) {
        console.warn('⚠️ Services grid not found, skipping render');
        return;
    }

    if (filteredServices.length === 0) {
        grid.innerHTML = `
            <div style="grid-column: 1 / -1; text-align: center; padding: 3rem;">
                <div class="empty-state">
                    <i class="bi bi-inbox" style="font-size: 3rem; color: #ccc;"></i>
                    <p class="text-muted">Không tìm thấy dịch vụ nào</p>
                </div>
            </div>
        `;
        return;
    }

    grid.innerHTML = filteredServices.map(service => `
        <div class="service-card" data-service-id="${service.serviceId}">
            <div class="service-header">
                <div class="service-actions">
                    <button class="btn-action btn-edit" onclick="editService('${service.serviceId}')" title="Edit Service">
                        <i class="bi bi-pencil-fill"></i>
                    </button>
                    <button class="btn-action btn-toggle" onclick="toggleServiceStatus('${service.serviceId}')" title="Toggle Status">
                        <i class="bi bi-power"></i>
                    </button>
                    <button class="btn-action btn-delete" onclick="deleteService('${service.serviceId}')" title="Delete Service">
                        <i class="bi bi-trash-fill"></i>
                    </button>
                </div>
            </div>
            <div class="service-body">
                <h3>${escapeHtml(service.serviceName)}</h3>
                <p class="service-description">${escapeHtml(service.description || 'Chưa có mô tả')}</p>
                
                <div class="service-meta">
                    <span class="service-category">
                        <i class="bi bi-tag"></i>
                        ${service.serviceType || 'General'}
                    </span>
                    <span class="${service.isActive ? 'badge-success' : 'badge-warning'}">
                        ${service.isActive ? 'Active' : 'Inactive'}
                    </span>
                </div>

                <div class="service-features">
                    ${(service.features || []).slice(0, 3).map(feature => `
                        <span class="feature-tag">
                            <i class="bi bi-check-circle"></i>
                            ${escapeHtml(feature)}
                        </span>
                    `).join('')}
                    ${(service.features || []).length > 3 ? `
                        <span class="feature-tag">
                            <i class="bi bi-three-dots"></i>
                            +${(service.features || []).length - 3} more
                        </span>
                    ` : ''}
                </div>

                <div class="service-footer">
                    <div class="service-price">
                        <span class="price-amount">${service.formattedPrice || service.price + ' ' + service.currency}</span>
                    </div>
                    <div class="service-subscribers">
                        <i class="bi bi-people"></i>
                        <span>${service.totalSubscribers || 0} subscribers</span>
                    </div>
                </div>
            </div>
        </div>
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
            const serviceOriginalPriceInput = document.getElementById('serviceOriginalPrice');
            const servicePricingInput = document.getElementById('servicePricing');
            const serviceCategoryInput = document.getElementById('serviceCategory');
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
            if (serviceOriginalPriceInput) serviceOriginalPriceInput.value = service.originalPrice || '';
            if (servicePricingInput) servicePricingInput.value = service.durationDay || 30;
            if (serviceCategoryInput) serviceCategoryInput.value = service.serviceType || 'AI Services';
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
    const serviceOriginalPrice = document.getElementById('serviceOriginalPrice')?.value ? parseFloat(document.getElementById('serviceOriginalPrice')?.value) : null;
    const servicePricing = parseInt(document.getElementById('servicePricing')?.value) || 30; // DurationDay
    const serviceCurrency = 'VND'; // Fixed currency
    const displayOrder = parseInt(document.getElementById('displayOrder')?.value) || 0;
    const isPopular = document.getElementById('serviceIsFeatured')?.checked || false;
    const featuresText = document.getElementById('serviceFeatures')?.value || '';
    const serviceStatus = document.getElementById('serviceStatus')?.value || 'Active';
    const serviceCategory = document.getElementById('serviceCategory')?.value || 'AI Services';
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
        OriginalPrice: serviceOriginalPrice,
        Currency: serviceCurrency,
        DurationDay: servicePricing,
        ServiceType: serviceCategory,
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
    const method = 'POST';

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
            method: 'POST'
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
    const inactiveServices = allServices.filter(s => !s.isActive).length;
    const totalSubscribers = allServices.reduce((sum, s) => sum + (s.totalSubscribers || 0), 0);

    const totalEl = document.getElementById('totalServices');
    const activeEl = document.getElementById('activeServices');
    const inactiveEl = document.getElementById('inactiveServices');
    const subscribersEl = document.getElementById('totalSubscribers');

    if (totalEl) totalEl.textContent = totalServices;
    if (activeEl) activeEl.textContent = activeServices;
    if (inactiveEl) inactiveEl.textContent = inactiveServices;
    if (subscribersEl) subscribersEl.textContent = totalSubscribers;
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
    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;
    
    const icons = {
        success: 'bi-check-circle-fill',
        error: 'bi-exclamation-circle-fill',
        warning: 'bi-exclamation-triangle-fill',
        info: 'bi-info-circle-fill'
    };
    
    toast.innerHTML = `
        <i class="bi ${icons[type] || icons.info}"></i>
        <span>${message}</span>
    `;
    
    document.body.appendChild(toast);
    
    // Show toast
    setTimeout(() => {
        toast.classList.add('show');
    }, 100);
    
    // Hide and remove toast
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// Make functions globally accessible
window.editService = editService;
window.deleteService = deleteService;
window.toggleServiceStatus = toggleServiceStatus;