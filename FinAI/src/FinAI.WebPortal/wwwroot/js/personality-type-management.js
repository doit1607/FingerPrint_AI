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
// Hàm mở modal Thêm Mới
function openAddPersonalityTypeModal() {
    const modal = document.getElementById('personalityTypeModal');
    const form = document.getElementById('personalityTypeForm');
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');

    // 1. Reset dữ liệu form về rỗng
    form.reset();

    // 2. Reset các biến trạng thái
    document.getElementById('typeId').value = "0"; // ID = 0 là thêm mới
    form.action = '/Admin/CreatePersonalityType'; // (Tuỳ chọn) Set action nếu cần
    modalTitle.textContent = 'Thêm Loại Tính Cách Mới';
    submitBtnText.textContent = 'Thêm Mới';

    if (typeof window.checkCategoryType === 'function') {
        window.checkCategoryType();
    } else {
        // Fallback thủ công nếu hàm chưa load kịp
        const careerSection = document.getElementById('careerSection');
        if (careerSection) careerSection.style.display = 'block';
    }

    // 4. Hiển thị modal
    modal.classList.add('active');
    document.body.style.overflow = 'hidden';
}

// Open modal for editing personality type
function openEditPersonalityTypeModal(typeId) {
    const modal = document.getElementById('personalityTypeModal');
    const form = document.getElementById('personalityTypeForm');
    const modalTitle = document.getElementById('modalTitle');
    const submitBtnText = document.getElementById('submitBtnText');

    form.reset();
    document.getElementById('typeId').value = typeId;
    form.action = `/Admin/EditPersonalityType/${typeId}`;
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

                // 1. Điền Category ID trước
                document.getElementById('categoryId').value = data.categoryId;

                // ✅ THÊM ĐOẠN NÀY: Kích hoạt kiểm tra ẩn/hiện ngay lập tức
                if (typeof window.checkCategoryType === 'function') {
                    window.checkCategoryType();
                }

                // 2. Điền các trường còn lại
                document.getElementById('typeCode').value = data.typeCode;
                document.getElementById('typeName').value = data.typeName;
                document.getElementById('typeNickname').value = data.typeNickname || '';
                document.getElementById('description').value = data.description || '';
                document.getElementById('strengthsText').value = jsonArrayToText(data.strengths);
                document.getElementById('weaknessesText').value = jsonArrayToText(data.weaknesses);
                document.getElementById('careerPathsText').value = jsonArrayToText(data.careerPaths);
                document.getElementById('famousPersonsText').value = jsonArrayToText(data.famousPersons);
                document.getElementById('learningTip').value = jsonArrayToText(data.learningTip);
                document.getElementById('developmentAdvice').value = jsonArrayToText(data.developmentAdvice);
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

// Close modal when clicking outside - DISABLED to prevent accidental data loss
document.addEventListener('DOMContentLoaded', function () {
    const modal = document.getElementById('personalityTypeModal');
    // if (modal) {
    //     modal.addEventListener('click', function (e) {
    //         if (e.target === modal) {
    //             closePersonalityTypeModal();
    //         }
    //     });
    // }

    // Handle escape key
    if (modal) {
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && modal.classList.contains('active')) {
                closePersonalityTypeModal();
            }
        });
    }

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