/**
 * SHELFWISE — WARM ARCHIVE & WOODEN SHELF
 * Responsive Top Navigation, Accessible Mobile Drawer & Quick Search
 */
document.addEventListener("DOMContentLoaded", () => {
    // 1. DOM Elements
    const navToggle = document.getElementById("swNavToggle");
    const mobileDrawer = document.getElementById("swMobileDrawer");
    const mobileOverlay = document.getElementById("swMobileOverlay");
    const drawerCloseBtn = document.getElementById("swDrawerClose");

    const notifToggle = document.getElementById("swNotificationToggle");
    const mobileNotifToggle = document.getElementById("swMobileNotifToggle");
    const notifDrawer = document.getElementById("swNotificationDrawer");
    const notifClose = document.getElementById("swNotificationClose");

    // Helper: Lock / Unlock background scrolling
    const setScrollLock = (locked) => {
        if (locked) {
            document.body.classList.add("sw-drawer-open");
        } else {
            document.body.classList.remove("sw-drawer-open");
        }
    };

    // Helper: Trap focus inside an open element
    const trapFocus = (container) => {
        const focusable = container.querySelectorAll('button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])');
        if (focusable.length === 0) return;
        const first = focusable[0];
        const last = focusable[focusable.length - 1];

        const handleKey = (e) => {
            if (e.key !== 'Tab') return;
            if (e.shiftKey) {
                if (document.activeElement === first) {
                    last.focus();
                    e.preventDefault();
                }
            } else {
                if (document.activeElement === last) {
                    first.focus();
                    e.preventDefault();
                }
            }
        };

        container.addEventListener('keydown', handleKey);
        first.focus();
        return () => container.removeEventListener('keydown', handleKey);
    };

    let removeDrawerFocusTrap = null;

    // Open Mobile Drawer
    const openDrawer = () => {
        if (!mobileDrawer || !mobileOverlay) return;
        mobileDrawer.classList.add("show");
        mobileOverlay.classList.add("show");
        mobileDrawer.setAttribute("aria-hidden", "false");
        navToggle?.setAttribute("aria-expanded", "true");
        setScrollLock(true);

        // Trap focus inside drawer
        removeDrawerFocusTrap = trapFocus(mobileDrawer);
    };

    // Close Mobile Drawer
    const closeDrawer = () => {
        if (!mobileDrawer || !mobileOverlay) return;
        mobileDrawer.classList.remove("show");
        mobileOverlay.classList.remove("show");
        mobileDrawer.setAttribute("aria-hidden", "true");
        navToggle?.setAttribute("aria-expanded", "false");
        setScrollLock(false);

        if (removeDrawerFocusTrap) {
            removeDrawerFocusTrap();
            removeDrawerFocusTrap = null;
        }

        // Return focus to nav toggle button for screen reader context
        navToggle?.focus();
    };

    if (navToggle) {
        navToggle.addEventListener("click", (e) => {
            e.stopPropagation();
            if (mobileDrawer?.classList.contains("show")) {
                closeDrawer();
            } else {
                openDrawer();
            }
        });
    }

    if (drawerCloseBtn) {
        drawerCloseBtn.addEventListener("click", closeDrawer);
    }

    if (mobileOverlay) {
        mobileOverlay.addEventListener("click", () => {
            closeDrawer();
            closeNotif();
        });
    }

    // Close mobile drawer when clicking any link inside it
    const drawerLinks = document.querySelectorAll(".sw-mobile-drawer-link, .sw-mobile-drawer-sublink");
    drawerLinks.forEach(link => {
        link.addEventListener("click", () => {
            // Give time for navigation, but close drawer immediately
            closeDrawer();
        });
    });

    // 2. Notifications Slide-out Drawer
    const openNotif = () => {
        if (!notifDrawer) return;
        notifDrawer.classList.add("show");
        if (mobileOverlay) mobileOverlay.classList.add("show");
        setScrollLock(true);
    };

    const closeNotif = () => {
        if (!notifDrawer) return;
        notifDrawer.classList.remove("show");
        if (!mobileDrawer?.classList.contains("show") && mobileOverlay) {
            mobileOverlay.classList.remove("show");
            setScrollLock(false);
        }
    };

    const toggleNotif = () => {
        if (!notifDrawer) return;
        if (notifDrawer.classList.contains("show")) {
            closeNotif();
        } else {
            closeDrawer(); // Close nav drawer if open
            openNotif();
        }
    };

    if (notifToggle) notifToggle.addEventListener("click", toggleNotif);
    if (mobileNotifToggle) mobileNotifToggle.addEventListener("click", toggleNotif);
    if (notifClose) notifClose.addEventListener("click", closeNotif);

    // Escape Key Dismiss for drawers
    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape") {
            if (mobileDrawer?.classList.contains("show")) {
                closeDrawer();
            }
            if (notifDrawer?.classList.contains("show")) {
                closeNotif();
            }
        }
    });

    // 3. Quick Global Search Navigation on Enter
    const searchInputs = document.querySelectorAll(".sw-nav-search input");
    searchInputs.forEach(input => {
        input.addEventListener("keydown", (e) => {
            if (e.key === "Enter" && input.value.trim().length > 0) {
                e.preventDefault();
                window.location.href = `/Books?q=${encodeURIComponent(input.value.trim())}`;
            }
        });
    });

    // Mobile Search Input Enter Support
    const mobileSearchInput = document.getElementById("swMobileSearchInput");
    if (mobileSearchInput) {
        mobileSearchInput.addEventListener("keydown", (e) => {
            if (e.key === "Enter" && mobileSearchInput.value.trim().length > 0) {
                e.preventDefault();
                closeDrawer();
                window.location.href = `/Books?q=${encodeURIComponent(mobileSearchInput.value.trim())}`;
            }
        });
    }
});
