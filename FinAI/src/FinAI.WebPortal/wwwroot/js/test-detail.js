// Test Detail Page - Question Management

// =============================================
// TEST TYPE CONFIGURATIONS
// =============================================
const testTypeConfigs = {
    VARK: {
        scoreGroups: ['V', 'A', 'R', 'K'],
        groupLabels: { 'V': 'Visual', 'A': 'Aural', 'R': 'Read/Write', 'K': 'Kinesthetic' },
        defaultAnswers: [
            { text: 'A', group: 'V' },
            { text: 'B', group: 'A' },
            { text: 'C', group: 'R' },
            { text: 'D', group: 'K' }
        ],
        legendClass: 'vark'
    },
    MBTI: {
        useLikertScale: true,
        defaultAnswers: [
            { text: 'Rất đồng ý', point: 4 },
            { text: 'Đồng ý', point: 3 },
            { text: 'Không đồng ý', point: 2 },
            { text: 'Rất không đồng ý', point: 1 }
        ]
    },
    HOLLAND: {
        useLikertScale: true,
        isHolland: true, // Flag để xác định là Holland test
        defaultAnswers: [
            { text: 'Hoàn toàn không đồng ý', point: 1 },
            { text: 'Không đồng ý', point: 2 },
            { text: 'Trung lập', point: 3 },
            { text: 'Đồng ý', point: 4 },
            { text: 'Hoàn toàn đồng ý', point: 5 }
        ]
    },
    CUSTOM: {
        scoreGroups: [],
        defaultAnswers: [
            { text: '', group: '' },
            { text: '', group: '' }
        ]
    }
};

let currentTestType = 'VARK';

// =============================================
// INITIALIZATION
// =============================================
document.addEventListener('DOMContentLoaded', function () {
    initializeEventListeners();
    
    // Initialize test type selector
    const categorySelect = document.getElementById('questionCategory');
    if (categorySelect && !categorySelect.value) {
        categorySelect.value = 'VARK';
        onTestTypeChange();
    }
});

// Get current TestId from hidden field
function getCurrentTestId() {
    return document.getElementById('currentTestId')?.value;
}

// =============================================
// EVENT LISTENERS
// =============================================
function initializeEventListeners() {
    // Add Question buttons
    const addQuestionBtn = document.getElementById('addQuestionBtn');
    const addFirstQuestionBtn = document.getElementById('addFirstQuestionBtn');
    
    if (addQuestionBtn) {
        addQuestionBtn.addEventListener('click', openAddQuestionModal);
    }
    
    if (addFirstQuestionBtn) {
        addFirstQuestionBtn.addEventListener('click', openAddQuestionModal);
    }

    // Modal close buttons
    const closeModalBtn = document.getElementById('closeModal');
    const cancelBtn = document.getElementById('cancelBtn');
    
    if (closeModalBtn) {
        closeModalBtn.addEventListener('click', closeQuestionModal);
    }
    
    if (cancelBtn) {
        cancelBtn.addEventListener('click', closeQuestionModal);
    }

    // Form submit
    const questionForm = document.getElementById('questionForm');
    if (questionForm) {
        questionForm.addEventListener('submit', handleQuestionSubmit);
    }

    // Add/Remove answer buttons
    const btnAddAnswer = document.getElementById('btnAddAnswer');
    const btnRemoveAnswer = document.getElementById('btnRemoveAnswer');
    
    if (btnAddAnswer) {
        btnAddAnswer.addEventListener('click', addAnswerOption);
    }
    
    if (btnRemoveAnswer) {
        btnRemoveAnswer.addEventListener('click', removeLastAnswerOption);
    }

    // Delete answer buttons (delegated)
    document.addEventListener('click', function(e) {
        if (e.target.closest('.btn-delete-answer')) {
            const btn = e.target.closest('.btn-delete-answer');
            const index = btn.getAttribute('data-index');
            deleteAnswerOption(index);
        }
    });

    // Question action buttons
    document.querySelectorAll('.btn-edit').forEach(btn => {
        btn.addEventListener('click', handleEditQuestion);
    });

    document.querySelectorAll('.btn-toggle').forEach(btn => {
        btn.addEventListener('click', handleToggleStatus);
    });

    document.querySelectorAll('.btn-delete').forEach(btn => {
        btn.addEventListener('click', handleDeleteQuestion);
    });

    // Toggle answer options buttons
    document.querySelectorAll('.btn-toggle-answers').forEach(btn => {
        btn.addEventListener('click', handleToggleAnswers);
    });

    // Close modal on outside click - DISABLED to prevent accidental data loss
    // const modal = document.getElementById('questionModal');
    // if (modal) {
    //     modal.addEventListener('click', function(e) {
    //         if (e.target === modal) {
    //             closeQuestionModal();
    //         }
    //     });
    // }

    // Close modal on Escape key
    const modal = document.getElementById('questionModal');
    if (modal) {
        document.addEventListener('keydown', function(e) {
            if (e.key === 'Escape' && modal.classList.contains('active')) {
                closeQuestionModal();
            }
        });
    }
}

