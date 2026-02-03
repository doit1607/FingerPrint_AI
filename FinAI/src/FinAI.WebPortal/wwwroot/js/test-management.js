// Test Management JavaScript

// DOM Elements
const addTestBtn = document.getElementById('addTestBtn');
const testModal = document.getElementById('testModal');
const testForm = document.getElementById('testForm');
const searchInput = document.getElementById('searchInput');
const categoryFilter = document.getElementById('categoryFilter');
const statusFilter = document.getElementById('statusFilter');
const difficultyFilter = document.getElementById('difficultyFilter');

// Categories cache
let categoriesLoaded = false;

// Questions storage (for new tests)
let tempQuestions = [];
let editingQuestionIndex = -1;
    
// Event Listeners
document.addEventListener('DOMContentLoaded', function () {
    initializeEventListeners();
    initializeTabs();
    loadTestCategories();
});

function initializeEventListeners() {
    if (addTestBtn) {
        addTestBtn.addEventListener('click', openAddTestModal);
    }

    if (testForm) {
        testForm.addEventListener('submit', handleFormSubmit);
    }

    if (searchInput) {
        searchInput.addEventListener('input', debounce(handleSearch, 500));
    }

    if (categoryFilter) {
        categoryFilter.addEventListener('change', handleFilterChange);
    }

    if (statusFilter) {
        statusFilter.addEventListener('change', handleFilterChange);
    }

    if (difficultyFilter) {
        difficultyFilter.addEventListener('change', handleFilterChange);
    }

    document.querySelectorAll('.btn-view').forEach(btn => {
        btn.addEventListener('click', handleViewTest);
    });

    document.querySelectorAll('.btn-edit').forEach(btn => {
        btn.addEventListener('click', handleEditTest);
    });

    document.querySelectorAll('.btn-toggle').forEach(btn => {
        btn.addEventListener('click', handleToggleStatus);
    });

    document.querySelectorAll('.btn-delete').forEach(btn => {
        btn.addEventListener('click', handleDeleteTest);
    });
}

// Tab functionality
function initializeTabs() {
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', function() {
            const tabId = this.dataset.tab;
            
            // Update tab buttons
            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            
            // Update tab content
            document.querySelectorAll('.tab-content').forEach(c => c.classList.remove('active'));
            document.getElementById(tabId + 'Content').classList.add('active');
        });
    });
}

async function loadTestCategories() {
    try {
        const response = await fetch('/Admin/Tests/GetTestCategories');
        const result = await response.json();

        if (result.success && result.data) {
            const categorySelect = document.getElementById('testCategory');
            if (categorySelect) {
                // Lưu lại giá trị cũ nếu đang có (phòng trường hợp render lại làm mất selection)
                const currentValue = categorySelect.value;

                categorySelect.innerHTML = '<option value="">Chọn danh mục</option>';

                result.data.forEach(category => {
                    const option = document.createElement('option');
                    // SỬA Ở ĐÂY: Kiểm tra cả 2 kiểu viết hoa/thường
                    const id = category.categoryId || category.CategoryId;
                    const name = category.categoryName || category.CategoryName;

                    option.value = String(id);
                    option.textContent = name;
                    categorySelect.appendChild(option);
                });

                // Khôi phục giá trị cũ nếu khớp
                if (currentValue) categorySelect.value = currentValue;

                categoriesLoaded = true;
            }
        }
    } catch (error) {
        console.error('Error loading categories:', error);
    }
}

// Modal Functions
function openAddTestModal() {
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');
    const testId = document.getElementById('testId');
    
    if (!modalTitle || !submitBtnText || !testId) {
        console.error('Required modal elements not found');
        return;
    }
    
    modalTitle.textContent = 'Thêm Bài Test Mới';
    submitBtnText.textContent = 'Lưu Bài Test';
    testForm.reset();
    testId.value = '';
    tempQuestions = [];
    const addQuestionBtn = document.querySelector('button[onclick="addNewQuestion()"]');
    if (addQuestionBtn) addQuestionBtn.style.display = 'none';
    
    openTestModal();
    
    // Then initialize content after modal is visible
    setTimeout(() => {
        renderQuestions();
        
        // Reset to first tab - check if element exists
        const firstTabBtn = document.querySelector('.tab-btn[data-tab="basicInfo"]');
        if (firstTabBtn) {
            firstTabBtn.click();
        }
        
        if (!categoriesLoaded) {
            loadTestCategories();
        }
    }, 0);
}

