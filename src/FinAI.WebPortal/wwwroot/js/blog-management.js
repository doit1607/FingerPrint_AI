// =====================================================
// BLOG MANAGEMENT JAVASCRIPT
// Quản lý blog posts với CKEditor
// =====================================================

// Modal elements
const modal = document.getElementById('blogPostModal');
const addPostBtn = document.getElementById('addPostBtn');
const closeModalBtn = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const blogPostForm = document.getElementById('blogPostForm');
const modalTitle = document.getElementById('modalTitle');
const postStatus = document.getElementById('postStatus');
const scheduleGroup = document.getElementById('scheduleGroup');

// CKEditor instance
let editorInstance = null;
let currentEditingPostId = null;

// =====================================================
// CKEDITOR INITIALIZATION
// =====================================================

/**
 * Kiểm tra CKEditor đã được load chưa
 */
function isCKEditorLoaded() {
    return typeof ClassicEditor !== 'undefined';
}

/**
 * Chờ CKEditor được load (với timeout)
 */
function waitForCKEditor(timeout = 5000) {
    return new Promise((resolve, reject) => {
        if (isCKEditorLoaded()) {
            resolve();
            return;
        }

        const startTime = Date.now();
        const interval = setInterval(() => {
            if (isCKEditorLoaded()) {
                clearInterval(interval);
                resolve();
            } else if (Date.now() - startTime > timeout) {
                clearInterval(interval);
                reject(new Error('CKEditor loading timeout'));
            }
        }, 100);
    });
}

/**
 * Khởi tạo CKEditor với fallback
 */
async function initCKEditor() {
    if (editorInstance) {
        return Promise.resolve(editorInstance);
    }

    // ✅ Kiểm tra CKEditor có sẵn không
    if (typeof ClassicEditor === 'undefined') {
        console.warn('⚠️ CKEditor not available, using plain textarea');
        showNotification('Editor nâng cao không khả dụng. Đang dùng textarea thông thường.', 'warning');
        return Promise.resolve(null);
    }

    try {
        const editor = await ClassicEditor.create(
            document.querySelector('#postContent'), 
            {
                toolbar: {
                    items: [
                        'heading',
                        '|',
                        'bold',
                        'italic',
                        'underline',
                        'strikethrough',
                        '|',
                        'fontSize',
                        'fontFamily',
                        'fontColor',
                        'fontBackgroundColor',
                        '|',
                        'alignment',
                        '|',
                        'numberedList',
                        'bulletedList',
                        '|',
                        'outdent',
                        'indent',
                        '|',
                        'link',
                        'imageUpload',
                        'blockQuote',
                        'insertTable',
                        'mediaEmbed',
                        '|',
                        'code',
                        'codeBlock',
                        'horizontalLine',
                        '|',
                        'undo',
                        'redo'
                    ]
                },
                language: 'vi',
                image: {
                    toolbar: [
                        'imageTextAlternative',
                        'imageStyle:inline',
                        'imageStyle:block',
                        'imageStyle:side',
                        'linkImage'
                    ],
                    // Cho phép paste ảnh và convert sang base64
                    upload: {
                        types: ['jpeg', 'png', 'gif', 'bmp', 'webp', 'svg+xml']
                    }
                },
                table: {
                    contentToolbar: [
                        'tableColumn',
                        'tableRow',
                        'mergeTableCells',
                        'tableCellProperties',
                        'tableProperties'
                    ]
                },
                heading: {
                    options: [
                        { model: 'paragraph', title: 'Paragraph', class: 'ck-heading_paragraph' },
                        { model: 'heading1', view: 'h1', title: 'Heading 1', class: 'ck-heading_heading1' },
                        { model: 'heading2', view: 'h2', title: 'Heading 2', class: 'ck-heading_heading2' },
                        { model: 'heading3', view: 'h3', title: 'Heading 3', class: 'ck-heading_heading3' }
                    ]
                },
                placeholder: 'Nhập nội dung bài viết ở đây... (Có thể paste ảnh trực tiếp)',
                link: {
                    decorators: {
                        openInNewTab: {
                            mode: 'manual',
                            label: 'Mở trong tab mới',
                            attributes: {
                                target: '_blank',
                                rel: 'noopener noreferrer'
                            }
                        }
                    }
                }
            },
            ( error ) => {
                console.error( error );
            }
        );
        
        // Thêm Base64 Upload Adapter để paste ảnh
        editor.plugins.get('FileRepository').createUploadAdapter = (loader) => {
            return new Base64UploadAdapter(loader);
        };
        
        editorInstance = editor;
        console.log('✅ CKEditor initialized successfully with image paste support');
        return editor;
        
    } catch (error) {
        console.error('❌ Error initializing CKEditor:', error);
        showNotification(
            'Không thể khởi tạo editor nâng cao. Đang dùng textarea thông thường.', 
            'warning'
        );
        return null;
    }
}

