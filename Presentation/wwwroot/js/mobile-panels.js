(() => {
    const main = document.querySelector('.HomeMain');
    const backdrop = document.getElementById('mobilePanelBackdrop');
    const mobile = window.matchMedia('(max-width: 1100px)');
    const panels = [
        { element: document.getElementById('dealsSidebar'), trigger: document.getElementById('openDealsPanel'), label: 'Deals' },
        { element: document.getElementById('dealInfoPanel'), trigger: document.getElementById('openDealInfoPanel'), label: 'Deal information' }
    ].filter(panel => panel.element && panel.trigger);
    let active = null;
    let gesture = null;

    function closePanel(restoreFocus = true) {
        if (!active) return;
        const panel = active;
        active = null;
        panel.element.classList.remove('MobilePanelOpen');
        panel.element.removeAttribute('role');
        panel.element.removeAttribute('aria-modal');
        panel.element.removeAttribute('aria-label');
        panel.element.inert = mobile.matches;
        panel.trigger.setAttribute('aria-expanded', 'false');
        backdrop.hidden = true;
        if (restoreFocus && mobile.matches) panel.trigger.focus();
    }

    function openPanel(panel) {
        if (!mobile.matches) return;
        closePanel(false);
        active = panel;
        panel.element.inert = false;
        panel.element.setAttribute('role', 'dialog');
        panel.element.setAttribute('aria-modal', 'true');
        panel.element.setAttribute('aria-label', panel.label);
        panel.element.classList.add('MobilePanelOpen');
        panel.trigger.setAttribute('aria-expanded', 'true');
        backdrop.hidden = false;
        panel.element.querySelector('[data-close-mobile-panel]').focus();
    }

    function updateLayout() {
        closePanel(false);
        gesture = null;
        const drawersEnabled = mobile.matches && Boolean(main.dataset.selectedDeal);
        main.classList.toggle('MobileDrawersEnabled', drawersEnabled);
        main.classList.toggle('MobileDealsOnly', mobile.matches && !drawersEnabled);
        panels.forEach(panel => {
            panel.element.inert = drawersEnabled;
        });
    }

    panels.forEach(panel => {
        panel.trigger.addEventListener('click', () => openPanel(panel));
        panel.element.querySelector('[data-close-mobile-panel]').addEventListener('click', () => closePanel());
    });
    backdrop.addEventListener('click', () => closePanel());

    main.addEventListener('touchstart', event => {
        gesture = null;
        if (!main.classList.contains('MobileDrawersEnabled') || event.touches.length !== 1 ||
            document.querySelector('dialog[open]') ||
            event.target.closest('input, textarea, select, [contenteditable], .create-deal-modal, .update-deal-modal, .create-requirement-modal, .update-requirement-modal')) return;

        const touch = event.touches[0];
        const target = event.target;
        if (active && !active.element.contains(target) && target !== backdrop) return;
        gesture = { id: touch.identifier, x: touch.clientX, y: touch.clientY, panel: active };
    }, { passive: true });

    main.addEventListener('touchend', event => {
        const start = gesture;
        gesture = null;
        if (!start || event.touches.length || active !== start.panel ||
            !main.classList.contains('MobileDrawersEnabled') || document.querySelector('dialog[open]')) return;
        const touch = [...event.changedTouches].find(item => item.identifier === start.id);
        if (!touch) return;

        const dx = touch.clientX - start.x;
        const dy = touch.clientY - start.y;
        if (Math.abs(dx) < 60 || Math.abs(dx) <= Math.abs(dy) * 1.5) return;
        if (start.panel) {
            if ((start.panel.element.id === 'dealsSidebar' && dx < 0) ||
                (start.panel.element.id === 'dealInfoPanel' && dx > 0)) closePanel();
        } else if (start.x <= 32 && dx > 0) {
            const panel = panels.find(item => item.element.id === 'dealsSidebar');
            if (panel) openPanel(panel);
        } else if (start.x >= window.innerWidth - 32 && dx < 0) {
            const panel = panels.find(item => item.element.id === 'dealInfoPanel');
            if (panel) openPanel(panel);
        }
    }, { passive: true });

    main.addEventListener('touchcancel', () => { gesture = null; }, { passive: true });
    document.addEventListener('keydown', event => {
        if (!active || document.querySelector('dialog[open]')) return;
        if (event.key === 'Escape') {
            event.preventDefault();
            closePanel();
        } else if (event.key === 'Tab') {
            const focusable = [...active.element.querySelectorAll('a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])')]
                .filter(element => element.getClientRects().length > 0);
            const first = focusable[0];
            const last = focusable[focusable.length - 1];
            if (!first) {
                event.preventDefault();
                active.element.focus();
            } else if (event.shiftKey && (document.activeElement === first || !active.element.contains(document.activeElement))) {
                event.preventDefault();
                last.focus();
            } else if (!event.shiftKey && (document.activeElement === last || !active.element.contains(document.activeElement))) {
                event.preventDefault();
                first.focus();
            }
        }
    });
    mobile.addEventListener('change', updateLayout);
    updateLayout();
})();