// =============================================
// TEST TYPE CHANGE HANDLER
// =============================================
function onTestTypeChange() {
    const testType = document.getElementById('questionCategory').value;
    currentTestType = testType || 'CUSTOM';
    
    const config = testTypeConfigs[currentTestType];
    const legend = document.getElementById('scoreGroupsLegend');
    const mbtiConfig = document.getElementById('mbtiDimensionConfig');
    const hollandConfig = document.getElementById('hollandDimensionConfig');
    const helpText = document.getElementById('answerHelpText');
    
    // Toggle MBTI dimension selector
    if (mbtiConfig) {
        mbtiConfig.style.display = (currentTestType === 'MBTI') ? 'block' : 'none';
    }
    
    // Toggle HOLLAND dimension selector
    if (hollandConfig) {
        hollandConfig.style.display = (currentTestType === 'HOLLAND') ? 'block' : 'none';
    }
    
    // Update legend and help text
    if (legend && helpText) {
        // Hide all legend sections first
        const varkLegend = document.getElementById('varkLegend');
        const mbtiLegend = document.getElementById('mbtiLegend');
        const hollandLegend = document.getElementById('hollandLegend');
        const varkHelp = document.getElementById('varkHelp');
        const mbtiHelp = document.getElementById('mbtiHelp');
        const hollandHelp = document.getElementById('hollandHelp');
        
        if (varkLegend) varkLegend.style.display = 'none';
        if (mbtiLegend) mbtiLegend.style.display = 'none';
        if (hollandLegend) hollandLegend.style.display = 'none';
        if (varkHelp) varkHelp.style.display = 'none';
        if (mbtiHelp) mbtiHelp.style.display = 'none';
        if (hollandHelp) hollandHelp.style.display = 'none';
        
        // Show appropriate legend and help
        if (currentTestType === 'VARK') {
            legend.style.display = 'flex';
            if (varkLegend) varkLegend.style.display = 'flex';
            if (varkHelp) varkHelp.style.display = 'block';
        } else if (currentTestType === 'MBTI') {
            legend.style.display = 'flex';
            if (mbtiLegend) mbtiLegend.style.display = 'flex';
            if (mbtiHelp) mbtiHelp.style.display = 'block';
        } else if (currentTestType === 'HOLLAND') {
            legend.style.display = 'flex';
            if (hollandLegend) hollandLegend.style.display = 'flex';
            if (hollandHelp) hollandHelp.style.display = 'block';
        } else {
            legend.style.display = 'none';
        }
    }
    
    // Reset answers
    resetAnswersForTestType(currentTestType);
}

// =============================================
// ANSWER MANAGEMENT
// =============================================
function resetAnswersForTestType(testType) {
    const config = testTypeConfigs[testType];
    if (!config) return;
    
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    answersList.innerHTML = '';
    
    if (config.defaultAnswers && config.defaultAnswers.length > 0) {
        config.defaultAnswers.forEach((answer, index) => {
            addAnswerItemWithConfig(index + 1, answer.text, answer.group || '', answer.point || 1, testType);
        });
    }
}

