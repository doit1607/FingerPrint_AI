// MBTI Questions Management JavaScript

// Modal functionality
const modal = document.getElementById('questionModal');
const addQuestionBtn = document.getElementById('addQuestionBtn');
const closeModal = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const questionForm = document.getElementById('questionForm');
const modalTitle = document.getElementById('modalTitle');

// ✅ Answer management
const answersList = document.getElementById('answersList');
const btnAddAnswer = document.getElementById('btnAddAnswer');
const btnRemoveAnswer = document.getElementById('btnRemoveAnswer');
let answerCount = 4; // Start with 4 default answers

// ✅ Open modal for adding question
addQuestionBtn.addEventListener('click', () => {
    modalTitle.textContent = 'Thêm Câu Hỏi Mới';
    questionForm.reset();
    document.getElementById('questionId').value = '';

    // ✅ Reset to 4 default answers với nút thêm/xóa
    resetAnswersToDefault();

    // Hide answer info
    hideAnswerInfo();

    document.getElementById('questionIsActive').checked = true;
    modal.classList.add('active');
});

// ✅ Reset answers to default (4 answers) - DYNAMIC
function resetAnswersToDefault() {
    answersList.innerHTML = '';
    answerCount = 0;
    
    const defaultAnswers = ['Rất đồng ý', 'Đồng ý', 'Không đồng ý', 'Rất không đồng ý'];
    
    defaultAnswers.forEach((text) => {
        answerCount++;
        addAnswerField(answerCount, text);
    });
    
    updateAnswerButtons();
}

// ✅ Add new answer field - DYNAMIC
function addAnswerField(index, value = '', optionValue = '', scoreValue = '') {
    const answerItem = document.createElement('div');
    answerItem.className = 'answer-item';
    answerItem.setAttribute('data-answer-index', index);
    
    answerItem.innerHTML = `
        <span class="answer-number">${index}</span>
        <input type="text" class="form-control answer-input" id="answer${index}" 
               value="${value}" required 
               placeholder="Nhập đáp án ${index}"
               title="Đáp án ${index}">
        <button type="button" class="btn-delete-answer" data-index="${index}" title="Xóa đáp án này">
            <i class="bi bi-x-circle"></i>
        </button>
        <small class="answer-info" id="answerInfo${index}" style="display: none; margin-left: 10px; color: #666;"></small>
    `;
    
    answersList.appendChild(answerItem);
    
    // ✅ Add delete button handler for this specific answer
    const deleteBtn = answerItem.querySelector('.btn-delete-answer');
    deleteBtn.addEventListener('click', () => deleteAnswer(index));
    
    // Show option info if available (for edit mode)
    if (optionValue && scoreValue !== '') {
        showAnswerInfo(index, optionValue, scoreValue);
    }
}

// ✅ Delete specific answer
function deleteAnswer(index) {
    if (answerCount <= 2) {
        showNotification('Phải có ít nhất 2 đáp án!', 'warning');
        return;
    }
    
    const answerItem = answersList.querySelector(`[data-answer-index="${index}"]`);
    if (answerItem) {
        answerItem.remove();
        renumberAnswers();
    }
}

// ✅ Renumber all answers after deletion
function renumberAnswers() {
    const items = answersList.querySelectorAll('.answer-item');
    items.forEach((item, idx) => {
        const newIndex = idx + 1;
        item.setAttribute('data-answer-index', newIndex);
        item.querySelector('.answer-number').textContent = newIndex;
        
        const input = item.querySelector('.answer-input');
        const oldId = input.id;
        input.id = `answer${newIndex}`;
        input.placeholder = `Nhập đáp án ${newIndex}`;
        input.title = `Đáp án ${newIndex}`;
        
        const deleteBtn = item.querySelector('.btn-delete-answer');
        deleteBtn.setAttribute('data-index', newIndex);
        
        // Re-attach delete handler
        deleteBtn.onclick = () => deleteAnswer(newIndex);
        
        const infoElement = item.querySelector('.answer-info');
        if (infoElement) {
            infoElement.id = `answerInfo${newIndex}`;
        }
    });
    answerCount = items.length;
    updateAnswerButtons();
}

