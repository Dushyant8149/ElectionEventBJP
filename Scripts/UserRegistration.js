function generateQR() {
    var url = document.getElementById("hfJoinUrl");
    var qr = document.getElementById("qrcode");

    if (!url || !qr || !url.value || typeof QRCode === "undefined") {
        return;
    }

    qr.innerHTML = "";
    new QRCode(qr, {
        text: url.value,
        width: 220,
        height: 220,
        colorDark: "#000000",
        colorLight: "#ffffff",
        correctLevel: QRCode.CorrectLevel.H
    });
}

document.addEventListener("DOMContentLoaded", function () {
    generateQR();

    var lang = document.getElementById("hfLanguage");
    var ddl = document.getElementById("ddlLanguage");

    if (lang && ddl) {
        ddl.value = lang.value || "en";
        changeLanguage(ddl.value);
    }
});

function downloadQR() {
    var canvas = document.querySelector("#qrcode canvas");
    var img = document.querySelector("#qrcode img");
    var dataUrl = canvas ? canvas.toDataURL("image/png") : (img ? img.src : "");

    if (!dataUrl) {
        alert("QR Code not generated!");
        return;
    }

    var a = document.createElement("a");
    a.href = dataUrl;
    a.download = "Campaign-QR.png";
    a.click();
}

function validateForm() {
    var fields = [
        "TxtFullName",
        "ddlPost",
        "TxtMobile",
        "TxtEmail",
        "TxtAddress",
        "TxtPoliticalParty",
        "TxtMunicipalityName",
        "TxtDistrict",
        "TxtState"
    ];

    var lang = document.getElementById("hfLanguage");
    var hi = lang && lang.value === "hi";

    for (var i = 0; i < fields.length; i++) {
        var field = document.getElementById(fields[i]);
        if (!field) {
            continue;
        }

        if (field.value.trim() === "") {
            alert(hi ? "कृपया सभी जानकारी भरें।" : "Please fill all details.");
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

    setText("formTitle", hi ? "हमारे अभियान से जुड़ें" : "Join Our Campaign");
    setText("formSubtitle", hi ? "अपनी जानकारी भरें" : "Fill Your Details");

    setText("lblName", hi ? "पूरा नाम" : "Full Name");
    setText("lblPost", hi ? "पद" : "Post");
    setText("lblMobile", hi ? "मोबाइल नंबर" : "Mobile Number");
    setText("lblEmail", hi ? "ईमेल" : "Email");
    setText("lblAddress", hi ? "पता" : "Address");
    setText("lblPoliticalParty", hi ? "राजनीतिक दल" : "Political Party");
    setText("lblMunicipality", hi ? "नगर निगम / नगर पालिका" : "Municipal Corporation / Municipal Council");
    setText("lblDistrict", hi ? "जिला" : "District");
    setText("lblState", hi ? "राज्य" : "State");
    setText("lblEventName", hi ? "कार्यक्रम का नाम" : "Event Name");
    setText("lblEventDate", hi ? "कार्यक्रम की तारीख" : "Event Date");
    setText("lblEventLocation", hi ? "कार्यक्रम का स्थान" : "Event Location");
    setText("lblEventState", hi ? "कार्यक्रम का राज्य" : "Event State");
    setText("lblConsent", hi ? "मैं अभियान के लिए पंजीकरण करने के लिए सहमत हूं।" : "I agree to register for the campaign.");

    setPlaceholder("TxtFullName", hi ? "अपना पूरा नाम दर्ज करें" : "Enter Full Name");
    setPlaceholder("TxtMobile", hi ? "मोबाइल नंबर दर्ज करें" : "Enter Mobile Number");
    setPlaceholder("TxtEmail", hi ? "ईमेल दर्ज करें" : "Enter Email");
    setPlaceholder("TxtAddress", hi ? "अपना पता दर्ज करें" : "Enter Address");
    setPlaceholder("TxtPoliticalParty", hi ? "राजनीतिक दल दर्ज करें" : "Enter Political Party");
    setPlaceholder("TxtMunicipalityName", hi ? "नगर निगम / नगर पालिका दर्ज करें" : "Enter Municipal Corporation / Municipal Council");
    setPlaceholder("TxtDistrict", hi ? "जिला दर्ज करें" : "Enter District");
    setPlaceholder("TxtState", hi ? "राज्य दर्ज करें" : "Enter State");

    var btn = document.getElementById("btnSubmit");
    if (btn) {
        btn.value = hi ? "पंजीकरण जमा करें" : "Submit Registration";
    }
}