/**
 * Base64 Upload Adapter - Cho phép paste ảnh trực tiếp
 */
class Base64UploadAdapter {
    constructor(loader) {
        this.loader = loader;
    }

    upload() {
        return this.loader.file
            .then(file => new Promise((resolve, reject) => {
                const reader = new FileReader();

                reader.onload = function() {
                    resolve({ default: reader.result });
                };

                reader.onerror = function(error) {
                    reject(error);
                };

                reader.readAsDataURL(file);
            }));
    }

    abort() {
        // Không cần xử lý gì
    }
}

/**
 * Hủy CKEditor instance
 */
function destroyCKEditor() {
    if (editorInstance) {
        editorInstance.destroy()
            .then(() => {
                editorInstance = null;
                console.log('✅ CKEditor destroyed');
            })
            .catch(error => {
                console.error('❌ Error destroying CKEditor:', error);
            });
    }
}

/**
 * Lấy nội dung (có fallback)
 */
function getEditorContent() {
    if (editorInstance) {
        return editorInstance.getData();
    }
    // ✅ Fallback to textarea
    return document.getElementById('postContent').value || '';
}

/**
 * Set nội dung (có fallback)
 */
function setEditorContent(content) {
    if (editorInstance) {
        editorInstance.setData(content || '');
    } else {
        // ✅ Fallback to textarea
        document.getElementById('postContent').value = content || '';
    }
}

/**
 * Reset CKEditor
 */
function resetEditor() {
    if (editorInstance) {
        editorInstance.setData('');
    } else {
        document.getElementById('postContent').value = '';
    }
}

// =====================================================
// MODAL MANAGEMENT
// =====================================================


async function loadBlogPostCategories(selectedCategoryId = null) {
    try {
        const response = await fetch('/Admin/GetBlogPostCategories');
        const text = await response.text();
        const result = JSON.parse(text);

        if (result.success && result.data) {
            const categorySelect = document.getElementById('postCategory');
            if (categorySelect) {
                categorySelect.innerHTML = '<option value="">Chọn danh mục</option>';
                result.data.forEach(category => {
                    const option = document.createElement('option');
                    option.value = category.categoryId;
                    option.textContent = category.categoryName;
                    categorySelect.appendChild(option);
                });
                if (selectedCategoryId) {
                    categorySelect.value = selectedCategoryId;
                }
            }
        }
    } catch (error) {
        console.error('Error loading categories:', error);
    }
}

// Open modal for adding post
addPostBtn.addEventListener('click', () => {
    currentEditingPostId = null;
    modalTitle.textContent = 'Create New Blog Post';
    blogPostForm.reset();
    document.getElementById('postId').value = '';
    scheduleGroup.style.display = 'none';
    modal.classList.add('active');
    loadBlogPostCategories();
    // Initialize CKEditor if not already done
    if (!editorInstance) {
        initCKEditor();
    } else {
        resetEditor();
    }
});

// Close modal
closeModalBtn.addEventListener('click', () => {
    modal.classList.remove('active');
    resetEditor();
});

cancelBtn.addEventListener('click', () => {
    modal.classList.remove('active');
    resetEditor();
});

