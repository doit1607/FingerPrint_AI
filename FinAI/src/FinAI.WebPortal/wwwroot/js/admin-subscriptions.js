// Admin Subscriptions & Payments Management

let currentSubscriptionPage = 1;
let currentPaymentPage = 1;
const pageSize = 20;

// Initialize
document.addEventListener('DOMContentLoaded', function() {
    initializeTabs();
    loadStats();
    loadServices();
    loadSubscriptions();
    setupEventListeners();
});

// Tab Management
function initializeTabs() {
    const tabBtns = document.querySelectorAll('.tab-btn');
    const tabContents = document.querySelectorAll('.tab-content');

    tabBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            const tabName = btn.dataset.tab;

            // Remove active class from all
            tabBtns.forEach(b => b.classList.remove('active'));
            tabContents.forEach(c => c.classList.remove('active'));

            // Add active class to clicked
            btn.classList.add('active');
            document.getElementById(`${tabName}-tab`).classList.add('active');

            // Load data for active tab
            if (tabName === 'subscriptions') {
                loadSubscriptions();
            } else if (tabName === 'payments') {
                loadPayments();
            }
        });
    });
}

// Load Statistics
async function loadStats() {
    try {
        const response = await fetch('/Admin/GetSubscriptionStats');
        const result = await response.json();

        if (result.success) {
            const data = result.data;
            document.getElementById('totalSubscriptions').textContent = data.totalSubscriptions;
            document.getElementById('activeSubscriptions').textContent = data.activeSubscriptions;
            document.getElementById('totalRevenue').textContent = formatCurrency(data.totalRevenue);
            document.getElementById('monthlyRevenue').textContent = formatCurrency(data.monthlyRevenue);
        }
    } catch (error) {
        console.error('Error loading stats:', error);
    }
}

// Load Services for Filter
async function loadServices() {
    try {
        const response = await fetch('/Admin/GetServicesForFilter');
        
        if (!response.ok) {
            console.error('Failed to load services:', response.status, response.statusText);
            return;
        }
        
        const contentType = response.headers.get('content-type');
        if (!contentType || !contentType.includes('application/json')) {
            console.error('Response is not JSON:', contentType);
            return;
        }
        
        const result = await response.json();

        if (result.success) {
            const serviceFilter = document.getElementById('serviceFilter');
            result.data.forEach(service => {
                const option = document.createElement('option');
                option.value = service.serviceId;
                option.textContent = service.serviceName;
                serviceFilter.appendChild(option);
            });
        } else {
            console.error('Failed to load services:', result.message);
        }
    } catch (error) {
        console.error('Error loading services:', error);
        // Don't show error to user, just log it
    }
}

// Load Subscriptions
async function loadSubscriptions(page = 1) {
    const searchTerm = document.getElementById('subscriptionSearch').value;
    const statusFilter = document.getElementById('statusFilter').value;
    const serviceFilter = document.getElementById('serviceFilter').value;

    try {
        const response = await fetch(`/Admin/GetAllSubscriptions?page=${page}&pageSize=${pageSize}&searchTerm=${searchTerm}&statusFilter=${statusFilter}&serviceFilter=${serviceFilter}`);
        const result = await response.json();

        if (result.success) {
            displaySubscriptions(result.data);
            displayPagination('subscriptions', result.currentPage, result.totalPages);
            currentSubscriptionPage = result.currentPage;
        }
    } catch (error) {
        console.error('Error loading subscriptions:', error);
        showError('Failed to load subscriptions');
    }
}