// ✅ Add answer button handler
btnAddAnswer.addEventListener('click', () => {
    if (answerCount >= 10) {
        showNotification('Tối đa 10 đáp án!', 'warning');
        return;
    }
    
    answerCount++;
    addAnswerField(answerCount, '');
    
    // Focus on new input
    const newInput = document.getElementById(`answer${answerCount}`);
    if (newInput) {
        newInput.focus();
    }
    
    updateAnswerButtons();
});

// ✅ Remove last answer button handler
btnRemoveAnswer.addEventListener('click', () => {
    if (answerCount <= 2) {
        showNotification('Phải có ít nhất 2 đáp án!', 'warning');
        return;
    }
    
    const lastItem = answersList.querySelector(`[data-answer-index="${answerCount}"]`);
    if (lastItem) {
        lastItem.remove();
        answerCount--;
        updateAnswerButtons();
    }
});

// ✅ Update button states
function updateAnswerButtons() {
    if (btnAddAnswer && btnRemoveAnswer) {
        btnAddAnswer.disabled = answerCount >= 10;
        btnRemoveAnswer.disabled = answerCount <= 2;
        
        // Update button text to show count
        const addText = btnAddAnswer.querySelector('span') || btnAddAnswer;
        const removeText = btnRemoveAnswer.querySelector('span') || btnRemoveAnswer;
        
        // Visual feedback
        if (answerCount >= 10) {
            btnAddAnswer.style.opacity = '0.5';
            btnAddAnswer.title = 'Đã đạt tối đa 10 đáp án';
        } else {
            btnAddAnswer.style.opacity = '1';
            btnAddAnswer.title = 'Thêm đáp án';
        }
        
        if (answerCount <= 2) {
            btnRemoveAnswer.style.opacity = '0.5';
            btnRemoveAnswer.title = 'Phải có ít nhất 2 đáp án';
        } else {
            btnRemoveAnswer.style.opacity = '1';
            btnRemoveAnswer.title = 'Xóa đáp án cuối';
        }
    }
}

// Close modal
closeModal.addEventListener('click', () => modal.classList.remove('active'));
cancelBtn.addEventListener('click', () => modal.classList.remove('active'));

// Close modal on outside click
modal.addEventListener('click', (e) => {
    if (e.target === modal) {
        modal.classList.remove('active');
    }
});

// ✅ Helper: Hide answer info
function hideAnswerInfo() {
    const allInfos = document.querySelectorAll('.answer-info');
    allInfos.forEach(info => {
        info.style.display = 'none';
    });
}

// ✅ Helper: Show answer info (for edit mode)
function showAnswerInfo(index, optionValue, scoreValue) {
    const infoElement = document.getElementById(`answerInfo${index}`);
    if (infoElement) {
        infoElement.textContent = `Giá trị: ${optionValue} | Điểm: ${scoreValue}`;
        infoElement.style.display = 'inline';
    }
}

