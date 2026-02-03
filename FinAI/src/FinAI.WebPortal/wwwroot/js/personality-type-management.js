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

window.checkCategoryType = function() {
    console.log('🔍 checkCategoryType called');
    
    const categorySelect = document.getElementById('categoryId');
    if (!categorySelect) {
        console.error('❌ categorySelect not found');
        return;
    }
    
    const selectedOption = categorySelect.options[categorySelect.selectedIndex];
    const categoryCode = selectedOption ? selectedOption.getAttribute('data-code') : '';
    const categoryName = selectedOption ? selectedOption.text : '';
    
    console.log('📋 Category:', categoryName, '| Code:', categoryCode);
    
    // Get sections
    const careerSection = document.getElementById('careerSection');
    const famousPersonsText = document.getElementById('famousPersonsText');
    const famousPersonsGroup = famousPersonsText ? famousPersonsText.parentElement.parentElement : null;
    
    console.log('🔎 Elements found:');
    console.log('  - careerSection:', !!careerSection);
    console.log('  - famousPersonsText:', !!famousPersonsText);
    console.log('  - famousPersonsGroup:', !!famousPersonsGroup);
    
    // Reset visibility
    if (careerSection) careerSection.style.display = '';
    if (famousPersonsGroup) famousPersonsGroup.style.display = '';
    
    // Detect test type
    const codeUpper = (categoryCode || '').toUpperCase();
    const nameUpper = (categoryName || '').toUpperCase();
    
    let testType = 'OTHER';
    if (codeUpper === 'VARK' || nameUpper.includes('VARK')) {
        testType = 'VARK';
    } else if (codeUpper === 'MBTI' || nameUpper.includes('MBTI')) {
        testType = 'MBTI';
    } else if (codeUpper === 'HOLLAND' || codeUpper === 'CAREER' || nameUpper.includes('HOLLAND')) {
        testType = 'HOLLAND';
    }
    
    console.log('✅ Test type detected:', testType);
    
    // Apply rules
    if (testType === 'VARK') {
        if (careerSection) {
            careerSection.style.display = 'none';
            console.log('✅ Hidden career section for VARK');
        }
        updateLabel('strengthsText', 'Cách học hiệu quả');
        updateLabel('weaknessesText', 'Lưu ý khi học');
        updateLabel('developmentAdvice', 'Công cụ gợi ý');
        updateLabel('learningTip', 'Mẹo học tập');
    } else if (testType === 'MBTI') {
        console.log('✅ Show all for MBTI');
        updateLabel('strengthsText', 'Điểm mạnh');
        updateLabel('weaknessesText', 'Điểm yếu');
        updateLabel('careerPathsText', 'Nghề nghiệp phù hợp');
        updateLabel('famousPersonsText', 'Người nổi tiếng');
        updateLabel('developmentAdvice', 'Lời khuyên phát triển');
        updateLabel('learningTip', 'Mẹo phát triển bản thân');
    } else if (testType === 'HOLLAND') {
        console.log('🎯 HOLLAND - Hiding famous persons');
        if (famousPersonsGroup) {
            famousPersonsGroup.style.display = 'none';
            console.log('✅ Set display = none');
            console.log('   Current display:', famousPersonsGroup.style.display);
        } else {
            console.error('❌ famousPersonsGroup is NULL!');
        }
        updateLabel('strengthsText', 'Điểm mạnh');
        updateLabel('weaknessesText', 'Điểm cần cải thiện');
        updateLabel('careerPathsText', 'Nghề nghiệp phù hợp');
        updateLabel('developmentAdvice', 'Lời khuyên phát triển sự nghiệp');
        updateLabel('learningTip', 'Môi trường làm việc phù hợp');
    }
    
    console.log('✅ checkCategoryType completed');
};

// Helper function to update label text
function updateLabel(inputId, newText) {
    const input = document.getElementById(inputId);
    if (!input) return;
    
    const label = input.closest('.form-group')?.querySelector('label');
    if (label) {
        const icon = label.querySelector('i');
        const iconHtml = icon ? icon.outerHTML : '';
        label.innerHTML = `${iconHtml} ${newText}`;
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
    const categorySelect = document.getElementById('categoryId');
    
    console.log('🚀 DOMContentLoaded - personality-type-management.js loaded');
    console.log('categorySelect found:', !!categorySelect);
    
    // Add event listener for category change
    if (categorySelect) {
        categorySelect.addEventListener('change', function() {
            console.log('📢 Category changed - calling checkCategoryType');
            
            // Inline implementation to avoid caching issues
            const selectedOption = categorySelect.options[categorySelect.selectedIndex];
            const categoryCode = selectedOption ? selectedOption.getAttribute('data-code') : '';
            const categoryName = selectedOption ? selectedOption.text : '';
            
            console.log('Category:', categoryName, 'Code:', categoryCode);
            
            const careerSection = document.getElementById('careerSection');
            const famousPersonsText = document.getElementById('famousPersonsText');
            const famousPersonsGroup = famousPersonsText ? famousPersonsText.closest('.form-group') : null;
            
            console.log('Elements:', {
                careerSection: !!careerSection,
                famousPersonsText: !!famousPersonsText,
                famousPersonsGroup: !!famousPersonsGroup
            });
            
            // Reset
            if (careerSection) careerSection.style.display = '';
            if (famousPersonsGroup) famousPersonsGroup.style.display = '';
            
            // Detect type
            const codeUpper = (categoryCode || '').toUpperCase();
            const nameUpper = (categoryName || '').toUpperCase();
            
            if (codeUpper === 'VARK' || nameUpper.includes('VARK')) {
                console.log('Type: VARK - hiding career section');
                if (careerSection) careerSection.style.display = 'none';
            } else if (codeUpper === 'HOLLAND' || codeUpper === 'CAREER' || nameUpper.includes('HOLLAND')) {
                console.log('Type: HOLLAND - hiding famous persons');
                if (famousPersonsGroup) {
                    famousPersonsGroup.style.display = 'none';
                    console.log('Famous persons hidden!');
                }
            } else {
                console.log('Type: OTHER/MBTI - show all');
            }
        });
        console.log('✅ Event listener attached to categorySelect');
    } else {
        console.error('❌ categorySelect not found in DOM');
    }
    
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