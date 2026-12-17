
function toggleAdminSidebar() {

    var sidebar = document.getElementById("adminSidebar");
    var overlay = document.getElementById("sidebarOverlay");
    var shell = document.getElementById("adminShell");

    if (!sidebar || !overlay || !shell) {
        return;
    }

    if (window.innerWidth <= 991) {

        sidebar.classList.toggle("show");
        overlay.classList.toggle("show");

    } else {

        shell.classList.toggle("sidebar-collapsed");

    }
}

function closeAdminSidebar() {

    var sidebar = document.getElementById("adminSidebar");
    var overlay = document.getElementById("sidebarOverlay");

    if (sidebar) {
        sidebar.classList.remove("show");
    }

    if (overlay) {
        overlay.classList.remove("show");
    }
}

window.addEventListener("resize", function () {

    if (window.innerWidth > 991) {
        closeAdminSidebar();
    }

    positionAdminProfileMenu();
});

window.addEventListener("scroll", positionAdminProfileMenu, true);

function positionAdminProfileMenu() {
    var menu = document.getElementById("adminProfileMenu");
    var toggle = document.getElementById("adminProfileToggle");
    if (!menu || !toggle || !menu.classList.contains("show")) {
        return;
    }

    menu.classList.remove("open-upward");
    menu.style.right = "0";
    menu.style.left = "auto";

    var toggleRect = toggle.getBoundingClientRect();
    var menuHeight = menu.offsetHeight || menu.scrollHeight || 220;
    var menuWidth = menu.offsetWidth || 224;
    var spaceBelow = window.innerHeight - toggleRect.bottom - 12;
    var spaceAbove = toggleRect.top - 12;

    if (spaceBelow < menuHeight && spaceAbove > spaceBelow) {
        menu.classList.add("open-upward");
    }

    if (toggleRect.right - menuWidth < 8) {
        var shiftRight = Math.min(8 - (toggleRect.right - menuWidth), window.innerWidth - toggleRect.right - 8);
        if (shiftRight > 0) {
            menu.style.right = "-" + Math.round(shiftRight) + "px";
        }
    }
}

function toggleAdminProfileMenu(event) {
    if (event && event.stopPropagation) {
        event.stopPropagation();
    }
    var menu = document.getElementById("adminProfileMenu");
    var toggle = document.getElementById("adminProfileToggle");
    if (!menu) return;

    var isOpen = menu.classList.toggle("show");
    if (toggle) {
        toggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
    }
    if (isOpen) {
        positionAdminProfileMenu();
    } else {
        menu.classList.remove("open-upward");
    }
}

function closeAdminProfileMenu() {
    var menu = document.getElementById("adminProfileMenu");
    var toggle = document.getElementById("adminProfileToggle");
    if (menu) {
        menu.classList.remove("show");
        menu.classList.remove("open-upward");
    }
    if (toggle) {
        toggle.setAttribute("aria-expanded", "false");
    }
}

function triggerAdminLogout() {
    var btn = document.getElementById("lnkLogout");
    if (btn) {
        btn.click();
    }
}

function selectAdminTheme(theme, event) {
    if (event && event.stopPropagation) {
        event.stopPropagation();
    }
    if (typeof window.setWebsiteTheme === "function") {
        window.setWebsiteTheme(theme);
    } else if (window.ThemeManager && typeof window.ThemeManager.setTheme === "function") {
        window.ThemeManager.setTheme(theme);
    }
}

function openAdminAccountModal() {
    closeAdminProfileMenu();
    if (window.ThemeManager && typeof window.ThemeManager.syncUI === "function") {
        window.ThemeManager.syncUI();
    }
    var modal = document.getElementById("adminAccountModal");
    if (modal) {
        modal.classList.add("show");
    }
}

function closeAdminAccountModal() {
    var modal = document.getElementById("adminAccountModal");
    if (modal) {
        modal.classList.remove("show");
    }
}

function openAdminLogoutModal() {
    closeAdminProfileMenu();
    var modal = document.getElementById("adminLogoutModal");
    if (modal) {
        modal.classList.add("show");
    }
}

function closeAdminLogoutModal() {
    var modal = document.getElementById("adminLogoutModal");
    if (modal) {
        modal.classList.remove("show");
    }
}

function confirmAdminLogout() {
    closeAdminLogoutModal();
    triggerAdminLogout();
}

document.addEventListener("click", function (event) {
    var wrap = document.getElementById("adminProfileWrap");
    if (wrap && !wrap.contains(event.target)) {
        closeAdminProfileMenu();
    }
});

document.addEventListener("keydown", function (event) {
    if (event && event.key === "Escape") {
        closeAdminProfileMenu();
        closeAdminAccountModal();
        closeAdminLogoutModal();
    }
});
