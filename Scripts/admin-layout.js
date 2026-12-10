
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

});
