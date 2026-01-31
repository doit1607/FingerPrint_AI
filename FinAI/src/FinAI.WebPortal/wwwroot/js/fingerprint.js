// Fingerprint Upload and Analysis
let selectedFiles = [];
const maxFiles = 10;
const maxFileSize = 5 * 1024 * 1024; // 5MB
const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png'];

const fingerNames = [
    'Ngón cái trái', 'Ngón trỏ trái', 'Ngón giữa trái', 'Ngón áp út trái', 'Ngón út trái',
    'Ngón cái phải', 'Ngón trỏ phải', 'Ngón giữa phải', 'Ngón áp út phải', 'Ngón út phải'
];

// Initialize
document.addEventListener('DOMContentLoaded', function() {
    initializeUploadArea();
    loadHistory();
    initScrollReveal();
});

// Scroll Reveal Animation
function initScrollReveal() {
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const revealObserver = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('animate');
                revealObserver.unobserve(entry.target);
            }
        });
    }, observerOptions);

    document.querySelectorAll('.reveal').forEach(el => {
        revealObserver.observe(el);
    });
}

// Upload Area Initialization
function initializeUploadArea() {
    const uploadArea = document.getElementById('uploadArea');
    const fileInput = document.getElementById('fileInput');

    // Click to select files
    uploadArea.addEventListener('click', () => {
        fileInput.click();
    });

    // File input change
    fileInput.addEventListener('change', (e) => {
        handleFiles(e.target.files);
    });

    // Drag and drop
    uploadArea.addEventListener('dragover', (e) => {
        e.preventDefault();
        uploadArea.classList.add('drag-over');
    });

    uploadArea.addEventListener('dragleave', () => {
        uploadArea.classList.remove('drag-over');
    });

    uploadArea.addEventListener('drop', (e) => {
        e.preventDefault();
        uploadArea.classList.remove('drag-over');
        handleFiles(e.dataTransfer.files);
    });

    // Upload button
    document.getElementById('btnUpload').addEventListener('click', uploadFingerprints);
}

// Handle selected files
function handleFiles(files) {
    const fileArray = Array.from(files);

    // Validate number of files
    if (selectedFiles.length + fileArray.length > maxFiles) {
        showToast(`Chỉ được chọn tối đa ${maxFiles} ảnh`, 'error');
        return;
    }

    // Validate and add files
    fileArray.forEach(file => {
        if (!allowedTypes.includes(file.type)) {
            showToast(`File ${file.name} không đúng định dạng`, 'error');
            return;
        }

        if (file.size > maxFileSize) {
            showToast(`File ${file.name} vượt quá 5MB`, 'error');
            return;
        }

        selectedFiles.push(file);
    });

    updatePreview();
    updateUploadButton();
}

// Update preview grid
function updatePreview() {
    const previewGrid = document.getElementById('previewGrid');
    previewGrid.innerHTML = '';

    selectedFiles.forEach((file, index) => {
        const reader = new FileReader();
        reader.onload = (e) => {
            const previewItem = document.createElement('div');
            previewItem.className = 'preview-item';
            previewItem.innerHTML = `
                <img src="${e.target.result}" alt="Fingerprint ${index + 1}">
                <button class="preview-remove" onclick="removeFile(${index})">×</button>
                <div class="preview-label">${fingerNames[index] || `Ngón ${index + 1}`}</div>
            `;
            previewGrid.appendChild(previewItem);
        };
        reader.readAsDataURL(file);
    });
}

// Remove file from selection
function removeFile(index) {
    selectedFiles.splice(index, 1);
    updatePreview();
    updateUploadButton();
}

// Update upload button state
function updateUploadButton() {
    const btnUpload = document.getElementById('btnUpload');
    btnUpload.disabled = selectedFiles.length === 0;
}

// Upload fingerprints
async function uploadFingerprints() {
    if (selectedFiles.length === 0) {
        showToast('Vui lòng chọn ít nhất một ảnh vân tay', 'error');
        return;
    }

    const btnUpload = document.getElementById('btnUpload');
    const btnText = btnUpload.querySelector('.btn-text');
    const btnLoader = btnUpload.querySelector('.btn-loader');

    btnUpload.disabled = true;
    btnText.style.display = 'none';
    btnLoader.style.display = 'inline-block';

    try {
        const formData = new FormData();
        selectedFiles.forEach(file => {
            formData.append('files', file);
        });
        formData.append('submissionType', 'manual');

        const response = await fetch('/Fingerprint/UploadFingerprints', {
            method: 'POST',
            body: formData
        });

        const data = await response.json();

        if (response.ok) {
            showToast(data.message, 'success');
            selectedFiles = [];
            updatePreview();
            updateUploadButton();
            loadHistory();

            // Auto analyze after upload
            setTimeout(() => {
                analyzeSubmission(data.submissionId);
            }, 1000);
        } else {
            showToast(data.message || 'Có lỗi xảy ra khi upload', 'error');
        }
    } catch (error) {
        console.error('Upload error:', error);
        showToast('Có lỗi xảy ra. Vui lòng thử lại', 'error');
    } finally {
        btnUpload.disabled = false;
        btnText.style.display = 'inline';
        btnLoader.style.display = 'none';
    }
}