function addAnswerItemWithConfig(index, text, group, point, testType) {
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    const config = testTypeConfigs[testType] || testTypeConfigs['CUSTOM'];
    
    const div = document.createElement('div');
    div.className = 'answer-item';
    div.setAttribute('data-answer-index', index);
    
    let scoreInputHtml = '';
    
    if (config.useLikertScale) {
        // MBTI/EQ - Show point value
        scoreInputHtml = `
            <input type="number" class="answer-point-value" value="${point}" min="0" max="10" 
                   title="Điểm" placeholder="Đ">
        `;
    } else if (config.scoreGroups && config.scoreGroups.length > 0) {
        // VARK/DISC - Dropdown
        const options = config.scoreGroups.map(g => 
            `<option value="${g}" ${g === group ? 'selected' : ''}>${g}</option>`
        ).join('');
        const colorClass = group ? `${config.legendClass}-${group.toLowerCase()}` : '';
        scoreInputHtml = `
            <select class="answer-score-group ${colorClass}" title="Nhóm" onchange="updateScoreGroupColor(this, '${config.legendClass}')">
                <option value="">-</option>
                ${options}
            </select>
        `;
    } else {
        // Custom - Free text
        scoreInputHtml = `
            <input type="text" class="answer-score-group" value="${escapeHtml(group)}" 
                   placeholder="Nhóm" title="Nhóm điểm">
        `;
    }
    
    div.innerHTML = `
        <span class="answer-number">${index}</span>
        <input type="text" class="answer-input" value="${escapeHtml(text)}" 
               required placeholder="Nội dung đáp án">
        ${scoreInputHtml}
        <button type="button" class="btn-delete-answer" data-index="${index}" title="Xóa">
            <i class="bi bi-x-circle"></i>
        </button>
    `;
    
    answersList.appendChild(div);
}

function updateScoreGroupColor(select, legendClass) {
    select.className = 'answer-score-group';
    if (select.value && legendClass) {
        select.classList.add(`${legendClass}-${select.value.toLowerCase()}`);
    }
}

function addAnswerOption() {
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    const currentCount = answersList.querySelectorAll('.answer-item').length;
    
    if (currentCount >= 10) {
        showNotification('error', 'Tối đa 10 đáp án!');
        return;
    }
    
    addAnswerItemWithConfig(currentCount + 1, '', '', 1, currentTestType);
    reindexAnswers();
}

function removeLastAnswerOption() {
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    const items = answersList.querySelectorAll('.answer-item');
    
    if (items.length <= 2) {
        showNotification('error', 'Cần có ít nhất 2 đáp án!');
        return;
    }
    
    items[items.length - 1].remove();
    reindexAnswers();
}

function deleteAnswerOption(index) {
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    const items = answersList.querySelectorAll('.answer-item');
    
    if (items.length <= 2) {
        showNotification('error', 'Cần có ít nhất 2 đáp án!');
        return;
    }
    
    const itemToRemove = answersList.querySelector(`[data-answer-index="${index}"]`);
    if (itemToRemove) {
        itemToRemove.remove();
        reindexAnswers();
    }
}

function reindexAnswers() {
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    const items = answersList.querySelectorAll('.answer-item');
    
    items.forEach((item, index) => {
        const newIndex = index + 1;
        item.setAttribute('data-answer-index', newIndex);
        item.querySelector('.answer-number').textContent = newIndex;
        
        const deleteBtn = item.querySelector('.btn-delete-answer');
        if (deleteBtn) {
            deleteBtn.setAttribute('data-index', newIndex);
        }
    });
}

