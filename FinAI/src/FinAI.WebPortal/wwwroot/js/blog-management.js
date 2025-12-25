// Blog Management JavaScript

// Modal functionality
const modal = document.getElementById('blogPostModal');
const addPostBtn = document.getElementById('addPostBtn');
const closeModal = document.getElementById('closeModal');
const cancelBtn = document.getElementById('cancelBtn');
const blogPostForm = document.getElementById('blogPostForm');
const modalTitle = document.getElementById('modalTitle');
const postStatus = document.getElementById('postStatus');
const scheduleGroup = document.getElementById('scheduleGroup');

// TinyMCE initialization
let editorInstance = null;

function initTinyMCE() {
    if (typeof tinymce !== 'undefined') {
        tinymce.init({
            selector: '.tinymce-editor',
            height: 400,
            menubar: false,
            plugins: [
                'advlist', 'autolink', 'lists', 'link', 'image', 'charmap', 'preview',
                'anchor', 'searchreplace', 'visualblocks', 'code', 'fullscreen',
                'insertdatetime', 'media', 'table', 'code', 'help', 'wordcount'
            ],
            toolbar: 'undo redo | blocks | bold italic forecolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | removeformat | help',
            content_style: 'body { font-family:Helvetica,Arial,sans-serif; font-size:14px }',
            setup: function(editor) {
                editorInstance = editor;
            }
        });
    }
}

// Open modal for adding post
addPostBtn.addEventListener('click', () => {
    modalTitle.textContent = 'Create New Blog Post';
    blogPostForm.reset();
    document.getElementById('postId').value = '';
    scheduleGroup.style.display = 'none';
    modal.classList.add('active');
    
    // Initialize TinyMCE if not already done
    if (!editorInstance) {
        initTinyMCE();
    } else {
        editorInstance.setContent('');
    }
});

// Close modal
closeModal.addEventListener('click', () => {
    modal.classList.remove('active');
    if (editorInstance) {
        editorInstance.setContent('');
    }
});

cancelBtn.addEventListener('click', () => {
    modal.classList.remove('active');
    if (editorInstance) {
        editorInstance.setContent('');
    }
});

// Close modal on outside click
modal.addEventListener('click', (e) => {
    if (e.target === modal) {
        modal.classList.remove('active');
        if (editorInstance) {
            editorInstance.setContent('');
        }
    }
});

// Show/hide schedule date based on status
postStatus.addEventListener('change', function() {
    if (this.value === 'Scheduled') {
        scheduleGroup.style.display = 'block';
    } else {
        scheduleGroup.style.display = 'none';
    }
});

// Edit blog post
document.querySelectorAll('.btn-edit').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        const postId = btn.dataset.id;
        
        try {
            const response = await fetch(`/Admin/GetBlogPost?id=${postId}`);
            const result = await response.json();
            
            if (result.success) {
                const post = result.data;
                modalTitle.textContent = 'Edit Blog Post';
                document.getElementById('postId').value = post.id;
                document.getElementById('postTitle').value = post.title;
                document.getElementById('postExcerpt').value = post.excerpt;
                document.getElementById('postCategory').value = post.category;
                document.getElementById('postStatus').value = post.status;
                document.getElementById('postFeaturedImage').value = post.featuredImage;
                document.getElementById('postTags').value = post.tags.join(', ');
                document.getElementById('postIsFeatured').checked = post.isFeatured;
                
                if (post.status === 'Scheduled' && post.publishedAt) {
                    scheduleGroup.style.display = 'block';
                    const date = new Date(post.publishedAt);
                    document.getElementById('scheduleDate').value = date.toISOString().slice(0, 16);
                }
                
                if (editorInstance) {
                    editorInstance.setContent(post.content);
                } else {
                    document.getElementById('postContent').value = post.content;
                }
                
                modal.classList.add('active');
            } else {
                showNotification('Error loading post data', 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Failed to load post data', 'error');
        }
    });
});

// Save blog post (Create or Update)
blogPostForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const postId = document.getElementById('postId').value;
    const isEdit = postId !== '';
    
    const tagsText = document.getElementById('postTags').value;
    const tags = tagsText.split(',').map(tag => tag.trim()).filter(tag => tag !== '');
    
    const content = editorInstance ? editorInstance.getContent() : document.getElementById('postContent').value;
    
    const data = {
        title: document.getElementById('postTitle').value,
        excerpt: document.getElementById('postExcerpt').value,
        content: content,
        featuredImage: document.getElementById('postFeaturedImage').value,
        category: document.getElementById('postCategory').value,
        status: document.getElementById('postStatus').value,
        tags: tags,
        isFeatured: document.getElementById('postIsFeatured').checked,
        schedulePublishDate: null
    };
    
    if (data.status === 'Scheduled') {
        const scheduleDate = document.getElementById('scheduleDate').value;
        if (scheduleDate) {
            data.schedulePublishDate = new Date(scheduleDate).toISOString();
        }
    }
    
    if (isEdit) {
        data.id = parseInt(postId);
    }
    
    const url = isEdit ? '/Admin/UpdateBlogPost' : '/Admin/CreateBlogPost';
    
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
        showNotification('Failed to save blog post', 'error');
    }
});

// Delete blog post
document.querySelectorAll('.btn-delete').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        if (confirm('Are you sure you want to delete this blog post? This action cannot be undone.')) {
            const postId = btn.dataset.id;
            
            try {
                const response = await fetch(`/Admin/DeleteBlogPost?id=${postId}`, {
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
            const response = await fetch(`/Admin/ToggleFeatured?id=${postId}`, {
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
            showNotification('Failed to toggle featured status', 'error');
        }
    });
});

// Publish blog post
document.querySelectorAll('.btn-publish').forEach(btn => {
    btn.addEventListener('click', async (e) => {
        e.stopPropagation();
        if (confirm('Publish this blog post now?')) {
            const postId = btn.dataset.id;
            
            try {
                const response = await fetch(`/Admin/PublishBlogPost?id=${postId}`, {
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
                showNotification('Failed to publish blog post', 'error');
            }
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
const categoryFilter = document.getElementById('categoryFilter');
const statusFilter = document.getElementById('statusFilter');
const sortBy = document.getElementById('sortBy');

categoryFilter.addEventListener('change', applyFilters);
statusFilter.addEventListener('change', applyFilters);
sortBy.addEventListener('change', applyFilters);

function applyFilters() {
    const searchTerm = searchInput.value;
    const category = categoryFilter.value;
    const status = statusFilter.value;
    const sort = sortBy.value;
    
    const url = new URL(window.location.href);
    url.searchParams.set('searchTerm', searchTerm);
    url.searchParams.set('categoryFilter', category);
    url.searchParams.set('statusFilter', status);
    url.searchParams.set('sortBy', sort);
    url.searchParams.set('page', '1');
    
    window.location.href = url.toString();
}

// Notification helper
function showNotification(message, type = 'info') {
    alert(message); // Simple alert for now - can be replaced with toast library
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    console.log('Blog management page loaded');
});