function openEditTestModal(testId) {
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');

    if (!modalTitle || !submitBtnText) {
        console.error('Required modal elements not found');
        return;
    }

    modalTitle.textContent = 'Chỉnh Sửa Bài Test';
    submitBtnText.textContent = 'Cập Nhật';

    fetchTestData(testId).then(async data => {
        if (data) {
            // Luôn load lại danh mục, rồi mới populate form
            await loadTestCategories();
            populateForm(data);
            // Load questions for this test
            loadTestQuestions(testId);
            const addQuestionBtn = document.querySelector('button[onclick="addNewQuestion()"]');
            if (addQuestionBtn) addQuestionBtn.style.display = 'inline-block';
            openTestModal();
        }
    });
}

async function loadTestQuestions(testId) {
    try {
        const response = await fetch(`/Admin/Tests/Details/${testId}?page=1&pageSize=100`);
        tempQuestions = [];
        renderQuestions();
    } catch (error) {
        console.error('Error loading questions:', error);
    }
}

function openTestModal() {
    testModal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

function closeTestModal() {
    testModal.classList.remove('active');
    document.body.style.overflow = '';
    testForm.reset();
    tempQuestions = [];
}

// Question Management Functions
function addNewQuestion() {
    editingQuestionIndex = -1;
    document.getElementById('questionModalTitle').textContent = 'Thêm Câu Hỏi';
    document.getElementById('questionSubmitBtnText').textContent = 'Thêm Câu Hỏi';

    // --- SỬA ĐOẠN TÍNH TOÁN NÀY ---
    let nextOrder = 1;
    if (tempQuestions && tempQuestions.length > 0) {
        // Lấy danh sách các số Order hiện có
        const orders = tempQuestions.map(q => {
            // Kiểm tra cả 2 trường hợp: displayOrder (JS tạo) hoặc DisplayOrder (API trả về)
            // Ép kiểu về số nguyên để tránh lỗi cộng chuỗi
            return parseInt(q.displayOrder || q.DisplayOrder || 0);
        });

        // Tìm số lớn nhất và cộng 1
        // Dùng Math.max với spread operator
        const maxOrder = Math.max(...orders);

        // Đảm bảo không bị lỗi nếu maxOrder ra -Infinity hoặc NaN
        nextOrder = (maxOrder > 0 ? maxOrder : 0) + 1;
    }
    // -------------------------------

    // Reset form
    document.getElementById('questionId').value = '';
    document.getElementById('editQuestionIndex').value = '';
    document.getElementById('questionText').value = '';
    document.getElementById('questionType').value = 'SingleChoice';
    document.getElementById('questionCategory').value = '';

    // Gán giá trị đã tính toán vào ô input
    document.getElementById('questionOrder').value = nextOrder;

    document.getElementById('questionRequired').checked = true;
    document.getElementById('questionActive').checked = true;

    // Reset answer options
    renderAnswerOptions([
        { optionText: '', optionValue: '', pointValue: 0, scoreDimension: '', displayOrder: 1 },
        { optionText: '', optionValue: '', pointValue: 0, scoreDimension: '', displayOrder: 2 }
    ]);

    openQuestionModal();
}

function editQuestion(index) {
    editingQuestionIndex = index;
    const question = tempQuestions[index];
    
    document.getElementById('questionModalTitle').textContent = 'Chỉnh Sửa Câu Hỏi';
    document.getElementById('questionSubmitBtnText').textContent = 'Cập Nhật';
    
    document.getElementById('questionId').value = question.questionId || '';
    document.getElementById('editQuestionIndex').value = index;
    document.getElementById('questionText').value = question.questionText;
    document.getElementById('questionType').value = question.questionType;
    document.getElementById('questionCategory').value = question.questionCategory || '';
    document.getElementById('questionOrder').value = question.displayOrder;
    document.getElementById('questionRequired').checked = question.isRequired;
    document.getElementById('questionActive').checked = question.isActive;
    
    renderAnswerOptions(question.answerOptions || []);
    
    openQuestionModal();
}

function deleteQuestion(index) {
    if (confirm('Bạn có chắc muốn xóa câu hỏi này?')) {
        tempQuestions.splice(index, 1);
        // Update display orders
        tempQuestions.forEach((q, i) => q.displayOrder = i + 1);
        renderQuestions();
        showNotification('success', 'Đã xóa câu hỏi!');
    }
}

async function saveQuestion() {
    const questionText = document.getElementById('questionText').value.trim();
    const parentTestId = document.getElementById('testId').value

    console.log("Check ID:", parentTestId);

    if (!questionText) {
        showNotification('error', 'Vui lòng nhập nội dung câu hỏi!');
        return;
    }

    if (!parentTestId || parentTestId.trim() === "") {
        alert("⚠️ Lỗi: Bạn chưa lưu Bài Test!\n\nVui lòng bấm nút 'Lưu Bài Test' (hoặc Cập Nhật) để tạo bài test trước, sau đó mới được thêm câu hỏi.");
        return; // Dừng hàm ngay lập tức, không cho chạy xuống fetch
    }

    // 3. Chuẩn bị dữ liệu (như cũ)
    const answerOptions = getAnswerOptionsFromForm();
    // ... (Giữ nguyên logic lấy orderInput của bạn) ...
    let finalOrder = 1;
    let orderInput = document.getElementById('questionOrder').value;
    if (orderInput) finalOrder = parseInt(orderInput);

    const questionData = {
        testId: parentTestId,
        questionText: questionText,
        questionType: document.getElementById('questionType').value,
        questionCategory: document.getElementById('questionCategory').value || null,
        displayOrder: finalOrder,
        isRequired: document.getElementById('questionRequired').checked,
        isActive: document.getElementById('questionActive').checked,
        answerOptions: answerOptions
    };

    try {
        const questionId = document.getElementById('questionId').value;
        const isEdit = questionId && questionId !== "";
        const url = isEdit ? `/Admin/Questions/Update/${questionId}` : '/Admin/Questions/Create';
        const method = isEdit ? 'PUT' : 'POST';

        if (isEdit) questionData.questionId = questionId;

        console.log("Dữ liệu gửi đi:", JSON.stringify(questionData));

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(questionData)
        });

        const result = await response.json();
        if (result.success) {
            showNotification('success', result.message);
            closeQuestionModal();
            // Load lại danh sách câu hỏi
            loadTestQuestions(parentTestId);
        } else {
            showNotification('error', result.message);
        }
    } catch (error) {
        console.error(error);
        showNotification('error', 'Lỗi kết nối server');
    }
}

