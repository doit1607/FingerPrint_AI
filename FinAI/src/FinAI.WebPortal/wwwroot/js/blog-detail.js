// ===== COMMENT FUNCTIONS =====

// Main comment form submission
document.getElementById('mainCommentForm')?.addEventListener('submit', async function(e) {
    e.preventDefault();
    
    const content = document.getElementById('mainCommentInput').value.trim();
    if (!content) {
        alert('Vui lòng nhập nội dung bình luận!');
        return;
    }

    try {
        // TODO: Call API to post comment
        const response = await fetch('/api/comments', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                blogPostId: getBlogPostId(),
                content: content
            })
        });

        if (response.ok) {
            // Reload comments
            location.reload();
        }
    } catch (error) {
        console.error('Error posting comment:', error);
        alert('Có lỗi xảy ra. Vui lòng thử lại!');
    }
});

// Show reply form
function showReplyForm(commentId) {
    const replyForm = document.getElementById(`replyForm-${commentId}`);
    if (replyForm) {
        replyForm.style.display = 'flex';
        replyForm.querySelector('textarea')?.focus();
    }
}

// Hide reply form
function hideReplyForm(commentId) {
    const replyForm = document.getElementById(`replyForm-${commentId}`);
    if (replyForm) {
        replyForm.style.display = 'none';
        replyForm.querySelector('textarea').value = '';
    }
}

// Submit reply
async function submitReply(event, parentCommentId) {
    event.preventDefault();
    
    const form = event.target;
    const content = form.querySelector('textarea').value.trim();
    
    if (!content) {
        alert('Vui lòng nhập nội dung trả lời!');
        return;
    }

    try {
        // TODO: Call API to post reply
        const response = await fetch('/api/comments', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                blogPostId: getBlogPostId(),
                content: content,
                parentCommentId: parentCommentId
            })
        });

        if (response.ok) {
            location.reload();
        }
    } catch (error) {
        console.error('Error posting reply:', error);
        alert('Có lỗi xảy ra. Vui lòng thử lại!');
    }
}

// Toggle comment menu
function toggleCommentMenu(commentId) {
    const menu = document.getElementById(`menu-${commentId}`);
    
    // Close all other menus
    document.querySelectorAll('.menu-dropdown').forEach(m => {
        if (m.id !== `menu-${commentId}`) {
            m.classList.remove('active');
        }
    });
    
    if (menu) {
        menu.classList.toggle('active');
    }
}

// Close menus when clicking outside
document.addEventListener('click', function(e) {
    if (!e.target.closest('.comment-menu')) {
        document.querySelectorAll('.menu-dropdown').forEach(menu => {
            menu.classList.remove('active');
        });
    }
});

// Edit comment
function editComment(commentId) {
    alert(`Chức năng sửa bình luận ${commentId} đang được phát triển`);
    // TODO: Implement edit functionality
}

// Delete comment
async function deleteComment(commentId) {
    if (!confirm('Bạn có chắc chắn muốn xóa bình luận này?')) {
        return;
    }

    try {
        const response = await fetch(`/api/comments/${commentId}`, {
            method: 'DELETE'
        });

        if (response.ok) {
            // Remove comment from DOM
            const commentElement = document.querySelector(`[data-comment-id="${commentId}"]`);
            if (commentElement) {
                commentElement.remove();
            }
        }
    } catch (error) {
        console.error('Error deleting comment:', error);
        alert('Có lỗi xảy ra. Vui lòng thử lại!');
    }
}

// Like comment
async function likeComment(commentId) {
    try {
        const response = await fetch(`/api/comments/${commentId}/like`, {
            method: 'POST'
        });

        if (response.ok) {
            const result = await response.json();
            
            // Update like count
            const likeBtn = document.querySelector(`[onclick="likeComment(${commentId})"]`);
            if (likeBtn) {
                const likeCount = likeBtn.querySelector('.like-count');
                if (likeCount) {
                    likeCount.textContent = result.likes;
                }
                likeBtn.classList.toggle('liked');
            }
        }
    } catch (error) {
        console.error('Error liking comment:', error);
    }
}

// Load more comments
async function loadMoreComments() {
    alert('Chức năng tải thêm bình luận đang được phát triển');
    // TODO: Implement pagination
}

// Sort comments
document.querySelectorAll('.sort-btn').forEach(btn => {
    btn.addEventListener('click', function() {
        // Remove active class from all buttons
        document.querySelectorAll('.sort-btn').forEach(b => b.classList.remove('active'));
        
        // Add active class to clicked button
        this.classList.add('active');
        
        const sortBy = this.dataset.sort;
        sortComments(sortBy);
    });
});

function sortComments(sortBy) {
    // TODO: Implement sorting logic
    console.log('Sort by:', sortBy);
}

// Helper function to get blog post ID
function getBlogPostId() {
    // Extract from URL or data attribute
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get('id') || 1;
}

// ===== EXISTING FUNCTIONS =====

// Smooth scroll to sections
document.querySelectorAll('.article-content a[href^="#"], .sidebar-toc a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// Copy link function
function copyLink() {
    const url = window.location.href;
    navigator.clipboard.writeText(url).then(() => {
        alert('✅ Đã sao chép link bài viết!');
    }).catch(err => {
        console.error('Failed to copy:', err);
    });
}

// Share functions
function shareToFacebook() {
    const url = encodeURIComponent(window.location.href);
    window.open(`https://www.facebook.com/sharer/sharer.php?u=${url}`, '_blank', 'width=600,height=400');
}

function shareToTwitter() {
    const url = encodeURIComponent(window.location.href);
    const text = encodeURIComponent(document.title);
    window.open(`https://twitter.com/intent/tweet?url=${url}&text=${text}`, '_blank', 'width=600,height=400');
}

function shareToLinkedIn() {
    const url = encodeURIComponent(window.location.href);
    window.open(`https://www.linkedin.com/sharing/share-offsite/?url=${url}`, '_blank', 'width=600,height=400');
}

// Reading progress bar
window.addEventListener('scroll', () => {
    const winScroll = document.body.scrollTop || document.documentElement.scrollTop;
    const height = document.documentElement.scrollHeight - document.documentElement.clientHeight;
    const scrolled = (winScroll / height) * 100;
    
    let progressBar = document.getElementById('reading-progress');
    if (!progressBar) {
        progressBar = document.createElement('div');
        progressBar.id = 'reading-progress';
        progressBar.style.cssText = `
            position: fixed;
            top: 0;
            left: 0;
            width: ${scrolled}%;
            height: 4px;
            background: linear-gradient(90deg, #a78bfa, #ec4899);
            z-index: 9999;
            transition: width 0.2s ease;
        `;
        document.body.appendChild(progressBar);
    } else {
        progressBar.style.width = scrolled + '%';
    }
});

// Load theme
window.addEventListener('DOMContentLoaded', () => {
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'light') {
        document.body.classList.add('light-theme');
    }
});