// Close modal on outside click - DISABLED to prevent accidental data loss
// modal.addEventListener('click', (e) => {
//     if (e.target === modal) {
//         modal.classList.remove('active');
//         resetEditor();
//     }
// });

// Show/hide schedule date based on status
postStatus.addEventListener('change', function() {
    if (this.value === 'Scheduled') {
        scheduleGroup.style.display = 'block';
    } else {
        scheduleGroup.style.display = 'none';
    }
});

// =====================================================
// CRUD OPERATIONS
// =====================================================

// Edit blog post
// Edit blog post
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        const postId = btn.dataset.id;
        currentEditingPostId = postId;

        try {
            const response = await fetch(`/Admin/GetBlogPost/${postId}`);
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);

            const result = await response.json();

            if (result.success && result.data) {
                const post = result.data;

                // 1. Điền các trường cơ bản
                modalTitle.textContent = 'Chỉnh Sửa Blog Post';
                document.getElementById('postId').value = post.postId;
                document.getElementById('postTitle').value = post.title || '';
                document.getElementById('postExcerpt').value = post.excerpt || '';
                document.getElementById('postCategory').value = post.categoryId || ''; // Sửa post.category thành post.categoryId
                document.getElementById('postStatus').value = post.status || 'Draft';
                document.getElementById('postFeaturedImage').value = post.featuredImageUrl || '';
                document.getElementById('postIsFeatured').checked = post.isFeatured || false;

                // --- ĐOẠN CODE BỔ SUNG ĐỂ SỬA LỖI ---

                // 2. Xử lý hiển thị ô chọn ngày (Scheduled)
                const scheduleGroup = document.getElementById('scheduleGroup');
                const scheduleInput = document.getElementById('scheduleDate');

                if (post.status === 'Scheduled') {
                    scheduleGroup.style.display = 'block';

                    if (post.publishedAt) {
                        const date = new Date(post.publishedAt);

                        const localDate = new Date(date.getTime() - (date.getTimezoneOffset() * 60000));

                        scheduleInput.value = localDate.toISOString().slice(0, 16);
                    }
                } else {
                    scheduleGroup.style.display = 'none';
                    scheduleInput.value = '';
                }


                await loadBlogPostCategories(post.categoryId);

                modal.classList.add('active');

                if (!editorInstance) {
                    initCKEditor().then(() => setEditorContent(post.content || ''));
                } else {
                    setEditorContent(post.content || '');
                }
            } else {
                showNotification(result.message || 'Không thể tải dữ liệu bài viết', 'error');
            }
        } catch (error) {
            console.error('Fetch Error:', error);
            showNotification('Lỗi khi tải dữ liệu', 'error');
        }
    });
});

// Save blog post (Create or Update)
blogPostForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const postId = document.getElementById('postId').value;
    const isEdit = postId !== '';
    
    const content = getEditorContent();
    
    // Validation
    if (!validateForm(content)) {
        return;
    }
    
    const data = {
        categoryId: document.getElementById('postCategory').value,
        title: document.getElementById('postTitle').value,
        excerpt: document.getElementById('postExcerpt').value,
        content: getEditorContent(),
        featuredImageUrl: document.getElementById('postFeaturedImage').value,
        readTime: null,
        status: document.getElementById('postStatus').value,
        isFeatured: document.getElementById('postIsFeatured').checked,
        publishedAt: null
    };
    
    if (data.status === 'Scheduled') {
        const scheduleDate = document.getElementById('scheduleDate').value;
        if (scheduleDate) {
            data.publishedAt = new Date(scheduleDate).toISOString();
        } else {
            showNotification('Vui lòng chọn ngày đăng bài!', 'error');
            return; 
        }
    }
    
    if (isEdit) {
        data.postId = postId;
    }
    
    const url = isEdit ? '/Admin/UpdateBlogPost' : '/Admin/CreateBlogPost';
    
    try {
        showLoading();
        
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
        showNotification('Failed to save blog post', 'error');
    } finally {
        hideLoading();
    }
});