function renderQuestions() {
    const container = document.getElementById('questionsContainer');
    const emptyMessage = document.getElementById('emptyQuestionsMessage');
    const badge = document.getElementById('questionCountBadge');
    
    // Check if required elements exist
    if (!container) {
        console.warn('questionsContainer element not found');
        return;
    }
    
    if (badge) {
        badge.textContent = tempQuestions.length;
    }
    
    if (tempQuestions.length === 0) {
        container.innerHTML = '';
        if (emptyMessage) {
            container.appendChild(emptyMessage);
            emptyMessage.style.display = 'block';
        }
        return;
    }
    
    if (emptyMessage) {
        emptyMessage.style.display = 'none';
    }
    
    container.innerHTML = tempQuestions.map((q, index) => `
        <div class="question-item-card">
            <div class="question-item-header">
                <span class="question-item-number">Câu ${index + 1}</span>
                <div class="question-item-actions">
                    <button type="button" onclick="editQuestion(${index})" title="Sửa">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button type="button" class="btn-delete" onclick="deleteQuestion(${index})" title="Xóa">
                        <i class="bi bi-trash"></i>
                    </button>
                </div>
            </div>
            <div class="question-item-text">${escapeHtml(q.questionText)}</div>
            <div class="question-item-meta">
                <span class="type-badge">${getQuestionTypeLabel(q.questionType)}</span>
                <span class="options-count">${q.answerOptions?.length || 0} đáp án</span>
                ${q.questionCategory ? `<span>${q.questionCategory}</span>` : ''}
                ${!q.isActive ? '<span style="background:#fee2e2;color:#dc2626;">Ẩn</span>' : ''}
            </div>
        </div>
    `).join('');
}

function getQuestionTypeLabel(type) {
    const labels = {
        'SingleChoice': 'Chọn một',
        'MultipleChoice': 'Chọn nhiều',
        'Scale': 'Thang điểm',
        'Text': 'Tự luận'
    };
    return labels[type] || type;
}

