// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// ========== Theme (Light / Dark) ==========
(function () {
    const THEME_KEY = 'library_theme';

    function applyTheme(theme) {
        const body = document.body;
        if (!body) return;

        if (theme === 'dark') {
            body.classList.add('theme-dark');
        } else {
            body.classList.remove('theme-dark');
        }
    }

    // Load theme from localStorage
    const savedTheme = localStorage.getItem(THEME_KEY) || 'light';
    applyTheme(savedTheme);

    // Attach handler to toggle button (in user menu)
    document.addEventListener('DOMContentLoaded', function () {
        const toggle = document.getElementById('themeToggle');
        if (!toggle) return;

        toggle.addEventListener('click', function (e) {
            e.preventDefault();
            const current = document.body.classList.contains('theme-dark') ? 'dark' : 'light';
            const next = current === 'dark' ? 'light' : 'dark';
            localStorage.setItem(THEME_KEY, next);
            applyTheme(next);
        });
    });
})();

// ========== Navbar mobile toggle & giữ bộ lọc trang danh sách ==========
(function () {
    document.addEventListener('DOMContentLoaded', function () {
        // Toggle navbar trên mobile
        var header = document.getElementById('mainHeader');
        var toggle = document.getElementById('navToggle');
        if (header && toggle) {
            toggle.addEventListener('click', function () {
                header.classList.toggle('nav-open');
            });
        }

        // Lưu lại URL bộ lọc/sort của trang Index
        var path = window.location.pathname.toLowerCase();
        if (path.indexOf('/trangchu/index') !== -1) {
            localStorage.setItem('index_last_url', window.location.pathname + window.location.search);
        }

        // Khi bấm logo về trang chủ, nếu có bộ lọc trước đó thì quay lại URL đó
        var homeLink = document.getElementById('homeLink');
        if (homeLink) {
            homeLink.addEventListener('click', function (e) {
                var saved = localStorage.getItem('index_last_url');
                if (saved && saved.toLowerCase().indexOf('/trangchu/index') !== -1) {
                    e.preventDefault();
                    window.location.href = saved;
                }
            });
        }
    });
})();
