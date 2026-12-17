document.addEventListener("DOMContentLoaded", function () {

    var url = document.getElementById("hfJoinUrl");
    var qr = document.getElementById("qrcode");

    if (url && qr && url.value && typeof QRCode !== "undefined") {
        new QRCode(qr, {
            text: url.value,
            width: 220,
            height: 220,
            colorDark: "#000000",
            colorLight: "#ffffff",
            correctLevel: QRCode.CorrectLevel.H
        });
    }

    var storageKey = "electionCampaignLanguage";
    var storageVersionKey = "electionCampaignLanguageVersion";
    var storageVersion = "3";
    var savedLang = null;
    try {
        if (window.localStorage.getItem(storageVersionKey) !== storageVersion) {
            window.localStorage.setItem(storageKey, "hi");
            window.localStorage.setItem(storageVersionKey, storageVersion);
        }
        savedLang = window.localStorage.getItem(storageKey);
    } catch (e) { }

    var lang = document.getElementById("hfLanguage");
    var ddl = document.getElementById("ddlLanguage");
    var ddlQr = document.getElementById("ddlLanguageQR");
    var activeLang = savedLang === "en"
        ? "en"
        : (savedLang === "hi"
            ? "hi"
            : ((lang && lang.value === "en") ? "en" : "hi"));

    if (ddl) {
        ddl.value = activeLang;
        changeLanguage(activeLang);
    } else {
        if (ddlQr) {
            ddlQr.value = activeLang;
        }
        translateQRSection(activeLang);
    }
})

function isHindiActive() {
    var lang = document.getElementById("hfLanguage");
    if (lang && (lang.value === "hi" || lang.value === "en")) {
        return lang.value === "hi";
    }
    try {
        return window.localStorage.getItem("electionCampaignLanguage") !== "en";
    } catch (e) {
        return true;
    }
}

function translateQRSection(lang) {
    var resolved = lang === "en" ? "en" : "hi";
    var hi = resolved === "hi";
    var hidden = document.getElementById("hfLanguage");
    if (hidden) {
        hidden.value = resolved;
    }
    var ddlQr = document.getElementById("ddlLanguageQR");
    if (ddlQr) {
        ddlQr.value = resolved;
    }
    try {
        window.localStorage.setItem("electionCampaignLanguage", resolved);
        window.localStorage.setItem("electionCampaignLanguageVersion", "3");
    } catch (e) { }
    document.documentElement.lang = resolved;
    document.title = hi ? "अभियान पंजीकरण" : "Campaign Registration";

    var setText = function (id, text) {
        var el = document.getElementById(id);
        if (el) {
            el.innerText = text;
        }
    };

    setText("lblBrandTitle", hi ? "भाजपा – भारतीय जनता पार्टी" : "BJP – Bharatiya Janata Party");
    setText("lblBrandUnit", hi ? "निकाय प्रकोष्ठ, उत्तराखंड" : "Nikay Prakoshth, Uttarakhand");
    setText("lblTopHome", hi ? "होम" : "Home");
    setText("qrTitle", hi ? "अभियान पंजीकरण क्यूआर कोड" : "Campaign Registration QR Code");
    setText("llbScan", hi ? "हमारे अभियान से जुड़ने के लिए क्यूआर कोड स्कैन करें" : "Scan QR Code to Join Our Campaign");
    setText("qrLinkHeading", hi ? "पंजीकरण लिंक" : "Registration Link");
    setText("btnDownloadQr", hi ? "क्यूआर डाउनलोड करें" : "Download QR");
    setText("lnkBack", hi ? "डैशबोर्ड पर वापस जाएँ" : "Back to Dashboard");
}

function downloadQR() {

    var qr = document.querySelector("#qrcode canvas");

    if (!qr) {
        alert(isHindiActive() ? "क्यूआर कोड जनरेट नहीं हुआ!" : "QR Code not generated!");
        return;
    }

    var a = document.createElement("a");
    a.href = qr.toDataURL("image/png");
    a.download = "Campaign-QR.png";
    a.click();
}

function copyJoinLink() {

    var field = document.getElementById("hfJoinUrl");

    if (!field) return;

    var url = field.value;

    if (navigator.clipboard && window.isSecureContext) {

        navigator.clipboard.writeText(url).then(function () {
            alert(isHindiActive() ? "लिंक सफलतापूर्वक कॉपी हो गया!" : "Link Copied Successfully!");
        }).catch(function () {
            alert(isHindiActive() ? "लिंक कॉपी नहीं हो सका।" : "Unable to copy link.");
        });

    } else {

        var input = document.createElement("textarea");
        input.value = url;

        document.body.appendChild(input);
        input.select();

        document.execCommand("copy");

        document.body.removeChild(input);

        alert(isHindiActive() ? "लिंक सफलतापूर्वक कॉपी हो गया!" : "Link Copied Successfully!");
    }
}