// Answer Options Functions
function renderAnswerOptions(options) {
    const container = document.getElementById('answerOptionsContainer');
    
    if (!options || options.length === 0) {
        options = [
            { optionText: '', optionValue: '', pointValue: 0, scoreDimension: '', displayOrder: 1 },
            { optionText: '', optionValue: '', pointValue: 0, scoreDimension: '', displayOrder: 2 }
        ];
    }
    
    container.innerHTML = options.map((opt, index) => `
        <div class="answer-option-item" data-index="${index}">
            <span class="option-label">${String.fromCharCode(65 + index)}</span>
            <div class="option-content">
                <input type="text" class="option-text" placeholder="Nội dung đáp án *" 
                    value="${escapeHtml(opt.optionText || '')}" required>
                <div class="option-row">
                    <input type="text" class="option-value" placeholder="Giá trị (VD: A, B, E, I...)" 
                        value="${escapeHtml(opt.optionValue || '')}">
                    <input type="number" class="option-point" placeholder="Điểm" 
                        value="${opt.pointValue || 0}">
                </div>
                <input type="text" class="option-dimension" placeholder="Chiều điểm (VD: E-I, T-F...)" 
                    value="${escapeHtml(opt.scoreDimension || '')}">
                <input type="hidden" class="option-id" value="${opt.optionId || ''}">
            </div>
            <div class="option-actions">
                <button type="button" class="btn-remove-option" onclick="removeAnswerOption(${index})" 
                    ${options.length <= 2 ? 'disabled style="opacity:0.5"' : ''}>
                    <i class="bi bi-x-lg"></i>
                </button>
            </div>
        </div>
    `).join('');
}

function addAnswerOption() {
    const container = document.getElementById('answerOptionsContainer');
    const currentCount = container.querySelectorAll('.answer-option-item').length;
    
    if (currentCount >= 10) {
        showNotification('error', 'Tối đa 10 đáp án!');
        return;
    }
    
    const newIndex = currentCount;
    const newOption = document.createElement('div');
    newOption.className = 'answer-option-item';
    newOption.dataset.index = newIndex;
    newOption.innerHTML = `
        <span class="option-label">${String.fromCharCode(65 + newIndex)}</span>
        <div class="option-content">
            <input type="text" class="option-text" placeholder="Nội dung đáp án *" required>
            <div class="option-row">
                <input type="text" class="option-value" placeholder="Giá trị (VD: A, B, E, I...)">
                <input type="number" class="option-point" placeholder="Điểm" value="0">
            </div>
            <input type="text" class="option-dimension" placeholder="Chiều điểm (VD: E-I, T-F...)">
            <input type="hidden" class="option-id" value="">
        </div>
        <div class="option-actions">
            <button type="button" class="btn-remove-option" onclick="removeAnswerOption(${newIndex})">
                <i class="bi bi-x-lg"></i>
            </button>
        </div>
    `;
    
    container.appendChild(newOption);
    updateRemoveButtons();
}

function removeAnswerOption(index) {
    const container = document.getElementById('answerOptionsContainer');
    const items = container.querySelectorAll('.answer-option-item');
    
    if (items.length <= 2) {
        showNotification('error', 'Cần có ít nhất 2 đáp án!');
        return;
    }
    
    items[index].remove();
    
    // Re-index remaining options
    container.querySelectorAll('.answer-option-item').forEach((item, i) => {
        item.dataset.index = i;
        item.querySelector('.option-label').textContent = String.fromCharCode(65 + i);
        item.querySelector('.btn-remove-option').setAttribute('onclick', `removeAnswerOption(${i})`);
    });
    
    updateRemoveButtons();
}

function updateRemoveButtons() {
    const container = document.getElementById('answerOptionsContainer');
    const items = container.querySelectorAll('.answer-option-item');
    const canRemove = items.length > 2;
    
    items.forEach(item => {
        const btn = item.querySelector('.btn-remove-option');
        btn.disabled = !canRemove;
        btn.style.opacity = canRemove ? '1' : '0.5';
    });
}

function getAnswerOptionsFromForm() {
    const container = document.getElementById('answerOptionsContainer');
    const items = container.querySelectorAll('.answer-option-item');
    const options = [];
    
    items.forEach((item, index) => {
        const optionText = item.querySelector('.option-text').value.trim();
        if (optionText) {
            options.push({
                optionId: item.querySelector('.option-id').value || null,
                optionText: optionText,
                optionValue: item.querySelector('.option-value').value.trim() || null,
                pointValue: parseInt(item.querySelector('.option-point').value) || 0,
                scoreDimension: item.querySelector('.option-dimension').value.trim() || null,
                displayOrder: index + 1
            });
        }
    });
    
    return options;
}

// Question Modal Functions
function openQuestionModal() {
    document.getElementById('questionModal').classList.add('active');
}

function closeQuestionModal() {
    document.getElementById('questionModal').classList.remove('active');
    editingQuestionIndex = -1;
}

