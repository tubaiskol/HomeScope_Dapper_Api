(() => {
    const page = document.querySelector('.panel-page');
    if (!page) return;
    const sidebar = page.querySelector('.panel-sidebar');
    const toggle = page.querySelector('[data-panel-toggle]');
    const mobile = window.matchMedia('(max-width: 767px)');
    function updateSidebar() {
        const open = mobile.matches && page.dataset.panelOpen === 'true';
        sidebar.inert = mobile.matches && !open;
        toggle?.setAttribute('aria-expanded', String(mobile.matches ? open : page.dataset.panelCollapsed !== 'true'));
    }
    function closeSidebar() { page.dataset.panelOpen = 'false'; updateSidebar(); }
    toggle?.addEventListener('click', () => {
        if (mobile.matches) page.dataset.panelOpen = String(page.dataset.panelOpen !== 'true');
        else page.dataset.panelCollapsed = String(page.dataset.panelCollapsed !== 'true');
        updateSidebar();
        if (mobile.matches && page.dataset.panelOpen === 'true') sidebar.querySelector('[data-panel-close]')?.focus();
    });
    page.querySelectorAll('[data-panel-close]').forEach(button => button.addEventListener('click', () => { closeSidebar(); toggle?.focus(); }));
    mobile.addEventListener('change', () => { closeSidebar(); });
    updateSidebar();
    document.addEventListener('keydown', event => {
        if (!mobile.matches || page.dataset.panelOpen !== 'true') return;
        if (event.key === 'Escape') { closeSidebar(); toggle?.focus(); }
        if (event.key === 'Tab') {
            const items = [...sidebar.querySelectorAll('a[href], button:not([disabled])')].filter(e => e.getClientRects().length);
            if (event.shiftKey && document.activeElement === items[0]) { event.preventDefault(); items.at(-1)?.focus(); }
            else if (!event.shiftKey && document.activeElement === items.at(-1)) { event.preventDefault(); items[0]?.focus(); }
        }
    });
    sidebar.querySelectorAll('a').forEach(link => { link.title = link.textContent.trim(); });
    page.querySelector('[data-panel-search-toggle]')?.addEventListener('click', event => {
        const field = page.querySelector('.panel-header-search');
        const open = field.classList.toggle('is-open');
        event.currentTarget.setAttribute('aria-expanded', String(open));
        if (open) field.querySelector('input')?.focus();
    });
    const tooltip = document.createElement('div');
    tooltip.className = 'panel-tooltip'; tooltip.id = 'panel-action-tooltip'; tooltip.role = 'tooltip'; tooltip.hidden = true;
    page.append(tooltip);
    let tooltipTarget = null;
    function hideTooltip() { tooltip.hidden = true; tooltipTarget?.removeAttribute('aria-describedby'); tooltipTarget = null; }
    function showTooltip(target) {
        if (!(target instanceof Element)) return;
        const button = target.closest('[data-tooltip]');
        if (!button) return;
        if (tooltipTarget !== button) hideTooltip();
        tooltipTarget = button; tooltip.textContent = button.dataset.tooltip; tooltip.hidden = false;
        button.setAttribute('aria-describedby', tooltip.id);
        const r = button.getBoundingClientRect(), box = tooltip.getBoundingClientRect();
        tooltip.style.left = Math.max(8, Math.min(innerWidth - box.width - 8, r.x + r.width / 2 - box.width / 2)) + 'px';
        tooltip.style.top = Math.max(8, r.top - box.height - 8) + 'px';
    }
    document.addEventListener('mouseover', event => showTooltip(event.target));
    document.addEventListener('focusin', event => showTooltip(event.target));
    document.addEventListener('mouseout', event => { if (tooltipTarget && !tooltipTarget.contains(event.relatedTarget)) hideTooltip(); });
    document.addEventListener('focusout', hideTooltip);
    window.addEventListener('scroll', hideTooltip, true);
    window.addEventListener('resize', hideTooltip);
    document.addEventListener('click', event => {
        if (!(event.target instanceof Element)) return;
        const cancel = event.target.closest('[data-task-cancel]');
        if (cancel) { const details = cancel.closest('details'); details.querySelector('input[name="description"]').value = details.querySelector('input[name="description"]').defaultValue; details.open = false; details.querySelector('summary')?.focus(); }
    });
    const jq = window.jQuery;
    function syncAvatar(image) {
        image.closest('[data-panel-avatar]')?.classList.toggle('is-loaded', image.complete && image.naturalWidth > 0);
    }
    document.querySelectorAll('[data-avatar-image]').forEach(syncAvatar);
    document.addEventListener('load', event => { if (event.target instanceof HTMLImageElement && event.target.matches('[data-avatar-image]')) syncAvatar(event.target); }, true);
    document.addEventListener('error', event => { if (event.target instanceof HTMLImageElement && event.target.matches('[data-avatar-image]')) syncAvatar(event.target); }, true);
    document.querySelectorAll('[data-avatar-preview]').forEach(form => {
        const name = form.querySelector('[data-avatar-name]'), path = form.querySelector('[data-avatar-path]'), avatar = form.querySelector('[data-panel-avatar]');
        name?.addEventListener('input', () => {
            avatar.querySelector('[data-avatar-initials]').textContent = name.value.trim().split(/[ ._-]+/).filter(Boolean).slice(0, 2).map(part => part[0].toLocaleUpperCase()).join('');
        });
        path?.addEventListener('change', () => {
            avatar.classList.remove('is-loaded');
            let image = avatar.querySelector('[data-avatar-image]');
            if (!path.value.trim()) { image?.remove(); return; }
            if (!image) { image = document.createElement('img'); image.alt = ''; image.dataset.avatarImage = ''; avatar.append(image); }
            image.src = path.value.trim();
        });
    });
    if (page.querySelector('[data-panel-design]') && jq?.fn.owlCarousel) {
        jq('.testimonial-carousel').owlCarousel({ autoplay: false, items: 1, dots: true, loop: false, nav: true, navText: ['‹', '›'], smartSpeed: 300 });
        jq('.owl-prev').attr('aria-label', 'Previous testimonial'); jq('.owl-next').attr('aria-label', 'Next testimonial');
        jq('.testimonial-carousel .owl-dot').each((index, dot) => dot.setAttribute('aria-label', 'Show testimonial ' + (index + 1)));
    }
})();