function collectAnswerOptionsWithGroups() {
    const answersList = document.getElementById('answersList');
    if (!answersList) return [];
    
    const answerItems = answersList.querySelectorAll('.answer-item');
    const answers = [];
    const config = testTypeConfigs[currentTestType];
    
    answerItems.forEach((item, index) => {
        const input = item.querySelector('.answer-input');
        const scoreGroupInput = item.querySelector('.answer-score-group');
        const pointInput = item.querySelector('.answer-point-value');
        
        if (input && input.value.trim()) {
            const answer = {
                optionText: input.value.trim(),
                displayOrder: index + 1,
                pointValue: 1
            };
            
            if (config && config.useLikertScale && pointInput) {
                answer.pointValue = parseInt(pointInput.value) || 1;
                
                // Lấy ScoreDimension từ dropdown tương ứng
                if (currentTestType === 'HOLLAND') {
                    // HOLLAND: Lấy từ hollandDimension (R, I, A, S, E, C)
                    answer.scoreDimension = document.getElementById('hollandDimension')?.value || 'R';
                } else if (currentTestType === 'MBTI') {
                    // MBTI: Lấy từ questionDimension (E/I, S/N, T/F, J/P)
                    answer.scoreDimension = document.getElementById('questionDimension')?.value || 'E/I';
                } else {
                    // Fallback
                    answer.scoreDimension = document.getElementById('questionDimension')?.value || '';
                }
            } else if (scoreGroupInput) {
                answer.optionValue = scoreGroupInput.value;
                answer.scoreDimension = scoreGroupInput.value;
            }
            
            answers.push(answer);
        }
    });
    
    return answers;
}

