// Fingerprint Upload and Analysis
let selectedFiles = [];
const maxFiles = 10;
const maxFileSize = 5 * 1024 * 1024; // 5MB
const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png'];

const fingerOptions = [
    { code: 'thumb_left', name: 'Ngón cái trái', hand: 'left' },
    { code: 'index_left', name: 'Ngón trỏ trái', hand: 'left' },
    { code: 'middle_left', name: 'Ngón giữa trái', hand: 'left' },
    { code: 'ring_left', name: 'Ngón áp út trái', hand: 'left' },
    { code: 'pinky_left', name: 'Ngón út trái', hand: 'left' },
    { code: 'thumb_right', name: 'Ngón cái phải', hand: 'right' },
    { code: 'index_right', name: 'Ngón trỏ phải', hand: 'right' },
    { code: 'middle_right', name: 'Ngón giữa phải', hand: 'right' },
    { code: 'ring_right', name: 'Ngón áp út phải', hand: 'right' },
    { code: 'pinky_right', name: 'Ngón út phải', hand: 'right' }
];

// Initialize
document.addEventListener('DOMContentLoaded', function() {
    initScrollReveal();
    initializeUploadArea();
    loadHistory();
    
    // Show development modal on page load
    // showDevelopmentModal();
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
    const btnSelectFiles = document.querySelector('.btn-select-files');

    // Click on upload area (but not on button)
    uploadArea.addEventListener('click', (e) => {
        // Don't trigger if clicking on the button itself
        if (!e.target.closest('.btn-select-files')) {
            fileInput.click();
        }
    });

    // Button click - prevent event bubbling
    if (btnSelectFiles) {
        btnSelectFiles.addEventListener('click', (e) => {
            e.stopPropagation(); // Prevent uploadArea click event
            fileInput.click();
        });
    }

    // File input change
    fileInput.addEventListener('change', (e) => {
        handleFiles(e.target.files);
        // Reset input so same file can be selected again
        e.target.value = '';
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

        selectedFiles.push({
            file: file,
            fingerCode: null, // Will be selected by user
            fingerName: null
        });
    });

    updatePreview();
    updateUploadButton();
}

// Update preview grid
function updatePreview() {
    const previewGrid = document.getElementById('previewGrid');
    previewGrid.innerHTML = '';

    if (selectedFiles.length === 0) {
        return;
    }

    selectedFiles.forEach((item, index) => {
        const reader = new FileReader();
        reader.onload = (e) => {
            const previewItem = document.createElement('div');
            previewItem.className = 'preview-item';
            
            // Get available finger options (exclude already selected)
            const usedFingerCodes = selectedFiles
                .filter((f, i) => i !== index && f.fingerCode)
                .map(f => f.fingerCode);
            const availableOptions = fingerOptions.filter(opt => !usedFingerCodes.includes(opt.code));
            
            // Build select options
            let optionsHtml = '<option value="">-- Chọn ngón tay --</option>';
            
            // Group by hand
            optionsHtml += '<optgroup label="Tay trái">';
            availableOptions.filter(opt => opt.hand === 'left').forEach(opt => {
                const selected = item.fingerCode === opt.code ? 'selected' : '';
                optionsHtml += `<option value="${opt.code}" ${selected}>${opt.name}</option>`;
            });
            optionsHtml += '</optgroup>';
            
            optionsHtml += '<optgroup label="Tay phải">';
            availableOptions.filter(opt => opt.hand === 'right').forEach(opt => {
                const selected = item.fingerCode === opt.code ? 'selected' : '';
                optionsHtml += `<option value="${opt.code}" ${selected}>${opt.name}</option>`;
            });
            optionsHtml += '</optgroup>';
            
            previewItem.innerHTML = `
                <img src="${e.target.result}" alt="Fingerprint ${index + 1}">
                <button class="preview-remove" onclick="removeFile(${index})" type="button">×</button>
                <div class="preview-select">
                    <select class="finger-select" onchange="selectFinger(${index}, this.value)">
                        ${optionsHtml}
                    </select>
                </div>
            `;
            previewGrid.appendChild(previewItem);
        };
        reader.readAsDataURL(item.file);
    });
}

// Select finger for a file
function selectFinger(index, fingerCode) {
    if (!fingerCode) {
        selectedFiles[index].fingerCode = null;
        selectedFiles[index].fingerName = null;
    } else {
        const finger = fingerOptions.find(f => f.code === fingerCode);
        selectedFiles[index].fingerCode = fingerCode;
        selectedFiles[index].fingerName = finger ? finger.name : fingerCode;
    }
    
    // Refresh preview to update available options
    updatePreview();
    updateUploadButton();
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
    // We intentionally do not disable the button here
    // so the user can click it and see the validation toasts
    btnUpload.disabled = false;
}

// Upload fingerprints
async function uploadFingerprints() {
    // Check if the user selected any files
    if (selectedFiles.length === 0) {
        showToast('Vui lòng chọn ít nhất một ảnh vân tay', 'error');
        return;
    }

    // Check if all fingers are selected
    const unselected = selectedFiles.filter(f => !f.fingerCode);
    if (unselected.length > 0) {
        showToast('Vui lòng chọn ngón tay cho tất cả các ảnh', 'error');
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
        
        selectedFiles.forEach(item => {
            formData.append('files', item.file);
            formData.append('fingerCodes', item.fingerCode);
        });
        formData.append('submissionType', 'manual');

        console.log('Uploading files:', selectedFiles.length);

        const response = await fetch('/Fingerprint/UploadFingerprints', {
            method: 'POST',
            body: formData
        });

        console.log('Response status:', response.status);

        const data = await response.json();
        console.log('Response data:', data);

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
            // Handle validation errors
            if (data.errors && Array.isArray(data.errors)) {
                let errorMessage = data.message + ':\n\n';
                data.errors.forEach(err => {
                    errorMessage += '• ' + err + '\n';
                });
                showToast(errorMessage, 'error', 6000);
            } else {
                showToast(data.message || 'Có lỗi xảy ra khi upload', 'error');
            }
        }
    } catch (error) {
        console.error('Upload error:', error);
        showToast('Có lỗi xảy ra. Vui lòng thử lại. Chi tiết: ' + error.message, 'error');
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

// Get finger name from code
function getFingerName(fingerCode) {
    const finger = fingerOptions.find(f => f.code === fingerCode);
    return finger ? finger.name : fingerCode;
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
        data.images.forEach((img) => {
            const fingerName = getFingerName(img.fingerCode);
            const patternType = img.patternType || 'Chưa phân tích';
            const confidence = img.confidenceScore ? (img.confidenceScore * 100).toFixed(1) + '%' : 'N/A';
            const quality = img.qualityScore || 'N/A';

            imagesHtml += `
                <div class="result-image-item">
                    <img src="${img.imageUrl}" alt="${fingerName}">
                    <div class="result-image-info">
                        <p><strong>${fingerName}</strong></p>
                        <p>Loại vân: ${patternType}</p>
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
    console.log('🔗 Navigating to:', `/Fingerprint/Report?submissionId=${submissionId}`); // ← THÊM DÒNG NÀY
    window.location.href = `/Fingerprint/Report?submissionId=${submissionId}`;
}

// Toast notification
function showToast(message, type = 'info', duration = 3000) {
    // Check if toast container exists
    let toastContainer = document.querySelector('.toast-container');
    if (!toastContainer) {
        toastContainer = document.createElement('div');
        toastContainer.className = 'toast-container';
        document.body.appendChild(toastContainer);
    }

    const toast = document.createElement('div');
    toast.className = `toast toast-${type}`;
    
    // Handle multi-line messages
    if (message.includes('\n')) {
        toast.innerHTML = message.replace(/\n/g, '<br>');
    } else {
        toast.textContent = message;
    }

    toastContainer.appendChild(toast);

    setTimeout(() => {
        toast.classList.add('show');
    }, 10);

    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => {
            toast.remove();
        }, 300);
    }, duration);
}

// Close modal on outside click
window.onclick = function(event) {
    const resultModal = document.getElementById('resultModal');
    const developmentModal = document.getElementById('developmentModal');
    
    if (event.target === resultModal) {
        closeResultModal();
    }
    
    if (event.target === developmentModal) {
        closeDevelopmentModal();
    }
}

// Show development modal
function showDevelopmentModal() {
    const modal = document.getElementById('developmentModal');
    if (modal) {
        modal.style.display = 'flex';
        // Add animation
        setTimeout(() => {
            modal.querySelector('.modal-content').style.transform = 'scale(1)';
            modal.querySelector('.modal-content').style.opacity = '1';
        }, 10);
    }
}

// Close development modal
function closeDevelopmentModal() {
    const modal = document.getElementById('developmentModal');
    if (modal) {
        modal.querySelector('.modal-content').style.transform = 'scale(0.7)';
        modal.querySelector('.modal-content').style.opacity = '0';
        setTimeout(() => {
            modal.style.display = 'none';
        }, 300);
    }
}