// Form Handling
async function handleFormSubmit(e) {
    e.preventDefault();

    const formData = new FormData(testForm);
    
    const testData = {
        testName: formData.get('title'),
        description: formData.get('description'),
        categoryId: formData.get('categoryId'),
        durationMinutes: parseInt(formData.get('duration')) || 0,
        isActive: formData.get('status') === 'true',
        instructions: formData.get('instructions') || ''
    };

    if (!testData.testName || !testData.description || !testData.categoryId) {
        showNotification('error', 'Vui lòng điền đầy đủ thông tin bắt buộc!');
        return;
    }

    if (testData.durationMinutes <= 0) {
        showNotification('error', 'Thời gian làm bài phải lớn hơn 0!');
        return;
    }

    try {
        const testId = document.getElementById('testId').value;
        const url = testId ? `/Admin/Tests/Update/${testId}` : '/Admin/CreateTest';
        const method = testId ? 'PUT' : 'POST';

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(testData)
        });

        const result = await response.json();

        if (response.ok && result.success) {
            showNotification('success', result.message || 'Thành công!');
            closeTestModal();
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showNotification('error', result.message || 'Có lỗi xảy ra!');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('error', 'Không thể kết nối đến server!');
    }
}

function populateForm(data) {
    document.getElementById('testId').value = data.id || data.Id || data.testId || data.TestId; // Check kỹ ID
    document.getElementById('testTitle').value = data.testName || data.TestName;
    document.getElementById('testDescription').value = data.description || data.Description;

    const categorySelect = document.getElementById('testCategory');

    // SỬA Ở ĐÂY: Lấy ID từ data API, check cả hoa/thường
    // Lưu ý: data này đến từ API GetTest/{id}, cần kiểm tra xem API đó trả về property tên gì
    const dataCategoryId = data.categoryId || data.CategoryId;
    const categoryIdStr = String(dataCategoryId);

    // Debug để xem giá trị thực tế là gì
    console.log("Category Options:", [...categorySelect.options].map(o => o.value));
    console.log("Test Category ID:", categoryIdStr);

    if ([...categorySelect.options].some(opt => opt.value === categoryIdStr)) {
        categorySelect.value = categoryIdStr;
    } else {
        // Nếu không tìm thấy, có thể do danh mục này đã bị ẩn (IsActive = false) 
        // nhưng bài test cũ vẫn đang dùng nó.
        console.warn(`Category ID ${categoryIdStr} not found in options`);

        // Option: Thêm tạm option này vào để hiển thị được (nếu muốn)
        // const option = document.createElement('option');
        // option.value = categoryIdStr;
        // option.textContent = "Danh mục cũ (đã ẩn)";
        // categorySelect.appendChild(option);
        // categorySelect.value = categoryIdStr;

        categorySelect.value = '';
    }

    document.getElementById('testDuration').value = data.durationMinutes || data.DurationMinutes;
    // Cẩn thận với boolean, nếu là false thì data.isActive || ... sẽ sai nếu không check kỹ
    const isActive = data.isActive !== undefined ? data.isActive : data.IsActive;
    document.getElementById('testStatus').value = isActive ? 'true' : 'false';

    document.getElementById('testInstructions').value = data.instructions || data.Instructions || '';
}

// Action Handlers
async function handleViewTest(e) {
    const testId = e.currentTarget.dataset.id;
    window.location.href = `/Admin/Tests/Details/${testId}`;
}

async function handleEditTest(e) {
    const testId = e.currentTarget.dataset.id;
    openEditTestModal(testId);
}

async function handleToggleStatus(e) {
    const testId = e.currentTarget.dataset.id;

    if (confirm('Bạn có chắc muốn thay đổi trạng thái bài test này?')) {
        try {
            const response = await fetch(`/Admin/Tests/ToggleStatus/${testId}`, { method: 'POST' });
            const result = await response.json();

            if (response.ok && result.success) {
                showNotification('success', 'Đã thay đổi trạng thái!');
                setTimeout(() => window.location.reload(), 1000);
            } else {
                showNotification('error', result.message || 'Không thể thay đổi trạng thái!');
            }
        } catch (error) {
            showNotification('error', 'Có lỗi xảy ra!');
        }
    }
}

