(function (global) {
    "use strict";

    var STORAGE_KEY = "electionCampaignTheme";

    function normalizeTheme(theme) {
        return theme === "dark" ? "dark" : "light";
    }

    function getSavedTheme() {
        try {
            return normalizeTheme(global.localStorage.getItem(STORAGE_KEY));
        } catch (e) {
            return "light";
        }
    }

    function applyThemeToDocument(theme) {
        var resolved = normalizeTheme(theme);
        var root = document.documentElement;
        if (!root) {
            return resolved;
        }

        root.setAttribute("data-theme", resolved);
        root.classList.toggle("theme-dark", resolved === "dark");
        root.classList.toggle("theme-light", resolved !== "dark");
        return resolved;
    }

    function syncThemeUI(theme) {
        var resolved = normalizeTheme(theme);
        var buttons = document.querySelectorAll("[data-theme-choice]");
        Array.prototype.forEach.call(buttons, function (btn) {
            var choice = btn.getAttribute("data-theme-choice");
            var isActive = choice === resolved;
            btn.classList.toggle("is-active", isActive);
            btn.setAttribute("aria-checked", isActive ? "true" : "false");
        });

        var activeThemeLabel = document.getElementById("lblAccountActiveTheme");
        if (activeThemeLabel) {
            var isHindi = document.documentElement.lang === "hi";
            if (resolved === "dark") {
                activeThemeLabel.textContent = isHindi ? "डार्क मोड" : "Dark Mode";
            } else {
                activeThemeLabel.textContent = isHindi ? "लाइट मोड" : "Light Mode";
            }
        }
    }

    function setTheme(theme) {
        var resolved = applyThemeToDocument(theme);
        try {
            global.localStorage.setItem(STORAGE_KEY, resolved);
        } catch (e) { }

        syncThemeUI(resolved);

        try {
            document.dispatchEvent(new CustomEvent("campaignthemechange", {
                detail: { theme: resolved }
            }));
        } catch (e) { }

        return resolved;
    }

    function toggleTheme() {
        return setTheme(getSavedTheme() === "dark" ? "light" : "dark");
    }

    // Apply saved theme immediately before first paint to prevent light/dark flash.
    var initialTheme = applyThemeToDocument(getSavedTheme());

    function onReady() {
        document.documentElement.classList.add("theme-ready");
        syncThemeUI(getSavedTheme());
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", onReady);
    } else {
        onReady();
    }

    document.addEventListener("campaignlanguagechange", function () {
        syncThemeUI(getSavedTheme());
    });

    global.addEventListener("storage", function (e) {
        if (e && e.key === STORAGE_KEY) {
            var nextTheme = applyThemeToDocument(e.newValue);
            syncThemeUI(nextTheme);
        }
    });

    global.ThemeManager = {
        getTheme: function () { return getSavedTheme(); },
        setTheme: setTheme,
        toggleTheme: toggleTheme,
        syncUI: function () { syncThemeUI(getSavedTheme()); },
        initialTheme: initialTheme
    };

    global.setWebsiteTheme = setTheme;
})(window);
