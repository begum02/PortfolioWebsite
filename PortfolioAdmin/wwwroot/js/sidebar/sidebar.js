document.addEventListener('DOMContentLoaded', () => {
    const links = Array.from(document.querySelectorAll('.sidebar-link[data-link]'));
    if (!links.length) return;

    const normalize = (p) => {
        if (!p) return '/';
        p = p.toLowerCase();
        return p.endsWith('/') && p !== '/' ? p.slice(0, -1) : p;
    };

    const currentPath = normalize(location.pathname);

    // Find best match: exact path or startsWith
    let active = links.find(a => normalize(a.getAttribute('href')) === currentPath)
        || links.find(a => currentPath.startsWith(normalize(a.getAttribute('href'))));

    // If root and no match, try Dashboard
    if (!active) {
        const dashboard = links.find(a => a.getAttribute('href').toLowerCase().includes('/dashboard'));
        if (currentPath === '/' && dashboard) active = dashboard;
    }

    const setActive = (el) => {
        links.forEach(l => {
            l.classList.remove('bg-primary/10', 'text-primary');
            l.classList.add('text-[#111418]');
        });
        if (!el) return;
        el.classList.add('bg-primary/10', 'text-primary');
        el.classList.remove('text-[#111418]');
    };

    setActive(active);

    // Update active on click (for immediate feedback before navigation)
    links.forEach(l => l.addEventListener('click', () => setActive(l)));
});