// Delete blog post
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        if (confirm('⚠️ Bạn có chắc chắn muốn xóa blog post này?\n\nHành động này không thể hoàn tác!')) {
            const postId = btn.dataset.id;
            
            try {
                // ✅ SỬA URL
                const response = await fetch(`/Admin/DeleteBlogPost/${postId}`, {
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
                showNotification('Failed to delete blog post', 'error');
            }
        }
    });
});

// Toggle featured status
document.querySelectorAll('.btn-feature').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        const postId = btn.dataset.id;
        
        try {
            const response = await fetch('/Admin/ToggleFeatured', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(postId)
            });

            if (!response.ok) {
                throw new Error('Network response was not ok');
            }

            const result = await response.json();

            if (result.success) {
                showNotification(result.message, 'success');
                setTimeout(() => location.reload(), 1000);
            } else {
                showNotification(result.message, 'error');
            }
        } catch (error) {
            console.error('ToggleFeatured error:', error);
            showNotification('Failed to toggle featured status', 'error');
        }
    });
});

// Publish blog post
document.querySelectorAll('.btn-publish').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        if (confirm('📢 Publish this blog post now?')) {
            const postId = btn.dataset.id;
            
            try {
                const response = await fetch('/Admin/PublishBlogPost', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(postId)
                });

                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }

                const result = await response.json();

                if (result.success) {
                    showNotification(result.message, 'success');
                    setTimeout(() => location.reload(), 1000);
                } else {
                    showNotification(result.message, 'error');
                }
            } catch (error) {
                console.error('PublishBlogPost error:', error);
                showNotification('Failed to publish blog post', 'error');
            }
        }
    });
});

// =====================================================
// FILTER & SEARCH
// =====================================================

// Search functionality
const searchInput = document.getElementById('searchInput');
let searchTimeout;

if (searchInput) {
    searchInput.addEventListener('input', () => {
        clearTimeout(searchTimeout);
        searchTimeout = setTimeout(() => {
            applyFilters();
        }, 500);
    });
}

// Filter functionality
const categoryFilter = document.getElementById('categoryFilter');
const statusFilter = document.getElementById('statusFilter');
const sortBy = document.getElementById('sortBy');

if (categoryFilter) categoryFilter.addEventListener('change', applyFilters);
if (statusFilter) statusFilter.addEventListener('change', applyFilters);
if (sortBy) sortBy.addEventListener('change', applyFilters);

function applyFilters() {
    const searchTerm = searchInput?.value || '';
    const category = categoryFilter?.value || '';
    const status = statusFilter?.value || '';
    const sort = sortBy?.value || '';
    
    const url = new URL(window.location.href);
    url.searchParams.set('searchTerm', searchTerm);
    url.searchParams.set('categoryFilter', category);
    url.searchParams.set('statusFilter', status);
    url.searchParams.set('sortBy', sort);
    url.searchParams.set('page', '1');
    
    window.location.href = url.toString();
}

// =====================================================
// VALIDATION & HELPERS
// =====================================================

/**
 * Validate form
 */
function validateForm(content) {
    const title = document.getElementById('postTitle').value.trim();
    const excerpt = document.getElementById('postExcerpt').value.trim();
    
    if (!title || title.length < 10) {
        showNotification('⚠️ Tiêu đề phải có ít nhất 10 ký tự', 'error');
        document.getElementById('postTitle').focus();
        return false;
    }
    
    if (!excerpt || excerpt.length < 20) {
        showNotification('⚠️ Mô tả ngắn phải có ít nhất 20 ký tự', 'error');
        document.getElementById('postExcerpt').focus();
        return false;
    }
    
    if (!content || content.trim().length < 100) {
        showNotification('⚠️ Nội dung bài viết phải có ít nhất 100 ký tự', 'error');
        return false;
    }
    
    return true;
}

/**
 * Show loading state
 */
function showLoading() {
    const saveBtn = document.getElementById('saveBtn');
    if (saveBtn) {
        saveBtn.disabled = true;
        saveBtn.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';
    }
}

/**
 * Hide loading state
 */
