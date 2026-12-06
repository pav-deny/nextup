document.getElementById('themeToggle')?.addEventListener('click', function () {
    var next = document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark';
    document.documentElement.dataset.theme = next;
    document.documentElement.dataset.bsTheme = next;
    localStorage.setItem('theme', next);
});