// =============================================
// MODAL FUNCTIONS
// =============================================
function openAddQuestionModal() {
    const modal = document.getElementById('questionModal');
    const modalTitle = document.getElementById('modalTitle');
    const form = document.getElementById('questionForm');
    
    if (!modal || !form) {
        console.error('Modal or form not found!');
        return;
    }
    
    // Reset form
    form.reset();
    document.getElementById('questionId').value = '';
    
    // Set title
    if (modalTitle) {
        modalTitle.textContent = 'Thêm Câu Hỏi Mới';
    }
    
    // Reset test type selection and trigger change
    const categorySelect = document.getElementById('questionCategory');
    if (categorySelect) {
        categorySelect.value = 'VARK';
        onTestTypeChange();
    }
    
    // Show modal
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

async function openEditQuestionModal(questionId) {
    try {
        const response = await fetch(`/Admin/Questions/Get/${questionId}`);
        const result = await response.json();
        
        if (!result.success) {
            showNotification('error', result.message || 'Không thể tải câu hỏi');
            return;
        }
        
        const question = result.data;
        const modal = document.getElementById('questionModal');
        const modalTitle = document.getElementById('modalTitle');
        
        // Set title
        if (modalTitle) {
            modalTitle.textContent = 'Chỉnh Sửa Câu Hỏi';
        }
        
        // Populate form
        document.getElementById('questionId').value = question.questionId;
        document.getElementById('questionText').value = question.questionText;
        document.getElementById('questionOrder').value = question.displayOrder;
        document.getElementById('questionActive').checked = question.isActive;
        
        // Set test type/category
        const categorySelect = document.getElementById('questionCategory');
        if (categorySelect && question.questionCategory) {
            const answerCount = question.answerOptions ? question.answerOptions.length : 0;
            const testType = detectTestType(question.questionCategory, answerCount);
            categorySelect.value = testType;
            onTestTypeChange();
            
            if (testType === 'MBTI') {
                document.getElementById('questionDimension').value = question.questionCategory;
            } else if (testType === 'HOLLAND') {
                document.getElementById('hollandDimension').value = question.questionCategory;
            }
        }
        
        // Populate answers
        populateAnswerOptionsFromData(question.answerOptions);
        
        // Show modal
        modal.classList.add('active');
        document.body.style.overflow = 'hidden';
    } catch (error) {
        console.error('Error:', error);
        showNotification('error', 'Có lỗi xảy ra khi tải câu hỏi');
    }
}

function closeQuestionModal() {
    const modal = document.getElementById('questionModal');
    if (modal) {
        modal.classList.remove('active');
        document.body.style.overflow = '';
    }
}

function detectTestType(category, answerCount = 0) {
    if (!category) return 'CUSTOM';
    
    const categoryUpper = category.toUpperCase();
    
    // Check MBTI first (has specific format with /)
    const mbtiDimensions = ['E/I', 'I/E', 'S/N', 'N/S', 'T/F', 'F/T', 'J/P', 'P/J'];
    if (mbtiDimensions.includes(category)) return 'MBTI';
    
    // Check for full test names
    if (categoryUpper === 'VARK') return 'VARK';
    if (categoryUpper === 'HOLLAND' || categoryUpper === 'RIASEC') return 'HOLLAND';
    
    // For single letter dimensions, use answer count to determine test type
    if (categoryUpper.length === 1 && answerCount > 0) {
        if (answerCount === 5) return 'HOLLAND';  // Holland has 5 Likert scale answers
        if (answerCount === 4) return 'VARK';     // VARK has 4 answers
        if (answerCount === 2) return 'MBTI';     // MBTI has 2 answers
    }
    
    // Fallback: check by unique letters
    if (categoryUpper.length === 1) {
        // Letters unique to VARK
        if (categoryUpper === 'V' || categoryUpper === 'K') return 'VARK';
        
        // Letters unique to HOLLAND
        if (categoryUpper === 'I' || categoryUpper === 'E' || categoryUpper === 'C') return 'HOLLAND';
        
        // For overlapping letters (A, R, S), check test category from page
        const testCategoryElement = document.querySelector('.test-category-badge');
        if (testCategoryElement) {
            const testCategory = testCategoryElement.textContent.toUpperCase();
            if (testCategory.includes('HOLLAND') || testCategory.includes('CAREER') || testCategory.includes('NGHỀ NGHIỆP')) {
                return 'HOLLAND';
            }
            if (testCategory.includes('VARK') || testCategory.includes('HỌC TẬP')) {
                return 'VARK';
            }
        }
        
        // Default: assume HOLLAND for A, R, S (more common)
        if (categoryUpper === 'A' || categoryUpper === 'R' || categoryUpper === 'S') {
            return 'HOLLAND';
        }
    }
    
    return 'CUSTOM';
}

function populateAnswerOptionsFromData(options) {
    const answersList = document.getElementById('answersList');
    if (!answersList) return;
    
    answersList.innerHTML = '';
    
    if (!options || options.length === 0) {
        onTestTypeChange();
        return;
    }
    
    options.sort((a, b) => a.displayOrder - b.displayOrder);
    
    options.forEach((option, index) => {
        const group = option.optionValue || option.scoreDimension || '';
        const point = option.pointValue || 1;
        addAnswerItemWithConfig(index + 1, option.optionText || '', group, point, currentTestType);
    });
}

// =============================================
// FORM SUBMISSION
// =============================================
async function handleQuestionSubmit(e) {
    e.preventDefault();

    const testId = getCurrentTestId();
    const questionId = document.getElementById('questionId').value;
    const isEdit = !!questionId;

    // Collect answers
    const answers = collectAnswerOptionsWithGroups();

    if (answers.length < 2) {
        showNotification('error', 'Cần có ít nhất 2 đáp án!');
        return;
    }

    // Get category based on test type
    let category = '';
    const testType = document.getElementById('questionCategory')?.value || 'CUSTOM';

    if (testType === 'MBTI') {
        category = document.getElementById('questionDimension')?.value || 'E/I';
    } else if (testType === 'HOLLAND') {
        // HOLLAND: Category là chiều RIASEC (R, I, A, S, E, C)
        category = document.getElementById('hollandDimension')?.value || 'R';
    } else {
        category = testType;
    }

    // Determine displayOrder: when user leaves the "Thứ Tự" empty,
    // fetch current questions and use (max displayOrder) + 1
    let displayOrderInput = (document.getElementById('questionOrder')?.value || '').toString().trim();
    let computedDisplayOrder = 1;
    if (displayOrderInput === '') {
        try {
            // fetch existing questions for this test to compute max order
            const resp = await fetch(`/Admin/Tests/GetQuestions/${testId}`, { credentials: 'same-origin' });
            if (resp.ok) {
                const json = await resp.json();
                if (json.success && Array.isArray(json.data) && json.data.length > 0) {
                    const orders = json.data.map(q => Number(q.displayOrder ?? q.DisplayOrder ?? 0)).filter(n => !isNaN(n) && isFinite(n));
                    const maxOrder = orders.length ? Math.max(...orders) : 0;
                    computedDisplayOrder = maxOrder + 1;
                } else {
                    computedDisplayOrder = 1;
                }
            } else {
                // fallback to 1 if fetch fails
                computedDisplayOrder = 1;
            }
        } catch (err) {
            console.error('Error fetching questions to compute order:', err);
            computedDisplayOrder = 1;
        }
    } else {
        computedDisplayOrder = parseInt(displayOrderInput) || 1;
    }

    const data = {
        testId: testId,

        questionText: document.getElementById('questionText').value.trim(),
        questionType: 'SingleChoice',
        questionCategory: category,
        displayOrder: computedDisplayOrder,
        isRequired: true,
        isActive: document.getElementById('questionActive').checked,
        answerOptions: answers
    };

    if (isEdit) {
        data.questionId = questionId;
    }

    try {
        const url = isEdit ? `/Admin/Questions/Update/${questionId}` : '/Admin/Questions/Create';
        const method = isEdit ? 'PUT' : 'POST';

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data),
            credentials: 'same-origin'
        });

        const result = await response.json();

        if (result.success) {
            showNotification('success', result.message || (isEdit ? 'Cập nhật thành công!' : 'Thêm câu hỏi thành công!'));
            closeQuestionModal();
            setTimeout(() => window.location.reload(), 1000);
        } else {
            showNotification('error', result.message || 'Có lỗi xảy ra!');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('error', 'Không thể kết nối đến server!');
    }
}