// ✅ Edit question - Load từ database với đầy đủ Answer Options
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async () => {
        const questionId = btn.dataset.id;

        console.log('📝 ===== EDIT BUTTON CLICKED =====');
        console.log('Question ID:', questionId);

        try {
            const response = await fetch(`/Admin/GetMBTIQuestion?id=${questionId}`);
            
            console.log('📥 ===== GET QUESTION RESPONSE =====');
            console.log('Response status:', response.status);
            console.log('Response ok?', response.ok);
            
            const result = await response.json();
            
            console.log('Response result:', JSON.stringify(result, null, 2));

            if (result.success) {
                const question = result.data;
                
                console.log('📋 ===== QUESTION DATA FROM DATABASE =====');
                console.log('Question object:', question);
                console.log('question.dimension RAW value:', question.dimension);
                console.log('question.dimension type:', typeof question.dimension);
                console.log('question.dimension length:', question.dimension ? question.dimension.length : 0);
                
                modalTitle.textContent = 'Chỉnh Sửa Câu Hỏi';

                document.getElementById('questionId').value = question.id;
                document.getElementById('questionText').value = question.text;
                
                // ✅ LOG: Before setting dimension
                const dimensionSelect = document.getElementById('questionDimension');
                console.log('🎯 ===== SETTING DIMENSION VALUE =====');
                console.log('SELECT element before:', dimensionSelect);
                console.log('SELECT current value before:', dimensionSelect.value);
                console.log('SELECT options available:', Array.from(dimensionSelect.options).map(opt => ({
                    value: opt.value,
                    text: opt.text,
                    selected: opt.selected
                })));
                
                dimensionSelect.value = question.dimension;
                
                console.log('SELECT value after setting:', dimensionSelect.value);
                console.log('Did value change successfully?', dimensionSelect.value === question.dimension);
                
                // Check if the value exists in options
                const optionExists = Array.from(dimensionSelect.options).some(opt => opt.value === question.dimension);
                console.log('Does dimension value exist in SELECT options?', optionExists);
                
                if (!optionExists) {
                    console.warn('⚠️ WARNING: Dimension value from DB does NOT exist in SELECT options!');
                    console.warn('Expected value:', question.dimension);
                    console.warn('Available values:', Array.from(dimensionSelect.options).map(opt => opt.value));
                }
                
                document.getElementById('questionOrder').value = question.orderIndex;
                document.getElementById('questionIsActive').checked = question.isActive;

                // ✅ Clear existing answers
                answersList.innerHTML = '';
                answerCount = 0;

                // ✅ Load Answer Options từ database
                if (question.answerOptions && question.answerOptions.length > 0) {
                    // Sort by DisplayOrder
                    const sortedOptions = question.answerOptions.sort((a, b) => a.displayOrder - b.displayOrder);
                    
                    // Add each answer field
                    sortedOptions.forEach((option) => {
                        answerCount++;
                        addAnswerField(
                            answerCount,
                            option.optionText,
                            option.optionValue,
                            option.scoreValue
                        );
                    });
                    
                    console.log('✅ Loaded Answer Options from database:', sortedOptions);
                } 
                // Fallback: Nếu không có answerOptions, dùng answers (backward compatibility)
                else if (question.answers && question.answers.length > 0) {
                    question.answers.forEach((text) => {
                        answerCount++;
                        addAnswerField(answerCount, text);
                    });
                    console.log('⚠️ Loaded answers from legacy format');
                }

                updateAnswerButtons();
                modal.classList.add('active');
            } else {
                console.error('❌ Get question failed:', result.message);
                showNotification('Lỗi khi tải dữ liệu câu hỏi', 'error');
            }
        } catch (error) {
            console.error('💥 ===== EXCEPTION IN GET QUESTION =====');
            console.error('Error type:', error.name);
            console.error('Error message:', error.message);
            console.error('Error stack:', error.stack);
            console.error('Full error:', error);
            showNotification('Không thể tải dữ liệu câu hỏi', 'error');
        }
    });
});

