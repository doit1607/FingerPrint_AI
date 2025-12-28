// MBTI Questions Management JavaScript

// Modal functionality
const modal = document.getElementById('questionModal');
const addQuestionBtn = document.getElementById('addQuestionBtn');
const closeModal = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const questionForm = document.getElementById('questionForm');
const modalTitle = document.getElementById('modalTitle');

// Open modal for adding question
addQuestionBtn.addEventListener('click', () => {
    modalTitle.textContent = 'Thêm Câu Hỏi Mới';
    questionForm.reset();
    document.getElementById('questionId').value = '';

    // Reset answers to default
    document.getElementById('answer1').value = 'Rất đồng ý';
    document.getElementById('answer2').value = 'Đồng ý';
    document.getElementById('answer3').value = 'Không đồng ý';
    document.getElementById('answer4').value = 'Rất không đồng ý';

    document.getElementById('questionIsActive').checked = true;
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

// Edit question
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async () => {
        const questionId = btn.dataset.id;

        try {
            const response = await fetch(`/Admin/GetMBTIQuestion?id=${questionId}`);
            const result = await response.json();

            if (result.success) {
                const question = result.data;
                modalTitle.textContent = 'Chỉnh Sửa Câu Hỏi';

                document.getElementById('questionId').value = question.id;
                document.getElementById('questionText').value = question.text;
                document.getElementById('questionDimension').value = question.dimension;
                document.getElementById('questionOrder').value = question.orderIndex;
                document.getElementById('questionIsActive').checked = question.isActive;

                // Set answers
                if (question.answers && question.answers.length >= 4) {
                    document.getElementById('answer1').value = question.answers[0];
                    document.getElementById('answer2').value = question.answers[1];
                    document.getElementById('answer3').value = question.answers[2];
                    document.getElementById('answer4').value = question.answers[3];
                }

                modal.classList.add('active');
            } else {
                showNotification('Lỗi khi tải dữ liệu câu hỏi', 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Không thể tải dữ liệu câu hỏi', 'error');
        }
    });
});

// Save question (Create or Update)
questionForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const questionId = document.getElementById('questionId').value;
    const isEdit = questionId !== '';

    const answers = [
        document.getElementById('answer1').value,
        document.getElementById('answer2').value,
        document.getElementById('answer3').value,
        document.getElementById('answer4').value
    ];

    const data = {
        text: document.getElementById('questionText').value,
        dimension: document.getElementById('questionDimension').value,
        orderIndex: parseInt(document.getElementById('questionOrder').value),
        answers: answers,
        isActive: document.getElementById('questionIsActive').checked
    };

    if (isEdit) {
        data.id = parseInt(questionId);
    }

    const url = isEdit ? '/Admin/UpdateMBTIQuestion' : '/Admin/CreateMBTIQuestion';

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
        showNotification('Không thể lưu câu hỏi', 'error');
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
    const icon = type === 'success' ? '✅' : type === 'error' ? '❌' : 'ℹ️';
    alert(`${icon} ${message}`);
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    console.log('MBTI Questions Management page loaded');

    // Highlight dimension based on filter
    const currentDimension = new URLSearchParams(window.location.search).get('dimensionFilter');
    if (currentDimension && currentDimension !== 'All') {
        console.log('Current dimension filter:', currentDimension);
    }
});