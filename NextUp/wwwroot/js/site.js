document.getElementById('themeToggle')?.addEventListener('click', function () {
    var root = document.documentElement;
    root.classList.add('theme-anim');
    var next = root.dataset.theme === 'dark' ? 'light' : 'dark';
    root.dataset.theme = next;
    root.dataset.bsTheme = next;
    localStorage.setItem('theme', next);
    setTimeout(function () { root.classList.remove('theme-anim'); }, 450);
});