function hideLoading() {
    const saveBtn = document.getElementById('saveBtn');
    if (saveBtn) {
        saveBtn.disabled = false;
        saveBtn.innerHTML = '<i class="bi bi-check-circle"></i> Lưu bài viết';
    }
}

/**
 * Show notification (toast notification)
 */
function showNotification(message, type = 'info') {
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

// =====================================================
// INITIALIZATION
// =====================================================

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    console.log('✅ Blog management page loaded');
    
    // Pre-initialize CKEditor if modal is open
    if (modal && modal.classList.contains('active')) {
        initCKEditor();
    }
});

// Cleanup on page unload
window.addEventListener('beforeunload', function() {
    destroyCKEditor();
});


window.showNotification = showNotification;

// =====================================================
// BLOG CATEGORY MANAGEMENT
// =====================================================

const categoryModal = document.getElementById('categoryManagementModal');
const manageCategoriesBtn = document.getElementById('manageCategoriesBtn');
const categoryForm = document.getElementById('categoryForm');
const categoryNameInput = document.getElementById('categoryName');
const categorySlugInput = document.getElementById('categorySlug');

// Open category management modal
if (manageCategoriesBtn) {
    manageCategoriesBtn.addEventListener('click', () => {
        openCategoryManagementModal();
    });
}

/**
 * Open category management modal
 */
function openCategoryManagementModal() {
    if (categoryModal) {
        categoryModal.classList.add('active');
        loadCategories();
        resetCategoryForm();
    }
}

/**
 * Close category management modal
 */
function closeCategoryManagementModal() {
    if (categoryModal) {
        categoryModal.classList.remove('active');
        resetCategoryForm();
    }
}

/**
 * Load all categories
 */
async function loadCategories() {
    try {
        const response = await fetch('/Admin/GetBlogCategories');
        const result = await response.json();

        if (result.success && result.data) {
            renderCategoriesTable(result.data);
        } else {
            document.getElementById('categoriesTableBody').innerHTML = 
                '<tr><td colspan="7" class="text-center">Failed to load categories</td></tr>';
        }
    } catch (error) {
        console.error('Error loading categories:', error);
        document.getElementById('categoriesTableBody').innerHTML = 
            '<tr><td colspan="7" class="text-center">Error loading categories</td></tr>';
    }
}

/**
 * Render categories table
 */
function renderCategoriesTable(categories) {
    const tbody = document.getElementById('categoriesTableBody');
    
    if (!categories || categories.length === 0) {
        tbody.innerHTML = '<tr><td colspan="7" class="text-center">No categories found</td></tr>';
        return;
    }

    tbody.innerHTML = categories.map((cat, index) => `
        <tr>
            <td>${index + 1}</td>
            <td><strong>${cat.categoryName}</strong></td>
            <td><code>${cat.categorySlug}</code></td>
            <td>${cat.postCount || 0}</td>
            <td>${cat.displayOrder}</td>
            <td>
                ${cat.isActive 
                    ? '<span class="badge badge-success">Active</span>' 
                    : '<span class="badge badge-secondary">Inactive</span>'}
            </td>
            <td>
                <div class="btn-group">
                    <button class="btn-sm btn-primary" onclick="editCategory('${cat.categoryId}')">
                        <i class="bi bi-pencil"></i> Edit
                    </button>
                    <button class="btn-sm btn-danger" onclick="deleteCategory('${cat.categoryId}', ${cat.postCount})">
                        <i class="bi bi-trash"></i> Delete
                    </button>
                </div>
            </td>
        </tr>
    `).join('');
}

/**
 * Reset category form
 */
function resetCategoryForm() {
    if (categoryForm) {
        categoryForm.reset();
        document.getElementById('categoryId').value = '';
        document.getElementById('categorySlug').value = '';
        document.getElementById('categoryFormTitle').textContent = 'Add New Category';
        document.getElementById('categorySubmitText').textContent = 'Add Category';
        document.getElementById('categoryIsActive').checked = true;
        document.getElementById('categoryDisplayOrder').value = '0';
    }
}