// Display Subscriptions
function displaySubscriptions(subscriptions) {
    const tbody = document.getElementById('subscriptionsTableBody');

    if (subscriptions.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center">
                    <div class="empty-state">
                        <i class="bi bi-inbox"></i>
                        <p>No subscriptions found</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = subscriptions.map(sub => `
        <tr>
            <td>
                <div>
                    <strong>${sub.userName}</strong><br>
                    <small style="color: var(--text-secondary);">${sub.userEmail}</small>
                </div>
            </td>
            <td>${sub.serviceName}</td>
            <td><span class="status-badge status-${sub.status.toLowerCase()}">${sub.status}</span></td>
            <td>${formatDate(sub.subscribedAt)}</td>
            <td>${sub.expiresAt ? formatDate(sub.expiresAt) : 'N/A'}</td>
            <td><strong>${formatCurrency(sub.paidAmount)}</strong></td>
            <td>
                <span class="auto-renew-badge auto-renew-${sub.autoRenew ? 'yes' : 'no'}">
                    ${sub.autoRenew ? 'Yes' : 'No'}
                </span>
            </td>
            <td>
                <div class="action-btns">
                    <button class="btn-action btn-view" onclick="viewSubscriptionDetail('${sub.subscriptionId}')" title="View Details">
                        <i class="bi bi-eye"></i>
                    </button>
                    <button class="btn-action btn-edit" onclick="openUpdateStatusModal('${sub.subscriptionId}', '${sub.status}')" title="Update Status">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button class="btn-action btn-delete" onclick="deleteSubscription('${sub.subscriptionId}', '${sub.userName}')" title="Delete Permanently">
                        <i class="bi bi-trash"></i>
                    </button>
                </div>
            </td>
        </tr>
    `).join('');
}

// Load Payments
async function loadPayments(page = 1) {
    const searchTerm = document.getElementById('paymentSearch').value;
    const statusFilter = document.getElementById('paymentStatusFilter').value;
    const methodFilter = document.getElementById('paymentMethodFilter').value;

    try {
        const response = await fetch(`/Admin/GetAllPayments?page=${page}&pageSize=${pageSize}&searchTerm=${searchTerm}&statusFilter=${statusFilter}&methodFilter=${methodFilter}`);
        const result = await response.json();

        if (result.success) {
            displayPayments(result.data);
            displayPagination('payments', result.currentPage, result.totalPages);
            currentPaymentPage = result.currentPage;
        }
    } catch (error) {
        console.error('Error loading payments:', error);
        showError('Failed to load payments');
    }
}

// Display Payments
function displayPayments(payments) {
    const tbody = document.getElementById('paymentsTableBody');

    if (payments.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center">
                    <div class="empty-state">
                        <i class="bi bi-inbox"></i>
                        <p>No payments found</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = payments.map(payment => `
        <tr>
            <td><code>${payment.transactionId || 'N/A'}</code></td>
            <td>
                <div>
                    <strong>${payment.userName}</strong><br>
                    <small style="color: var(--text-secondary);">${payment.userEmail}</small>
                </div>
            </td>
            <td>${payment.serviceName}</td>
            <td><strong>${formatCurrency(payment.amount, payment.currency)}</strong></td>
            <td>${payment.paymentMethod}</td>
            <td><span class="status-badge status-${payment.status.toLowerCase()}">${payment.status}</span></td>
            <td>${formatDate(payment.createdAt)}</td>
            <td>
                <div class="action-btns">
                    <button class="btn-action btn-view" onclick="viewPaymentDetail('${payment.paymentId}')">
                        <i class="bi bi-eye"></i> View
                    </button>
                </div>
            </td>
        </tr>
    `).join('');
}

// Display Pagination
function displayPagination(type, currentPage, totalPages) {
    const paginationDiv = document.getElementById(`${type}Pagination`);

    if (totalPages <= 1) {
        paginationDiv.innerHTML = '';
        return;
    }

    let html = `
        <button class="pagination-btn" ${currentPage === 1 ? 'disabled' : ''} onclick="changePage('${type}', ${currentPage - 1})">
            <i class="bi bi-chevron-left"></i> Previous
        </button>
    `;

    // Show page numbers
    for (let i = 1; i <= totalPages; i++) {
        if (i === 1 || i === totalPages || (i >= currentPage - 2 && i <= currentPage + 2)) {
            html += `
                <button class="pagination-btn ${i === currentPage ? 'active' : ''}" onclick="changePage('${type}', ${i})">
                    ${i}
                </button>
            `;
        } else if (i === currentPage - 3 || i === currentPage + 3) {
            html += `<span class="pagination-info">...</span>`;
        }
    }

    html += `
        <button class="pagination-btn" ${currentPage === totalPages ? 'disabled' : ''} onclick="changePage('${type}', ${currentPage + 1})">
            Next <i class="bi bi-chevron-right"></i>
        </button>
    `;

    paginationDiv.innerHTML = html;
}

// Change Page
function changePage(type, page) {
    if (type === 'subscriptions') {
        loadSubscriptions(page);
    } else if (type === 'payments') {
        loadPayments(page);
    }
}

// View Subscription Detail
async function viewSubscriptionDetail(subscriptionId) {
    try {
        const response = await fetch(`/Admin/GetSubscriptionDetail/${subscriptionId}`);
        const result = await response.json();

        if (result.success) {
            displaySubscriptionDetail(result.data);
            document.getElementById('subscriptionDetailModal').classList.add('active');
        } else {
            showError(result.message);
        }
    } catch (error) {
        console.error('Error loading subscription detail:', error);
        showError('Failed to load subscription details');
    }
}

// Display Subscription Detail
function displaySubscriptionDetail(data) {
    const modalBody = document.getElementById('subscriptionDetailBody');

    modalBody.innerHTML = `
        <div class="detail-section">
            <h3>Subscription Information</h3>
            <div class="detail-grid">
                <div class="detail-item">
                    <div class="detail-label">User</div>
                    <div class="detail-value">${data.userName}</div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Email</div>
                    <div class="detail-value">${data.userEmail}</div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Service</div>
                    <div class="detail-value">${data.serviceName}</div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Status</div>
                    <div class="detail-value">
                        <span class="status-badge status-${data.status.toLowerCase()}">${data.status}</span>
                    </div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Subscribed At</div>
                    <div class="detail-value">${formatDateTime(data.subscribedAt)}</div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Expires At</div>
                    <div class="detail-value">${data.expiresAt ? formatDateTime(data.expiresAt) : 'N/A'}</div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Paid Amount</div>
                    <div class="detail-value"><strong>${formatCurrency(data.paidAmount)}</strong></div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Payment Method</div>
                    <div class="detail-value">${data.paymentMethod || 'N/A'}</div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Auto Renew</div>
                    <div class="detail-value">
                        <span class="auto-renew-badge auto-renew-${data.autoRenew ? 'yes' : 'no'}">
                            ${data.autoRenew ? 'Yes' : 'No'}
                        </span>
                    </div>
                </div>
                <div class="detail-item">
                    <div class="detail-label">Transaction ID</div>
                    <div class="detail-value"><code>${data.paymentTransactionId || 'N/A'}</code></div>
                </div>
            </div>
        </div>

        <div class="detail-section">
            <h3>Payment History</h3>
            ${data.payments.length > 0 ? `
                <table class="payment-history-table">
                    <thead>
                        <tr>
                            <th>Date</th>
                            <th>Amount</th>
                            <th>Method</th>
                            <th>Status</th>
                            <th>Transaction ID</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${data.payments.map(p => `
                            <tr>
                                <td>${formatDateTime(p.createdAt)}</td>
                                <td><strong>${formatCurrency(p.amount, p.currency)}</strong></td>
                                <td>${p.paymentMethod}</td>
                                <td><span class="status-badge status-${p.status.toLowerCase()}">${p.status}</span></td>
                                <td><code>${p.transactionId || 'N/A'}</code></td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
            ` : '<p class="empty-state">No payment history</p>'}
        </div>

        <div class="detail-section">
            <h3>Status History</h3>
            ${data.history.length > 0 ? `
                <div class="history-timeline">
                    ${data.history.map(h => `
                        <div class="timeline-item">
                            <div class="timeline-header">
                                <span class="timeline-action">${h.action}</span>
                                <span class="timeline-date">${formatDateTime(h.createdAt)}</span>
                            </div>
                            <div class="timeline-details">
                                ${h.oldStatus ? `Status changed from <strong>${h.oldStatus}</strong> to <strong>${h.newStatus}</strong>` : h.action}
                                ${h.reason ? `<br><em>Reason: ${h.reason}</em>` : ''}
                            </div>
                            <div class="timeline-performer">By: ${h.performedBy}</div>
                        </div>
                    `).join('')}
                </div>
            ` : '<p class="empty-state">No history available</p>'}
        </div>
    `;
}

// Close Subscription Detail Modal
function closeSubscriptionDetailModal() {
    document.getElementById('subscriptionDetailModal').classList.remove('active');
}

// Open Update Status Modal
function openUpdateStatusModal(subscriptionId, currentStatus) {
    document.getElementById('updateSubscriptionId').value = subscriptionId;
    document.getElementById('newStatus').value = currentStatus;
    document.getElementById('statusReason').value = '';
    document.getElementById('updateStatusModal').classList.add('active');
}

// Close Update Status Modal
function closeUpdateStatusModal() {
    document.getElementById('updateStatusModal').classList.remove('active');
}

// Delete Subscription Permanently
async function deleteSubscription(subscriptionId, userName) {
    // Confirm deletion
    const confirmDelete = confirm(
        `⚠️ XÓA VĨNH VIỄN SUBSCRIPTION\n\n` +
        `Bạn có chắc chắn muốn xóa subscription của "${userName}"?\n\n` +
        `⚠️ CẢNH BÁO:\n` +
        `• Subscription sẽ bị xóa vĩnh viễn khỏi database\n` +
        `• Không thể khôi phục sau khi xóa\n` +
        `• Lịch sử thanh toán liên quan có thể bị ảnh hưởng\n\n` +
        `Nhấn OK để xác nhận xóa vĩnh viễn.`
    );

    if (!confirmDelete) return;

    // Double confirm for safety
    const doubleConfirm = confirm(
        `🚨 XÁC NHẬN LẦN CUỐI\n\n` +
        `Bạn THỰC SỰ muốn xóa vĩnh viễn subscription này?\n\n` +
        `Hành động này KHÔNG THỂ HOÀN TÁC!`
    );

    if (!doubleConfirm) return;

    try {
        showLoadingOverlay('Đang xóa subscription...');

        const response = await fetch(`/Admin/DeleteSubscription/${subscriptionId}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const result = await response.json();

        if (result.success) {
            showSuccess(result.message || 'Subscription đã được xóa vĩnh viễn');
            loadSubscriptions(currentSubscriptionPage);
            loadStats();
        } else {
            showError(result.message || 'Không thể xóa subscription');
        }
    } catch (error) {
        console.error('Error deleting subscription:', error);
        showError('Lỗi khi xóa subscription: ' + error.message);
    } finally {
        hideLoadingOverlay();
    }
}

// Loading overlay helpers
function showLoadingOverlay(message = 'Đang xử lý...') {
    let overlay = document.getElementById('loadingOverlay');
    if (!overlay) {
        overlay = document.createElement('div');
        overlay.id = 'loadingOverlay';
        overlay.style.cssText = `
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.7);
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 9999;
            backdrop-filter: blur(5px);
        `;
        overlay.innerHTML = `
            <div style="background: white; padding: 2rem 3rem; border-radius: 15px; text-align: center;">
                <div class="spinner-border text-primary" role="status" style="width: 3rem; height: 3rem; margin-bottom: 1rem;">
                    <span class="visually-hidden">Loading...</span>
                </div>
                <p style="margin: 0; font-size: 1.1rem; color: #333;">${message}</p>
            </div>
        `;
        document.body.appendChild(overlay);
    }
    overlay.style.display = 'flex';
}

function hideLoadingOverlay() {
    const overlay = document.getElementById('loadingOverlay');
    if (overlay) {
        overlay.style.display = 'none';
    }
}

// Setup Event Listeners
function setupEventListeners() {
    // Search
    document.getElementById('subscriptionSearch').addEventListener('input', debounce(() => {
        loadSubscriptions(1);
    }, 500));

    document.getElementById('paymentSearch').addEventListener('input', debounce(() => {
        loadPayments(1);
    }, 500));

    // Filters
    document.getElementById('statusFilter').addEventListener('change', () => loadSubscriptions(1));
    document.getElementById('serviceFilter').addEventListener('change', () => loadSubscriptions(1));
    document.getElementById('paymentStatusFilter').addEventListener('change', () => loadPayments(1));
    document.getElementById('paymentMethodFilter').addEventListener('change', () => loadPayments(1));

    // Update Status Form
    document.getElementById('updateStatusForm').addEventListener('submit', async (e) => {
        e.preventDefault();

        const subscriptionId = document.getElementById('updateSubscriptionId').value;
        const newStatus = document.getElementById('newStatus').value;
        const reason = document.getElementById('statusReason').value;

        // Validate
        if (!subscriptionId || !newStatus) {
            showError('Please fill in all required fields');
            return;
        }

        // Disable submit button
        const submitBtn = e.target.querySelector('button[type="submit"]');
        const originalText = submitBtn.innerHTML;
        submitBtn.disabled = true;
        submitBtn.innerHTML = '<i class="bi bi-hourglass-split"></i> Updating...';

        try {
            const response = await fetch('/Admin/UpdateSubscriptionStatus', {
                method: 'POST',
                headers: { 
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                body: JSON.stringify({
                    subscriptionId: subscriptionId,
                    newStatus: newStatus,
                    reason: reason || null
                })
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const result = await response.json();

            if (result.success) {
                showSuccess(result.message || 'Status updated successfully');
                closeUpdateStatusModal();
                loadSubscriptions(currentSubscriptionPage);
                loadStats();
            } else {
                showError(result.message || 'Failed to update status');
            }
        } catch (error) {
            console.error('Error updating status:', error);
            showError('Failed to update status: ' + error.message);
        } finally {
            // Re-enable submit button
            submitBtn.disabled = false;
            submitBtn.innerHTML = originalText;
        }
    });
}

// Utility Functions
function formatCurrency(amount, currency = 'VND') {
    if (currency === 'VND') {
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(amount);
    }
    return `$${amount.toFixed(2)}`;
}

function formatDate(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    return date.toLocaleDateString('vi-VN');
}

function formatDateTime(dateString) {
    if (!dateString) return 'N/A';
    const date = new Date(dateString);
    return date.toLocaleString('vi-VN');
}

function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

function showSuccess(message) {
    // Create toast notification
    const toast = document.createElement('div');
    toast.className = 'toast toast-success';
    toast.innerHTML = `
        <i class="bi bi-check-circle-fill"></i>
        <span>${message}</span>
    `;
    document.body.appendChild(toast);
    
    setTimeout(() => {
        toast.classList.add('show');
    }, 100);
    
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

function showError(message) {
    // Create toast notification
    const toast = document.createElement('div');
    toast.className = 'toast toast-error';
    toast.innerHTML = `
        <i class="bi bi-exclamation-circle-fill"></i>
        <span>${message}</span>
    `;
    document.body.appendChild(toast);
    
    setTimeout(() => {
        toast.classList.add('show');
    }, 100);
    
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

async function viewPaymentDetail(paymentId) {
    try {
        const response = await fetch(`/Admin/GetPaymentDetail/${paymentId}`);
        const result = await response.json();

        if (result.success) {
            const payment = result.data;

            // Populate modal
            document.getElementById('paymentDetailId').textContent = payment.paymentId;
            document.getElementById('paymentDetailUser').textContent = `${payment.userName} (${payment.userEmail})`;
            document.getElementById('paymentDetailService').textContent = payment.serviceName || 'N/A';
            document.getElementById('paymentDetailAmount').textContent = formatCurrency(payment.amount, payment.currency);
            document.getElementById('paymentDetailMethod').textContent = payment.paymentMethod;
            document.getElementById('paymentDetailStatus').innerHTML = `<span class="status-badge status-${payment.status.toLowerCase()}">${payment.status}</span>`;
            document.getElementById('paymentDetailTransactionId').textContent = payment.transactionId || 'N/A';
            document.getElementById('paymentDetailGateway').textContent = payment.paymentGateway || 'N/A';
            document.getElementById('paymentDetailCreatedAt').textContent = formatDateTime(payment.createdAt);
            document.getElementById('paymentDetailCompletedAt').textContent = formatDateTime(payment.completedAt);
            document.getElementById('paymentDetailFailureReason').textContent = payment.failureReason || 'N/A';
            document.getElementById('paymentDetailNotes').textContent = payment.notes || 'N/A';

            // Show/hide failure reason section
            const failureSection = document.getElementById('paymentFailureSection');
            if (payment.failureReason) {
                failureSection.style.display = 'block';
            } else {
                failureSection.style.display = 'none';
            }

            // Open modal
            document.getElementById('paymentDetailModal').classList.add('active');
        } else {
            showError(result.message);
        }
    } catch (error) {
        console.error('Error loading payment detail:', error);
        showError('Failed to load payment detail');
    }
}

function closePaymentDetailModal() {
    document.getElementById('paymentDetailModal').classList.remove('active');
}

// Close modals on outside click
window.onclick = function(event) {
    const subscriptionModal = document.getElementById('subscriptionDetailModal');
    const statusModal = document.getElementById('updateStatusModal');
    const paymentModal = document.getElementById('paymentDetailModal');

    if (event.target === subscriptionModal) {
        closeSubscriptionDetailModal();
    }
    if (event.target === statusModal) {
        closeUpdateStatusModal();
    }
    if (event.target === paymentModal) {
        closePaymentDetailModal();
    }
}