async function handleDeleteTest(e) {
    const testId = e.currentTarget.dataset.id;

    if (confirm('Bạn có chắc muốn xóa bài test này?')) {
        try {
            const response = await fetch(`/Admin/Tests/Delete/${testId}`, { method: 'DELETE' });
            const result = await response.json();           

            if (response.ok && result.success) {
                showNotification('success', 'Đã xóa bài test!');
                const testCard = document.querySelector(`[data-test-id="${testId}"]`);
                if (testCard) {
                    testCard.style.animation = 'fadeOut 0.3s ease';
                    setTimeout(() => testCard.remove(), 300);
                }
            } else {
                showNotification('error', result.message || 'Không thể xóa bài test!');
            }
        } catch (error) {
            showNotification('error', 'Có lỗi xảy ra!');
        }
    }
}

// Filter and Search
function handleSearch(e) {
    applyFilters({ searchTerm: e.target.value });
}

function handleFilterChange() {
    applyFilters({
        searchTerm: searchInput ? searchInput.value : '',
        categoryFilter: categoryFilter ? categoryFilter.value : 'All',
        statusFilter: statusFilter ? statusFilter.value : 'All',
        difficultyFilter: difficultyFilter ? difficultyFilter.value : 'All'
    });
}

function applyFilters(filters) {
    const params = new URLSearchParams();
    if (filters.searchTerm) params.append('searchTerm', filters.searchTerm);
    if (filters.categoryFilter && filters.categoryFilter !== 'All') params.append('categoryFilter', filters.categoryFilter);
    if (filters.statusFilter && filters.statusFilter !== 'All') params.append('statusFilter', filters.statusFilter);
    if (filters.difficultyFilter && filters.difficultyFilter !== 'All') params.append('difficultyFilter', filters.difficultyFilter);
    window.location.href = `?${params.toString()}`;
}

// Utility Functions
async function fetchTestData(testId) {
    try {
        const response = await fetch(`/Admin/Tests/GetTest/${testId}`);
        const result = await response.json();
        return result.success ? result.data : null;
    } catch (error) {
        console.error('Error:', error);
        return null;
    }
}

function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        clearTimeout(timeout);
        timeout = setTimeout(() => func(...args), wait);
    };
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function showNotification(type, message) {
    const notification = document.createElement('div');
    notification.className = `notification notification-${type}`;
    notification.innerHTML = `
        <div class="notification-content">
            <i class="bi bi-${type === 'success' ? 'check-circle' : 'exclamation-circle'}"></i>
            <span>${message}</span>
        </div>
    `;
    document.body.appendChild(notification);
    setTimeout(() => notification.classList.add('show'), 100);
    setTimeout(() => {
        notification.classList.remove('show');
        setTimeout(() => notification.remove(), 300);
    }, 3000);
}

// Notification Styles
const notificationStyles = document.createElement('style');
notificationStyles.textContent = `
    .notification {
        position: fixed; top: 20px; right: 20px; padding: 1rem 1.5rem;
        border-radius: 10px; background: white; box-shadow: 0 5px 20px rgba(0,0,0,0.15);
        z-index: 99999; opacity: 0; transform: translateX(400px); transition: all 0.3s ease;
    }
    .notification.show { opacity: 1; transform: translateX(0); }
    .notification-success { border-left: 4px solid #06d6a0; }
    .notification-error { border-left: 4px solid #ff7675; }
    .notification-content { display: flex; align-items: center; gap: 0.75rem; font-size: 0.875rem; font-weight: 500; }
    .notification-success i { color: #06d6a0; font-size: 1.25rem; }
    .notification-error i { color: #ff7675; font-size: 1.25rem; }
`;
document.head.appendChild(notificationStyles);

// Close modal events
document.addEventListener('click', e => {
    if (e.target.classList.contains('modal-overlay')) {
        if (testModal?.classList.contains('active')) closeTestModal();
        if (document.getElementById('questionModal')?.classList.contains('active')) closeQuestionModal();
    }
});

document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
        if (document.getElementById('questionModal')?.classList.contains('active')) closeQuestionModal();
        else if (testModal?.classList.contains('active')) closeTestModal();
    }
});


// =====================================================
// TEST CATEGORY MANAGEMENT
// =====================================================

const testCategoryModal = document.getElementById('testCategoryManagementModal');
const manageCategoriesBtn = document.getElementById('manageCategoriesBtn');
const testCategoryForm = document.getElementById('testCategoryForm');
const testCategoryNameInput = document.getElementById('testCategoryName');

// Open test category management modal
if (manageCategoriesBtn) {
    manageCategoriesBtn.addEventListener('click', () => {
        openTestCategoryManagementModal();
    });
}

/**
 * Open test category management modal
 */