// =============================================
// QUESTION ACTIONS
// =============================================
function handleEditQuestion(e) {
    const questionId = e.currentTarget.dataset.id;
    openEditQuestionModal(questionId);
}

async function handleToggleStatus(e) {
    const questionId = e.currentTarget.dataset.id;
    
    try {
        const response = await fetch(`/Admin/Questions/ToggleStatus/${questionId}`, { method: 'POST' });
        const result = await response.json();
        
        if (result.success) {
            showNotification('success', result.message);
            setTimeout(() => window.location.reload(), 500);
        } else {
            showNotification('error', result.message);
        }
    } catch (error) {
        showNotification('error', 'Có lỗi xảy ra!');
    }
}

async function handleDeleteQuestion(e) {
    const questionId = e.currentTarget.dataset.id;
    
    if (!confirm('Bạn có chắc chắn muốn xóa câu hỏi này?')) {
        return;
    }
    
    try {
        const response = await fetch(`/Admin/Questions/Delete/${questionId}`, { method: 'DELETE' });
        const result = await response.json();
        
        if (result.success) {
            showNotification('success', result.message);
            
            const questionItem = document.querySelector(`[data-question-id="${questionId}"]`);
            if (questionItem) {
                questionItem.style.animation = 'fadeOut 0.3s ease';
                setTimeout(() => questionItem.remove(), 300);
            }
        } else {
            showNotification('error', result.message);
        }
    } catch (error) {
        showNotification('error', 'Có lỗi xảy ra!');
    }
}

function handleToggleAnswers(e) {
    const btn = e.currentTarget;
    const questionItem = btn.closest('.question-item');
    const answerOptions = questionItem.querySelector('.answer-options');
    const icon = btn.querySelector('i');
    
    if (answerOptions.classList.contains('collapsed')) {
        // Mở rộng
        answerOptions.classList.remove('collapsed');
        btn.classList.add('expanded');
        icon.style.transform = 'rotate(180deg)';
    } else {
        // Thu gọn
        answerOptions.classList.add('collapsed');
        btn.classList.remove('expanded');
        icon.style.transform = 'rotate(0deg)';
    }
}

// =============================================
// UTILITY FUNCTIONS
// =============================================
function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function showNotification(type, message) {
    const existing = document.querySelector('.notification');
    if (existing) existing.remove();
    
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

// =============================================
// DYNAMIC STYLES
// =============================================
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
    
    @keyframes fadeOut {
        from { opacity: 1; transform: translateX(0); }
        to { opacity: 0; transform: translateX(-20px); }
    }
    
    #questionModal.active { display: flex; }
    #questionModal { display: none; }
`;
document.head.appendChild(notificationStyles);