// Load history
async function loadHistory() {
    try {
        const response = await fetch('/Fingerprint/GetSubmissions');
        
        if (response.status === 401) {
            document.getElementById('historyGrid').innerHTML = `
                <div class="empty-state">
                    <span class="empty-icon">🔒</span>
                    <p>Vui lòng <a href="/Authentication/Login">đăng nhập</a> để xem lịch sử</p>
                </div>
            `;
            return;
        }

        const data = await response.json();

        if (response.ok && data.length > 0) {
            displayHistory(data);
        } else {
            document.getElementById('historyGrid').innerHTML = `
                <div class="empty-state">
                    <span class="empty-icon">📋</span>
                    <p>Chưa có lịch sử phân tích</p>
                </div>
            `;
        }
    } catch (error) {
        console.error('Load history error:', error);
    }
}

// Display history
function displayHistory(submissions) {
    const historyGrid = document.getElementById('historyGrid');
    historyGrid.innerHTML = '';

    submissions.forEach(submission => {
        const date = new Date(submission.createdAt).toLocaleString('vi-VN');
        const statusClass = `status-${submission.status}`;
        const statusText = getStatusText(submission.status);

        const historyItem = document.createElement('div');
        historyItem.className = 'history-item';
        historyItem.onclick = () => viewSubmissionDetail(submission.submissionId);
        historyItem.innerHTML = `
            <div class="history-info">
                <h3>Phân tích vân tay - ${date}</h3>
                <p>${submission.images.length} ảnh vân tay</p>
            </div>
            <div class="history-status ${statusClass}">${statusText}</div>
        `;
        historyGrid.appendChild(historyItem);
    });
}

// Get status text
function getStatusText(status) {
    const statusMap = {
        'processing': 'Đang xử lý',
        'completed': 'Hoàn thành',
        'failed': 'Thất bại'
    };
    return statusMap[status] || status;
}

// Analyze submission
async function analyzeSubmission(submissionId) {
    try {
        const response = await fetch(`/Fingerprint/AnalyzeFingerprints?submissionId=${submissionId}`, {
            method: 'POST'
        });

        const data = await response.json();

        if (response.ok) {
            showToast(data.message, 'success');
            loadHistory();
        }
    } catch (error) {
        console.error('Analysis error:', error);
    }
}

// View submission detail
async function viewSubmissionDetail(submissionId) {
    try {
        const response = await fetch(`/Fingerprint/GetSubmissionDetail?submissionId=${submissionId}`);
        const data = await response.json();

        if (response.ok) {
            showResultModal(data);
        } else {
            showToast(data.message || 'Không thể tải chi tiết', 'error');
        }
    } catch (error) {
        console.error('Load detail error:', error);
        showToast('Có lỗi xảy ra', 'error');
    }
}

// Show result modal
function showResultModal(data) {
    const modal = document.getElementById('resultModal');
    const modalBody = document.getElementById('resultModalBody');

    const statusText = getStatusText(data.status);
    const date = new Date(data.createdAt).toLocaleString('vi-VN');

    let imagesHtml = '';
    if (data.images && data.images.length > 0) {
        imagesHtml = '<div class="result-images">';
        data.images.forEach((img, index) => {
            const patternType = img.patternType || 'Chưa phân tích';
            const confidence = img.confidenceScore ? (img.confidenceScore * 100).toFixed(1) + '%' : 'N/A';
            const quality = img.qualityScore || 'N/A';

            imagesHtml += `
                <div class="result-image-item">
                    <img src="${img.imageUrl}" alt="${img.fingerCode}">
                    <div class="result-image-info">
                        <p><strong>${fingerNames[index] || img.fingerCode}</strong></p>
                        <p>Loại: ${patternType}</p>
                        <p>Độ tin cậy: ${confidence}</p>
                        <p>Chất lượng: ${quality}</p>
                    </div>
                </div>
            `;
        });
        imagesHtml += '</div>';
    }

    modalBody.innerHTML = `
        <div style="margin-bottom: 20px;">
            <p><strong>Trạng thái:</strong> <span class="history-status status-${data.status}">${statusText}</span></p>
            <p><strong>Ngày tạo:</strong> ${date}</p>
            <p><strong>Số lượng ảnh:</strong> ${data.images.length}</p>
        </div>
        ${imagesHtml}
        ${data.status === 'completed' ? `
            <div style="margin-top: 30px; text-align: center;">
                <button class="btn-upload" onclick="viewFullReport('${data.submissionId}')">
                    Xem Báo Cáo Chi Tiết
                </button>
            </div>
        ` : ''}
    `;

    modal.classList.add('show');
}

// Close result modal
function closeResultModal() {
    const modal = document.getElementById('resultModal');
    modal.classList.remove('show');
}

// View full report
function viewFullReport(submissionId) {
    // TODO: Navigate to full report page
    showToast('Tính năng đang phát triển', 'info');
}

// Toast notification
function showToast(message, type = 'info') {
    // Check if toast container exists
    let toastContainer = document.querySelector('.toast-container');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.className = 'toast-container';
        document.body.appendChild(toastContainer);
    }

    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;
    toast.textContent = message;

    toastContainer.appendChild(toast);

    setTimeout(() => {
        toast.classList.add('show');
    }, 10);

    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => {
            toast.remove();
        }, 300);
    }, 3000);
}

// Close modal on outside click
window.onclick = function(event) {
    const modal = document.getElementById('resultModal');
    if (event.target === modal) {
        closeResultModal();
    }
}