function openTestCategoryManagementModal() {
    if (testCategoryModal) {
        testCategoryModal.classList.add('active');
        loadTestCategoriesManagement();
        resetTestCategoryForm();
    }
}

/**
 * Close test category management modal
 */
function closeTestCategoryManagementModal() {
    if (testCategoryModal) {
        testCategoryModal.classList.remove('active');
        resetTestCategoryForm();
    }
}

/**
 * Load all test categories for management
 */
async function loadTestCategoriesManagement() {
    try {
        const response = await fetch('/Admin/GetTestCategoriesManagement');
        const result = await response.json();

        if (result.success && result.data) {
            renderTestCategoriesTable(result.data);
        } else {
            document.getElementById('testCategoriesTableBody').innerHTML = 
                '<tr><td colspan="7" class="text-center">Không thể tải danh mục</td></tr>';
        }
    } catch (error) {
        console.error('Error loading test categories:', error);
        document.getElementById('testCategoriesTableBody').innerHTML = 
            '<tr><td colspan="7" class="text-center">Lỗi khi tải danh mục</td></tr>';
    }
}

/**
 * Render test categories table
 */
function renderTestCategoriesTable(categories) {
    const tbody = document.getElementById('testCategoriesTableBody');
    
    if (!categories || categories.length === 0) {
        tbody.innerHTML = '<tr><td colspan="7" class="text-center">Chưa có danh mục nào</td></tr>';
        return;
    }

    tbody.innerHTML = categories.map((cat, index) => `
        <tr>
            <td>${index + 1}</td>
            <td><strong>${cat.categoryName}</strong></td>
            <td><code style="background: rgba(102, 126, 234, 0.1); padding: 0.25rem 0.5rem; border-radius: 4px; color: var(--primary-color); font-weight: 600;">${cat.categoryCode}</code></td>
            <td>${cat.testCount || 0}</td>
            <td>${cat.displayOrder}</td>
            <td>
                ${cat.isActive 
                    ? '<span class="badge badge-success">Hoạt động</span>' 
                    : '<span class="badge badge-secondary">Không hoạt động</span>'}
            </td>
            <td>
                <div class="btn-group">
                    <button class="btn-sm btn-primary" onclick="editTestCategory('${cat.categoryId}')">
                        <i class="bi bi-pencil"></i> Sửa
                    </button>
                    <button class="btn-sm btn-danger" onclick="deleteTestCategory('${cat.categoryId}', ${cat.testCount})">
                        <i class="bi bi-trash"></i> Xóa
                    </button>
                </div>
            </td>
        </tr>
    `).join('');
}

/**
 * Reset test category form
 */
function resetTestCategoryForm() {
    if (testCategoryForm) {
        testCategoryForm.reset();
        document.getElementById('testCategoryId').value = '';
        document.getElementById('testCategoryCode').value = '';
        document.getElementById('testCategoryFormTitle').textContent = 'Thêm Danh Mục Mới';
        document.getElementById('testCategorySubmitText').textContent = 'Thêm Danh Mục';
        document.getElementById('testCategoryIsActive').checked = true;
        document.getElementById('testCategoryDisplayOrder').value = '0';
    }
}

/**
 * Auto-generate category code from name
 */
if (testCategoryNameInput) {
    testCategoryNameInput.addEventListener('input', function() {
        const categoryCodeInput = document.getElementById('testCategoryCode');
        // Only auto-generate if code field is empty or when adding new category
        if (categoryCodeInput && !document.getElementById('testCategoryId').value) {
            const categoryCode = this.value
                .toUpperCase()
                .normalize('NFD')
                .replace(/[\u0300-\u036f]/g, '')
                .replace(/đ/gi, 'D')
                .replace(/[^A-Z0-9\s]/g, '')
                .replace(/\s+/g, '_')
                .substring(0, 50);
            categoryCodeInput.value = categoryCode;
        }
    });
}

/**
 * Edit test category
 */
async function editTestCategory(categoryId) {
    try {
        const response = await fetch('/Admin/GetTestCategoriesManagement');
        const result = await response.json();

        if (result.success && result.data) {
            const category = result.data.find(c => c.categoryId === categoryId);
            
            if (category) {
                document.getElementById('testCategoryId').value = category.categoryId;
                document.getElementById('testCategoryName').value = category.categoryName;
                document.getElementById('testCategoryCode').value = category.categoryCode;
                document.getElementById('testCategoryDescription').value = category.description || '';
                document.getElementById('testCategoryDisplayOrder').value = category.displayOrder;
                document.getElementById('testCategoryIsActive').checked = category.isActive;
                
                document.getElementById('testCategoryFormTitle').textContent = 'Chỉnh Sửa Danh Mục';
                document.getElementById('testCategorySubmitText').textContent = 'Cập Nhật';
                
                // Scroll to form
                document.querySelector('.form-section').scrollTop = 0;
            }
        }
    } catch (error) {
        console.error('Error loading category:', error);
        showTestToast('Không thể tải dữ liệu danh mục', 'error');
    }
}

