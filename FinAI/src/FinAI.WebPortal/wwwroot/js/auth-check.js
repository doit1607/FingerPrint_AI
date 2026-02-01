// Fetch current authenticated user info (including avatar) and update UI
document.addEventListener('DOMContentLoaded', async () => {
    try {
        const resp = await fetch('/Authentication/CheckAuth', { credentials: 'same-origin' });
        if (!resp.ok) return;
        const data = await resp.json();
        if (!data || !data.authenticated) return;

        const user = data.userData || {};
        // update header avatar
        const headerAvatar = document.getElementById('avatarImg');
        const headerPlaceholder = document.getElementById('avatarPlaceholderNav');
        if (user.avatarUrl) {
            if (headerAvatar) {
                headerAvatar.src = user.avatarUrl;
                headerAvatar.style.display = 'block';
            }
            if (headerPlaceholder) headerPlaceholder.style.display = 'none';
        } else {
            if (headerAvatar) headerAvatar.style.display = 'none';
            if (headerPlaceholder) {
                headerPlaceholder.textContent = (user.name || 'U').charAt(0).toUpperCase();
                headerPlaceholder.style.display = 'flex';
            }
        }

        // update profile avatar (if on profile page)
        const profileImage = document.getElementById('profileImage');
        const profilePlaceholder = document.getElementById('avatarPlaceholder');
        if (profileImage) {
            if (user.avatarUrl) {
                profileImage.src = user.avatarUrl;
                profileImage.style.display = 'block';
                if (profilePlaceholder) profilePlaceholder.style.display = 'none';
            } else if (profilePlaceholder) {
                profilePlaceholder.textContent = (user.name || 'U').charAt(0).toUpperCase();
            }
        }

        // cache basic user info for other client scripts that expect localStorage.userData
        const local = {
            name: user.name || '',
            role: user.role || '',
            email: user.email || '',
            avatarUrl: user.avatarUrl || ''
        };
        try { localStorage.setItem('userData', JSON.stringify(local)); } catch { /* ignore */ }
    } catch (err) {
        console.debug('Auth check failed', err);
    }
});