function validateForm() {

    var fields = [
        "TxtFullName",
        "TxtMobile",
        "TxtEmail",
        "TxtAddress",
        "TxtDistrict",
        "TxtState"
    ];

    var lang = document.getElementById("hfLanguage");
    var hi = lang && lang.value === "hi";

    for (var i = 0; i < fields.length; i++) {

        var field = document.getElementById(fields[i]);

        if (!field) {
            console.error("TextBox not found: " + fields[i]);
            return false;
        }

        if (field.value.trim() === "") {

            alert(hi
                ? "कृपया सभी जानकारी भरें।"
                : "Please fill all details.");

            field.focus();
            return false;
        }
    }

    return true;
}

function changeLanguage(lang) {

    var hi = lang !== "en";
    var resolved = hi ? "hi" : "en";

    var hidden = document.getElementById("hfLanguage");

    if (hidden) {
        hidden.value = resolved;
    }

    try {
        window.localStorage.setItem("electionCampaignLanguage", resolved);
        window.localStorage.setItem("electionCampaignLanguageVersion", "3");
    } catch (e) { }

    document.documentElement.lang = resolved;
    document.title = hi ? "अभियान पंजीकरण" : "Campaign Registration";

    var fields = [
        "TxtFullName",
        "TxtMobile",
        "TxtEmail",
        "TxtAddress",
        "TxtDistrict",
        "TxtState"
    ];

    fields.forEach(function (id) {

        var field = document.getElementById(id);

        if (field) {
            field.setAttribute("lang", lang);
            field.spellcheck = hi;
        }
    });

    var setText = function (id, text) {

        var el = document.getElementById(id);

        if (el) {
            el.innerText = text;
        }
    };

    var setPlaceholder = function (id, text) {

        var el = document.getElementById(id);

        if (el) {
            el.placeholder = text;
        }
    };

 
    setText("lblBrandTitle", hi ? "भाजपा – भारतीय जनता पार्टी" : "BJP – Bharatiya Janata Party");
    setText("lblBrandUnit", hi ? "निकाय प्रकोष्ठ, उत्तराखंड" : "Nikay Prakoshth, Uttarakhand");
    setText("lblTopHome", hi ? "होम" : "Home");

    setText("formTitle",
        hi ? "हमारे अभियान से जुड़ें" : "Join Our Campaign");

    setText("heroBadge",
        hi ? "ऑनलाइन पंजीकरण" : "ONLINE REGISTRATION");
    setText("heroTitle",
        hi ? "पंजीकरण फ़ॉर्म" : "Registration Form");
    setText("heroSubtitle",
        hi ? "कृपया नीचे दिया गया फ़ॉर्म भरें। आपकी पंजीकरण जानकारी सुरक्षित रूप से सबमिट की जाएगी।" : "Please complete the form below. Your registration details will be submitted securely.");

    setText("formSubtitle",
        hi ? "अपनी जानकारी भरें" : "Fill Your Details");

    setText("lblName", hi ? "पूरा नाम" : "Full Name");
    setText("lblMobile", hi ? "मोबाइल नंबर" : "Mobile Number");
    setText("lblEmail", hi ? "ईमेल" : "Email");
    setText("lblAddress", hi ? "पता" : "Address");
    setText("lblDistrict", hi ? "जिला " : "District");
    setText("lblState", hi ? "राज्य" : "State");

    setText("lblConsent",
        hi
            ? "मैं अभियान के लिए पंजीकरण करने के लिए सहमत हूं।"
            : "I agree to register for the campaign.");

    setPlaceholder("TxtFullName",
        hi ? "अपना पूरा नाम दर्ज करें" : "Enter Full Name");

    setPlaceholder("TxtMobile",
        hi ? "मोबाइल नंबर दर्ज करें" : "Enter Mobile Number");

    setPlaceholder("TxtEmail",
        hi ? "ईमेल दर्ज करें" : "Enter Email");

    setPlaceholder("TxtAddress",
        hi ? "अपना पता दर्ज करें" : "Enter Address");

    setPlaceholder("TxtDistrict",
        hi ? "जिला दर्ज करें" : "Enter District");

    setPlaceholder("TxtState",
        hi ? "राज्य दर्ज करें" : "Enter State");

 
    var message = document.getElementById("lblMessage");

    if (message) {

        if (
            message.innerText === "Please accept registration consent." ||
            message.innerText === "कृपया पंजीकरण के लिए सहमति दें।"
        ) {
            message.innerText = hi
                ? "कृपया पंजीकरण के लिए सहमति दें।"
                : "Please accept registration consent.";
        }
    }

    var btn = document.getElementById("btnSubmit");

    if (btn) {
        btn.value = hi
            ? "पंजीकरण जमा करें"
            : "Submit Registration";
    }
}
