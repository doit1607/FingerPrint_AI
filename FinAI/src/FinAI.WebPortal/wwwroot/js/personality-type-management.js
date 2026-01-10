// Personality Type Management JavaScript

// Open modal for adding new personality type
function openAddPersonalityTypeModal() {
    const modal = document.getElementById('personalityTypeModal');
    const form = document.getElementById('personalityTypeForm');
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');

    // Reset form
    form.reset();
    document.getElementById('typeId').value = '0';

    // Set action URL for create
    form.action = '/Admin/CreatePersonalityType';

    // Update modal title and button text
    modalTitle.textContent = 'Thêm Loại Tính Cách Mới';
    submitBtnText.textContent = 'Thêm Mới';

    // Reset color picker
    document.getElementById('colorPicker').value = '#667eea';
    document.getElementById('colorCode').value = '#667eea';
    document.getElementById('colorPreview').style.background = '#667eea';

    // Show modal
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

// Open modal for editing personality type
function openEditPersonalityTypeModal(typeId) {
    const modal = document.getElementById('personalityTypeModal');
    const form = document.getElementById('personalityTypeForm');
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');

    // Set action URL for edit
    form.action = '/Admin/EditPersonalityType';

    // Update modal title and button text
    modalTitle.textContent = 'Chỉnh Sửa Loại Tính Cách';
    submitBtnText.textContent = 'Cập Nhật';

    // Show loading state
    form.reset();
    document.getElementById('typeId').value = typeId;
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';

    // Fetch personality type data
    fetch(`/Admin/GetPersonalityType/${typeId}`)
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.json();
        })
        .then(data => {
            console.log('Received data:', data); // Debug log

            // Populate form fields
            document.getElementById('typeId').value = data.typeId;
            document.getElementById('categoryId').value = data.categoryId;
            document.getElementById('typeCode').value = data.typeCode || '';
            document.getElementById('typeName').value = data.typeName || '';
            document.getElementById('typeNickname').value = data.typeNickname || '';
            document.getElementById('description').value = data.description || '';

            // Parse JSON arrays to text (mỗi dòng 1 item)
            if (data.strengths) {
                try {
                    const strengths = JSON.parse(data.strengths);
                    document.getElementById('strengthsText').value = Array.isArray(strengths) ? strengths.join('\n') : '';
                } catch {
                    document.getElementById('strengthsText').value = '';
                }
            }

            if (data.weaknesses) {
                try {
                    const weaknesses = JSON.parse(data.weaknesses);
                    document.getElementById('weaknessesText').value = Array.isArray(weaknesses) ? weaknesses.join('\n') : '';
                } catch {
                    document.getElementById('weaknessesText').value = '';
                }
            }

            if (data.careerPaths) {
                try {
                    const careers = JSON.parse(data.careerPaths);
                    document.getElementById('careerPathsText').value = Array.isArray(careers) ? careers.join('\n') : '';
                } catch {
                    document.getElementById('careerPathsText').value = '';
                }
            }

            if (data.famousPersons) {
                try {
                    const persons = JSON.parse(data.famousPersons);
                    document.getElementById('famousPersonsText').value = Array.isArray(persons) ? persons.join('\n') : '';
                } catch {
                    document.getElementById('famousPersonsText').value = '';
                }
            }

            document.getElementById('iconClass').value = data.iconClass || '';
            document.getElementById('imageUrl').value = data.imageUrl || '';

            // Set color
            const color = data.colorCode || '#667eea';
            document.getElementById('colorPicker').value = color;
            document.getElementById('colorCode').value = color;
            document.getElementById('colorPreview').style.background = color;
        })
        .catch(error => {
            console.error('Error fetching personality type:', error);
            alert('Không thể tải thông tin loại tính cách. Vui lòng thử lại.');
            closePersonalityTypeModal();
        });
}

// Close modal
function closePersonalityTypeModal() {
    const modal = document.getElementById('personalityTypeModal');
    modal.classList.remove('active');
    document.body.style.overflow = '';
}

// Update color code when color picker changes
function updateColorCode(color) {
    document.getElementById('colorCode').value = color;
    document.getElementById('colorPreview').style.background = color;
}

// Update color picker when color code input changes
function updateColorPicker(color) {
    if (/^#[0-9A-Fa-f]{6}$/.test(color)) {
        document.getElementById('colorPicker').value = color;
        document.getElementById('colorPreview').style.background = color;
    }
}

// Close modal when clicking outside
document.addEventListener('DOMContentLoaded', function() {
    const modal = document.getElementById('personalityTypeModal');
    if (modal) {
        modal.addEventListener('click', function(e) {
            if (e.target === modal) {
                closePersonalityTypeModal();
            }
        });
    }

    // Handle escape key
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape' && modal && modal.classList.contains('active')) {
            closePersonalityTypeModal();
        }
    });

    // Attach event listeners to edit buttons
    document.querySelectorAll('[data-edit-id]').forEach(button => {
        button.addEventListener('click', function() {
            const typeId = this.getAttribute('data-edit-id');
            openEditPersonalityTypeModal(typeId);
        });
    });
});

// Form validation
document.getElementById('personalityTypeForm')?.addEventListener('submit', function(e) {
    const typeCode = document.getElementById('typeCode').value.trim();
    const typeName = document.getElementById('typeName').value.trim();
    const categoryId = document.getElementById('categoryId').value;

    if (!categoryId) {
        e.preventDefault();
        alert('Vui lòng chọn danh mục!');
        return false;
    }

    if (!typeCode) {
        e.preventDefault();
        alert('Vui lòng nhập mã loại tính cách!');
        return false;
    }

    if (!typeName) {
        e.preventDefault();
        alert('Vui lòng nhập tên loại tính cách!');
        return false;
    }

    // Validate color code if provided
    const colorCode = document.getElementById('colorCode').value.trim();
    if (colorCode && !/^#[0-9A-Fa-f]{6}$/.test(colorCode)) {
        e.preventDefault();
        alert('Mã màu không hợp lệ! Format: #RRGGBB');
        return false;
    }

    return true;
});