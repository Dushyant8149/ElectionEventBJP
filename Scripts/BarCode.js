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

    var lang = document.getElementById("hfLanguage");
    var ddl = document.getElementById("ddlLanguage");

    if (lang && ddl) {
        ddl.value = lang.value || "en";
        changeLanguage(ddl.value);
    }
})

function downloadQR() {

    var qr = document.querySelector("#qrcode canvas");

    if (!qr) {
        alert("QR Code not generated!");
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
            alert("Link Copied Successfully!");
        }).catch(function () {
            alert("Unable to copy link.");
        });

    } else {

        var input = document.createElement("textarea");
        input.value = url;

        document.body.appendChild(input);
        input.select();

        document.execCommand("copy");

        document.body.removeChild(input);

        alert("Link Copied Successfully!");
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

    var hi = lang === "hi";

    var hidden = document.getElementById("hfLanguage");

    if (hidden) {
        hidden.value = lang;
    }

    document.documentElement.lang = lang;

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

 
    setText("formTitle",
        hi ? "हमारे अभियान से जुड़ें" : "Join Our Campaign");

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