/**
 * Delete test category
 */
async function deleteTestCategory(categoryId, testCount) {
    if (testCount > 0) {
        showTestToast(`Không thể xóa danh mục có ${testCount} test`, 'error');
        return;
    }

    if (!confirm('⚠️ Bạn có chắc chắn muốn xóa danh mục này?\n\nHành động này không thể hoàn tác!')) {
        return;
    }

    try {
        const response = await fetch(`/Admin/DeleteTestCategory/${categoryId}`, {
            method: 'POST'
        });

        const result = await response.json();

        if (result.success) {
            showTestToast(result.message, 'success');
            loadTestCategoriesManagement();
        } else {
            showTestToast(result.message, 'error');
        }
    } catch (error) {
        console.error('Error deleting category:', error);
        showTestToast('Không thể xóa danh mục', 'error');
    }
}

/**
 * Submit test category form (Create or Update)
 */
if (testCategoryForm) {
    testCategoryForm.addEventListener('submit', async (e) => {
        e.preventDefault();

        const categoryId = document.getElementById('testCategoryId').value;
        const isEdit = categoryId !== '';
        const categoryName = document.getElementById('testCategoryName').value.trim();
        const categoryCode = document.getElementById('testCategoryCode').value.trim().toUpperCase();

        const data = {
            categoryId: categoryId || '00000000-0000-0000-0000-000000000000',
            categoryName: categoryName,
            categoryCode: categoryCode,
            description: document.getElementById('testCategoryDescription').value.trim(),
            displayOrder: parseInt(document.getElementById('testCategoryDisplayOrder').value) || 0,
            isActive: document.getElementById('testCategoryIsActive').checked
        };

        // Validation
        if (!data.categoryName || data.categoryName.length < 2) {
            showTestToast('Tên danh mục phải có ít nhất 2 ký tự', 'error');
            return;
        }

        if (!data.categoryCode || data.categoryCode.length < 2) {
            showTestToast('Mã danh mục phải có ít nhất 2 ký tự', 'error');
            return;
        }

        // Validate category code format (only uppercase letters, numbers, underscore)
        if (!/^[A-Z0-9_]+$/.test(data.categoryCode)) {
            showTestToast('Mã danh mục chỉ được chứa chữ cái viết hoa, số và dấu gạch dưới', 'error');
            return;
        }

        const url = isEdit ? '/Admin/UpdateTestCategory' : '/Admin/CreateTestCategory';

        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data)
            });

            const result = await response.json();

            if (result.success) {
                showTestToast(result.message, 'success');
                resetTestCategoryForm();
                loadTestCategoriesManagement();
            } else {
                showTestToast(result.message, 'error');
            }
        } catch (error) {
            console.error('Error saving category:', error);
            showTestToast('Không thể lưu danh mục', 'error');
        }
    });
}

/**
 * Show toast notification for test management
 */
function showTestToast(message, type = 'info') {
    // Remove existing toasts
    const existingToasts = document.querySelectorAll('.toast');
    existingToasts.forEach(toast => toast.remove());

    // Create toast element
    const toast = document.createElement('div');
    toast.className = `toast toast-${type} show`;
    
    const icon = {
        'success': 'bi-check-circle-fill',
        'error': 'bi-x-circle-fill',
        'warning': 'bi-exclamation-triangle-fill',
        'info': 'bi-info-circle-fill'
    }[type] || 'bi-info-circle-fill';
    
    toast.innerHTML = `
        <i class="bi ${icon}"></i>
        <span>${message}</span>
    `;
    
    document.body.appendChild(toast);
    
    // Auto remove after 3 seconds
    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// Make functions globally accessible
window.openTestCategoryManagementModal = openTestCategoryManagementModal;
window.closeTestCategoryManagementModal = closeTestCategoryManagementModal;
window.editTestCategory = editTestCategory;
window.deleteTestCategory = deleteTestCategory;
window.resetTestCategoryForm = resetTestCategoryForm;
window.showTestToast = showTestToast;
