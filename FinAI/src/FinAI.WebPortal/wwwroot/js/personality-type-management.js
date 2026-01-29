// Personality Type Management JavaScript

function jsonArrayToText(jsonString) {
    if (!jsonString) return '';
    try {
        const arr = JSON.parse(jsonString);
        return Array.isArray(arr) ? arr.join('\n') : jsonString;
    } catch (e) {
        return jsonString;
    }
}

// Open modal for adding new personality type
function openAddPersonalityTypeModal() {
    const modal = document.getElementById('personalityTypeModal');
    const form = document.getElementById('personalityTypeForm');

    form.reset(); // Xóa trắng các ô nhập
    document.getElementById('typeId').value = '0'; // ID = 0 báo hiệu là Tạo mới

    // Reset các trường Textarea cụ thể (cho chắc chắn)
    document.getElementById('developmentAdvice').value = '';
    document.getElementById('traitsJson').value = '';

    form.action = '/Admin/CreatePersonalityType';
    document.getElementById('modalTitle').textContent = 'Thêm Loại Tính Cách Mới';
    document.getElementById('submitBtnText').textContent = 'Thêm Mới';

    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

// Open modal for editing personality type
function openEditPersonalityTypeModal(typeId) {
    const modal = document.getElementById('personalityTypeModal');
    const form = document.getElementById('personalityTypeForm');
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');

    // Reset form & UI
    form.reset();
    document.getElementById('typeId').value = typeId;
    form.action = '/Admin/EditPersonalityType'; // Set action về Edit
    modalTitle.textContent = 'Chỉnh Sửa Loại Tính Cách';
    submitBtnText.textContent = 'Cập Nhật';

    // Hiển thị modal và loading (nếu cần)
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';

    // Gọi API lấy dữ liệu chi tiết
    fetch(`/Admin/GetPersonalityType/${typeId}`)
        .then(response => response.json())
        .then(res => {
            if (res.success) {
                const data = res.data;

                // --- A. MAP CÁC TRƯỜNG CƠ BẢN ---
                document.getElementById('categoryId').value = data.categoryId;
                document.getElementById('typeCode').value = data.typeCode;
                document.getElementById('typeName').value = data.typeName;
                document.getElementById('typeNickname').value = data.typeNickname || '';
                document.getElementById('description').value = data.description || '';
                if (document.getElementById('imageUrl')) {
                    document.getElementById('imageUrl').value = data.imageUrl || '';
                }

                // --- B. MAP CÁC TRƯỜNG DANH SÁCH (JSON Array -> Text lines) ---
                // Sử dụng hàm helper jsonArrayToText để chuyển ["A", "B"] thành "A\nB"
                document.getElementById('strengthsText').value = jsonArrayToText(data.strengths);
                document.getElementById('weaknessesText').value = jsonArrayToText(data.weaknesses);
                document.getElementById('careerPathsText').value = jsonArrayToText(data.careerPaths);
                document.getElementById('famousPersonsText').value = jsonArrayToText(data.famousPersons);

                // --- C. MAP 2 TRƯỜNG MỚI (QUAN TRỌNG) ---

                // 1. DevelopmentAdvice: Lưu dạng mảng -> Cần chuyển thành text xuống dòng
                // ID trong HTML là 'developmentAdviceText'
                document.getElementById('developmentAdvice').value = jsonArrayToText(data.developmentAdvice);

                // 2. TraitsJson: Lưu dạng JSON thô -> Hiện nguyên văn
                // ID trong HTML là 'traitsJson'
                document.getElementById('traitsJson').value = data.traitsJson || '';

            } else {
                alert('Không tìm thấy dữ liệu: ' + res.message);
                closePersonalityTypeModal();
            }
        })
        .catch(error => {
            console.error('Lỗi:', error);
            alert('Có lỗi xảy ra khi tải dữ liệu.');
            closePersonalityTypeModal();
        });
}

// Close modal
function closePersonalityTypeModal() {
    const modal = document.getElementById('personalityTypeModal');
    modal.classList.remove('active');
    document.body.style.overflow = '';
}

// Close modal when clicking outside
document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('personalityTypeModal');
    if (modal) {
        modal.addEventListener('click', function (e) {
            if (e.target === modal) {
                closePersonalityTypeModal();
            }
        });
    }

    // Handle escape key
    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && modal && modal.classList.contains('active')) {
            closePersonalityTypeModal();
        }
    });

    // Attach event listeners to edit buttons
    document.querySelectorAll('[data-edit-id]').forEach(button => {
        button.addEventListener('click', function () {
            const typeId = this.getAttribute('data-edit-id');
            openEditPersonalityTypeModal(typeId);
        });
    });
});

// Form validation
document.getElementById('personalityTypeForm')?.addEventListener('submit', function (e) {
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

    return true;
});