/**
 * Auto-generate slug from category name
 */
if (categoryNameInput) {
    categoryNameInput.addEventListener('input', function() {
        const name = this.value.trim();
        const slug = name
            .toLowerCase()
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '') // Remove diacritics
            .replace(/đ/g, 'd')
            .replace(/[^a-z0-9\s-]/g, '')
            .replace(/\s+/g, '-')
            .replace(/-+/g, '-')
            .replace(/^-|-$/g, '');
        
        categorySlugInput.value = slug;
    });
}

/**
 * Edit category
 */
async function editCategory(categoryId) {
    try {
        const response = await fetch('/Admin/GetBlogCategories');
        const result = await response.json();

        if (result.success && result.data) {
            const category = result.data.find(c => c.categoryId === categoryId);
            
            if (category) {
                document.getElementById('categoryId').value = category.categoryId;
                document.getElementById('categoryName').value = category.categoryName;
                document.getElementById('categorySlug').value = category.categorySlug;
                document.getElementById('categoryDescription').value = category.description || '';
                document.getElementById('categoryDisplayOrder').value = category.displayOrder;
                document.getElementById('categoryIsActive').checked = category.isActive;
                
                document.getElementById('categoryFormTitle').textContent = 'Edit Category';
                document.getElementById('categorySubmitText').textContent = 'Update Category';
                
                // Scroll to form
                document.querySelector('.form-section').scrollTop = 0;
            }
        }
    } catch (error) {
        console.error('Error loading category:', error);
        showNotification('Failed to load category data', 'error');
    }
}

/**
 * Delete category
 */
async function deleteCategory(categoryId, postCount) {
    if (postCount > 0) {
        showNotification(`Cannot delete category with ${postCount} existing posts`, 'error');
        return;
    }

    if (!confirm('⚠️ Are you sure you want to delete this category?\n\nThis action cannot be undone!')) {
        return;
    }

    try {
        const response = await fetch(`/Admin/DeleteBlogCategory/${categoryId}`, {
            method: 'POST'
        });

        const result = await response.json();

        if (result.success) {
            showNotification(result.message, 'success');
            loadCategories();
        } else {
            showNotification(result.message, 'error');
        }
    } catch (error) {
        console.error('Error deleting category:', error);
        showNotification('Failed to delete category', 'error');
    }
}

/**
 * Submit category form (Create or Update)
 */
if (categoryForm) {
    categoryForm.addEventListener('submit', async (e) => {
        e.preventDefault();

        const categoryId = document.getElementById('categoryId').value;
        const isEdit = categoryId !== '';

        const data = {
            categoryId: categoryId || '00000000-0000-0000-0000-000000000000',
            categoryName: document.getElementById('categoryName').value.trim(),
            categorySlug: document.getElementById('categorySlug').value.trim(),
            description: document.getElementById('categoryDescription').value.trim(),
            displayOrder: parseInt(document.getElementById('categoryDisplayOrder').value) || 0,
            isActive: document.getElementById('categoryIsActive').checked
        };

        // Validation
        if (!data.categoryName || data.categoryName.length < 2) {
            showNotification('Category name must be at least 2 characters', 'error');
            return;
        }

        if (!data.categorySlug || data.categorySlug.length < 2) {
            showNotification('Category slug must be at least 2 characters', 'error');
            return;
        }

        const url = isEdit ? '/Admin/UpdateBlogCategory' : '/Admin/CreateBlogCategory';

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
                showNotification(result.message, 'success');
                resetCategoryForm();
                loadCategories();
            } else {
                showNotification(result.message, 'error');
            }
        } catch (error) {
            console.error('Error saving category:', error);
            showNotification('Failed to save category', 'error');
        }
    });
}

// Make functions globally accessible
window.openCategoryManagementModal = openCategoryManagementModal;
window.closeCategoryManagementModal = closeCategoryManagementModal;
window.editCategory = editCategory;
window.deleteCategory = deleteCategory;
window.resetCategoryForm = resetCategoryForm;