// ✅ Save question (Create or Update) - Collect all answers dynamically
questionForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const questionId = document.getElementById('questionId').value;
    const isEdit = questionId !== '';

    // ✅ Collect all answers dynamically
    const answerInputs = answersList.querySelectorAll('.answer-input');
    const answers = Array.from(answerInputs).map(input => input.value.trim());

    // ✅ Validation
    if (answers.length < 2) {
        showNotification('Phải có ít nhất 2 đáp án!', 'error');
        return;
    }

    if (answers.length > 10) {
        showNotification('Tối đa 10 đáp án!', 'error');
        return;
    }

    if (answers.some(a => !a)) {
        showNotification('Tất cả đáp án phải có nội dung!', 'error');
        return;
    }

    // Check for duplicate answers
    const uniqueAnswers = new Set(answers.map(a => a.toLowerCase()));
    if (uniqueAnswers.size !== answers.length) {
        showNotification('Các đáp án không được trùng lặp!', 'warning');
        return;
    }

    // ✅ LOG: Thu thập dữ liệu từ form
    const dimensionValue = document.getElementById('questionDimension').value;
    console.log('📝 ===== FORM DATA COLLECTION =====');
    console.log('Dimension SELECT element:', document.getElementById('questionDimension'));
    console.log('Dimension RAW value:', dimensionValue);
    console.log('Dimension value length:', dimensionValue ? dimensionValue.length : 0);
    console.log('Dimension value type:', typeof dimensionValue);
    console.log('Is dimension empty?', dimensionValue === '');
    console.log('Is dimension null/undefined?', dimensionValue == null);

    const data = {
        text: document.getElementById('questionText').value,
        dimension: dimensionValue,
        orderIndex: parseInt(document.getElementById('questionOrder').value),
        answers: answers,
        isActive: document.getElementById('questionIsActive').checked
    };

    if (isEdit) {
        data.id = parseInt(questionId);
    }

    // ✅ LOG: Dữ liệu sẽ gửi đi
    console.log('📦 ===== DATA TO SEND =====');
    console.log('Full data object:', JSON.stringify(data, null, 2));
    console.log('data.dimension:', data.dimension);
    console.log('data.dimension type:', typeof data.dimension);
    console.log('data.dimension === ""?', data.dimension === '');

    const url = isEdit ? '/Admin/UpdateMBTIQuestion' : '/Admin/CreateMBTIQuestion';
    console.log('🌐 Request URL:', url);
    console.log('🔄 Is Edit Mode?', isEdit);

    try {
        // Show loading on button
        const saveBtn = document.getElementById('saveBtn');
        const originalText = saveBtn.innerHTML;
        saveBtn.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang lưu...';
        saveBtn.disabled = true;

        // ✅ LOG: Trước khi gửi request
        console.log('🚀 ===== SENDING REQUEST =====');
        console.log('Request body:', JSON.stringify(data));

        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(data)
        });

        // ✅ LOG: Response status
        console.log('📥 ===== RESPONSE RECEIVED =====');
        console.log('Response status:', response.status);
        console.log('Response ok?', response.ok);

        const result = await response.json();

        // ✅ LOG: Response data
        console.log('Response result:', JSON.stringify(result, null, 2));
        console.log('Success?', result.success);
        console.log('Message:', result.message);

        // Restore button
        saveBtn.innerHTML = originalText;
        saveBtn.disabled = false;

        if (result.success) {
            console.log('✅ SUCCESS - Reloading page...');
            showNotification(result.message, 'success');
            setTimeout(() => location.reload(), 1000);
        } else {
            console.error('❌ FAILED - Error message:', result.message);
            showNotification(result.message, 'error');
        }
    } catch (error) {
        console.error('💥 ===== EXCEPTION OCCURRED =====');
        console.error('Error type:', error.name);
        console.error('Error message:', error.message);
        console.error('Error stack:', error.stack);
        console.error('Full error:', error);
        
        showNotification('Không thể lưu câu hỏi', 'error');
        
        // Restore button
        const saveBtn = document.getElementById('saveBtn');
        saveBtn.innerHTML = '<i class="bi bi-check-circle"></i> Lưu Câu Hỏi';
        saveBtn.disabled = false;
    }
});

// Delete question
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', async () => {
        if (confirm('⚠️ Bạn có chắc muốn xóa câu hỏi này?\n\nHành động này không thể hoàn tác!')) {
            const questionId = btn.dataset.id;

            try {
                const response = await fetch(`/Admin/DeleteMBTIQuestion?id=${questionId}`, {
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
                showNotification('Không thể xóa câu hỏi', 'error');
            }
        }
    });
});

// Toggle question status
document.querySelectorAll('.btn-toggle').forEach(btn => {
    btn.addEventListener('click', async () => {
        const questionId = btn.dataset.id;

        try {
            const response = await fetch(`/Admin/ToggleMBTIQuestionStatus?id=${questionId}`, {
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
            showNotification('Không thể cập nhật trạng thái', 'error');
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
const dimensionFilter = document.getElementById('dimensionFilter');

dimensionFilter.addEventListener('change', applyFilters);

function applyFilters() {
    const searchTerm = searchInput.value;
    const dimension = dimensionFilter.value;

    const url = new URL(window.location.href);
    url.searchParams.set('searchTerm', searchTerm);
    url.searchParams.set('dimensionFilter', dimension);
    url.searchParams.set('page', '1');

    window.location.href = url.toString();
}

// Notification helper
function showNotification(message, type = 'info') {
    // Simple alert for now - can be replaced with toast library
    const icon = type === 'success' ? '✅' : type === 'error' ? '❌' : type === 'warning' ? '⚠️' : 'ℹ️';
    alert(`${icon} ${message}`);
}

// ✅ Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    console.log('MBTI Questions Management page loaded');

    // Highlight dimension based on filter
    const currentDimension = new URLSearchParams(window.location.search).get('dimensionFilter');
    if (currentDimension && currentDimension !== 'All') {
        console.log('Current dimension filter:', currentDimension);
    }
    
    // ✅ Initialize button states
    if (btnAddAnswer && btnRemoveAnswer) {
        updateAnswerButtons();
    }
    
    console.log('✅ Answer management initialized with dynamic add/remove functionality');
});