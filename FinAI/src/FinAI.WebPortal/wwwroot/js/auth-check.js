document.addEventListener('DOMContentLoaded', async () => {
    try {
        // 1. Lấy Access Token từ localStorage (nơi bạn lưu lúc Login thành công)
        // Giả sử bạn lưu key là 'accessToken'
        const token = localStorage.getItem('accessToken');

        // 2. Cấu hình Header
        const headers = {
            'Content-Type': 'application/json'
        };

        // Nếu có token thì đính kèm vào Header
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }

        // 3. Gọi API CheckAuth
        // Bỏ 'credentials: same-origin' vì ta dùng Token, không dùng Cookie
        const resp = await fetch('/Authentication/CheckAuth', {
            method: 'GET',
            headers: headers
        });

        // 4. Xử lý trường hợp 401 (Token hết hạn hoặc không hợp lệ)
        if (resp.status === 401) {
            console.warn('Token hết hạn hoặc không hợp lệ. Cần đăng nhập lại.');
            // Xóa token cũ để tránh gửi request rác lần sau
            localStorage.removeItem('accessToken');
            localStorage.removeItem('userData');

            // Cập nhật UI về trạng thái chưa đăng nhập
            updateUIForGuest();
            return;
        }

        if (!resp.ok) return;

        const data = await resp.json();

        const user = data.userData || {};
        updateUIForUser(user);


    } catch (err) {
        console.debug('Auth check failed', err);
    }
});

function updateUIForUser(user) {
    const headerAvatar = document.getElementById('avatarImg');
    const headerPlaceholder = document.getElementById('avatarPlaceholderNav');

    if (user.avatarUrl && headerAvatar) {
        headerAvatar.src = user.avatarUrl;
        headerAvatar.style.display = 'block';
        if (headerPlaceholder) headerPlaceholder.style.display = 'none';
    }
}

function updateUIForGuest() {
    // Ẩn avatar, hiện nút đăng nhập nếu cần
    const headerAvatar = document.getElementById('avatarImg');
    if (headerAvatar) headerAvatar.style.display = 'none';
}