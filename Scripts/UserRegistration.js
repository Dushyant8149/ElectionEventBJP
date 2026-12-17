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

    var ddlState = document.getElementById("ddlState");
    if (ddlState) {
        ddlState.addEventListener("change", onStateChange);
    }

    var mobileInput = document.getElementById("TxtMobile");
    if (mobileInput) {
        var enforceTenDigits = function () {
            var cleaned = (mobileInput.value || "").replace(/\D/g, "").slice(0, 10);
            if (mobileInput.value !== cleaned) {
                mobileInput.value = cleaned;
            }
        };
        mobileInput.addEventListener("input", enforceTenDigits);
        mobileInput.addEventListener("paste", function () {
            window.setTimeout(enforceTenDigits, 0);
        });
        mobileInput.addEventListener("keydown", function (e) {
            if (e.ctrlKey || e.metaKey || e.altKey) return;
            var allowedKeys = ["Backspace", "Delete", "Tab", "ArrowLeft", "ArrowRight", "Home", "End", "Enter"];
            if (allowedKeys.indexOf(e.key) !== -1) return;
            if (!/^\d$/.test(e.key)) {
                e.preventDefault();
                return;
            }
            var hasSelection = mobileInput.selectionStart !== mobileInput.selectionEnd;
            if (!hasSelection && mobileInput.value.replace(/\D/g, "").length >= 10) {
                e.preventDefault();
            }
        });
        enforceTenDigits();
    }

    if (ddl) {
        ddl.value = activeLang;
        changeLanguage(activeLang);
    } else {
        if (ddlQr) {
            ddlQr.value = activeLang;
        }
        translateQRSection(activeLang);
    }
});

window.addEventListener("pageshow", function () {
    var ddlState = document.getElementById("ddlState");
    var hfDistrict = document.getElementById("hfDistrict");
    if (ddlState && ddlState.value) {
        populateDistricts(hfDistrict ? hfDistrict.value : "");
    }
});

function downloadQR() {
    var canvas = document.querySelector("#qrcode canvas");
    var img = document.querySelector("#qrcode img");
    var dataUrl = canvas ? canvas.toDataURL("image/png") : (img ? img.src : "");

    if (!dataUrl) {
        var lang = document.getElementById("hfLanguage");
        var storedLang = null;
        try {
            storedLang = window.localStorage.getItem("electionCampaignLanguage");
        } catch (e) { }
        var hi = storedLang ? storedLang === "hi" : (!lang || lang.value !== "en");
        alert(hi ? "क्यूआर कोड जनरेट नहीं हुआ!" : "QR Code not generated!");
        return;
    }

    var a = document.createElement("a");
    a.href = dataUrl;
    a.download = "Campaign-QR.png";
    a.click();
}

function populateDistricts(preserveDistrict) {
    var hfLang = document.getElementById("hfLanguage");
    var hi = !!(hfLang && hfLang.value === "hi");
    if (window.StateDistrictHelper) {
        window.StateDistrictHelper.populateDistricts({
            stateSelectId: "ddlState",
            districtSelectId: "ddlDistrict",
            hiddenDistrictId: "hfDistrict",
            preserveValue: preserveDistrict,
            isHindi: hi
        });
    }
}

function onStateChange() {
    var hfDistrict = document.getElementById("hfDistrict");
    if (hfDistrict) {
        hfDistrict.value = "";
    }
    populateDistricts("");
}

function syncSelectedDistrict() {
    var ddlDistrict = document.getElementById("ddlDistrict");
    var hfDistrict = document.getElementById("hfDistrict");
    if (hfDistrict) {
        hfDistrict.value = ddlDistrict ? ddlDistrict.value : "";
    }
}

function validateForm() {
    var lang = document.getElementById("hfLanguage");
    var hi = !lang || lang.value !== "en";

    var fullName = document.getElementById("TxtFullName");
    if (fullName && fullName.value.trim() === "") {
        alert(hi ? "कृपया अपना पूरा नाम दर्ज करें।" : "Please enter your full name.");
        fullName.focus();
        return false;
    }

    var mobile = document.getElementById("TxtMobile");
    if (mobile) {
        var digits = (mobile.value || "").replace(/\D/g, "").slice(0, 10);
        mobile.value = digits;
        if (digits === "") {
            alert(hi ? "कृपया अपना मोबाइल नंबर दर्ज करें।" : "Please enter your mobile number.");
            mobile.focus();
            return false;
        }
        if (!/^\d{10}$/.test(digits)) {
            alert(hi ? "कृपया सही 10 अंकों का मोबाइल नंबर दर्ज करें।" : "Please enter a valid 10-digit mobile number.");
            mobile.focus();
            return false;
        }
    }

    syncSelectedDistrict();
    return true;
}

function closeSuccessModal() {
    var modal = document.getElementById("pnlSuccessModal");
    if (modal) {
        modal.style.display = "none";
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
    setText("lnkBack", hi ? "मुख्य पृष्ठ पर वापस जाएँ" : "Back to Home Page");
}

var EVENT_NAME_HINDI_MAP = {
    "ek bar aur bjp": "एक बार और भाजपा",
    "population control rally": "जनसंख्या नियंत्रण रैली",
    "business networking meetup": "बिज़नेस नेटवर्किंग मीटअप",
    "nikay shankhnaad karyakarta sammelan": "निकाय शंखनाद कार्यकर्ता सम्मेलन",
    "senior citizens & samajik samman samaroh": "वरिष्ठ नागरिक एवं सामाजिक सम्मान समारोह",
    "digital campaign & social media workshop": "डिजिटल अभियान एवं सोशल मीडिया कार्यशाला",
    "pahad vikas jan chaupal": "पहाड़ विकास जन चौपाल",
    "vyapari samvad & vikas baithak": "व्यापारी संवाद एवं विकास बैठक",
    "swachh nagar sankalp abhiyan": "स्वच्छ नगर संकल्प अभियान",
    "nikay manifesto & booth review meet": "निकाय घोषणापत्र एवं बूथ समीक्षा बैठक",
    "mahila shakti nagar chaupal": "महिला शक्ति नगर चौपाल",
    "yuva nikay chetna yatra": "युवा निकाय चेतना यात्रा",
    "nagar vikas jan samvad": "नगर विकास जन संवाद",
    "ward booth sashaktikaran abhiyan": "वार्ड बूथ सशक्तिकरण अभियान",
    "development & security": "विकास एवं सुरक्षा",
    "vote chori muddah": "वोट चोरी मुद्दा",
    "raily": "रैली",
    "rally": "रैली",
    "bjp sabha": "भाजपा सभा",
    "bjp maha sabha": "भाजपा महासभा",
    "bjp event": "भाजपा कार्यक्रम",
    "testing": "परीक्षण कार्यक्रम",
    "test event": "परीक्षण कार्यक्रम"
};

var EVENT_WORD_HINDI_MAP = {
    "bjp": "भाजपा",
    "ek": "एक",
    "bar": "बार",
    "aur": "और",
    "population": "जनसंख्या",
    "control": "नियंत्रण",
    "rally": "रैली",
    "raily": "रैली",
    "business": "व्यापार",
    "networking": "नेटवर्किंग",
    "meetup": "मीटअप",
    "meeting": "बैठक",
    "meet": "बैठक",
    "baithak": "बैठक",
    "nikay": "निकाय",
    "shankhnaad": "शंखनाद",
    "karyakarta": "कार्यकर्ता",
    "sammelan": "सम्मेलन",
    "samaroh": "समारोह",
    "samvad": "संवाद",
    "yatra": "यात्रा",
    "chaupal": "चौपाल",
    "abhiyan": "अभियान",
    "sabha": "सभा",
    "maha": "महा",
    "vikas": "विकास",
    "nagar": "नगर",
    "pahad": "पहाड़",
    "jan": "जन",
    "vyapari": "व्यापारी",
    "swachh": "स्वच्छ",
    "sankalp": "संकल्प",
    "mahila": "महिला",
    "shakti": "शक्ति",
    "yuva": "युवा",
    "chetna": "चेतना",
    "ward": "वार्ड",
    "booth": "बूथ",
    "sashaktikaran": "सशक्तिकरण",
    "samajik": "सामाजिक",
    "samman": "सम्मान",
    "senior": "वरिष्ठ",
    "citizens": "नागरिक",
    "digital": "डिजिटल",
    "campaign": "अभियान",
    "social": "सोशल",
    "media": "मीडिया",
    "workshop": "कार्यशाला",
    "conference": "सम्मेलन",
    "manifesto": "घोषणापत्र",
    "review": "समीक्षा",
    "development": "विकास",
    "security": "सुरक्षा",
    "event": "कार्यक्रम",
    "program": "कार्यक्रम",
    "programme": "कार्यक्रम",
    "and": "और"
};

var eventNameHindiCache = {};

function translateEventNameToHindi(rawName) {
    var trimmed = (rawName || "").trim();
    if (!trimmed) return "";
    if (/[\u0900-\u097F]/.test(trimmed)) return trimmed;

    var key = trimmed.toLowerCase();
    if (Object.prototype.hasOwnProperty.call(EVENT_NAME_HINDI_MAP, key)) {
        return EVENT_NAME_HINDI_MAP[key];
    }
    if (Object.prototype.hasOwnProperty.call(eventNameHindiCache, key)) {
        return eventNameHindiCache[key];
    }

    var translatedWords = trimmed
        .replace(/&/g, " एवं ")
        .split(/\s+/)
        .map(function (token) {
            var clean = token.toLowerCase().replace(/^[^a-z0-9]+|[^a-z0-9]+$/g, "");
            if (clean && Object.prototype.hasOwnProperty.call(EVENT_WORD_HINDI_MAP, clean)) {
                return EVENT_WORD_HINDI_MAP[clean];
            }
            return token;
        });

    return translatedWords.join(" ").replace(/\s+/g, " ").trim();
}

function updateHeaderEventName(isHindi) {
    var hfEventName = document.getElementById("hfEventName");
    var hdrEventName = document.getElementById("hdrEventName");
    if (!hdrEventName) return;

    var rawName = (hfEventName && hfEventName.value ? hfEventName.value : hdrEventName.getAttribute("data-raw-name") || hdrEventName.innerText || "").trim();
    if (!hdrEventName.getAttribute("data-raw-name") && rawName) {
        hdrEventName.setAttribute("data-raw-name", rawName);
    }

    if (!isHindi) {
        hdrEventName.innerText = rawName;
        return;
    }

    var instantHindi = translateEventNameToHindi(rawName);
    hdrEventName.innerText = instantHindi;

    var key = rawName.toLowerCase();
    if (rawName &&
        !/[\u0900-\u097F]/.test(rawName) &&
        !Object.prototype.hasOwnProperty.call(EVENT_NAME_HINDI_MAP, key) &&
        !Object.prototype.hasOwnProperty.call(eventNameHindiCache, key) &&
        /[A-Za-z]/.test(instantHindi) &&
        typeof fetch === "function") {
        var apiUrl = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=en&tl=hi&dt=t&q=" +
            encodeURIComponent(rawName);
        fetch(apiUrl)
            .then(function (resp) { return resp.ok ? resp.json() : null; })
            .then(function (data) {
                if (!data || !data[0]) return;
                var translated = "";
                for (var i = 0; i < data[0].length; i++) {
                    translated += data[0][i][0] || "";
                }
                translated = translated.trim();
                if (!translated) return;
                eventNameHindiCache[key] = translated;
                var hidden = document.getElementById("hfLanguage");
                if (!hidden || hidden.value === "hi") {
                    hdrEventName.innerText = translated;
                }
            })
            .catch(function () { });
    }
}

function cancelRegistration(homeUrl) {
    var fallbackUrl = homeUrl || "Home.aspx";
    if (document.referrer && document.referrer.indexOf(window.location.origin) === 0 && window.history.length > 1) {
        window.history.back();
        return;
    }
    window.location.href = fallbackUrl;
}

function changeLanguage(lang) {
    var resolved = lang === "en" ? "en" : "hi";
    var hi = resolved === "hi";
    var hidden = document.getElementById("hfLanguage");

    if (hidden) {
        hidden.value = resolved;
    }

    var ddl = document.getElementById("ddlLanguage");
    if (ddl) {
        ddl.value = resolved;
    }

    var ddlQr = document.getElementById("ddlLanguageQR");
    if (ddlQr) {
        ddlQr.value = resolved;
    }

    try {
        window.localStorage.setItem("electionCampaignLanguage", resolved);
        window.localStorage.setItem("electionCampaignLanguageVersion", "3");
    } catch (e) { }

    var hfMode = document.getElementById("hfFormMode");
    var isAttendMode = !!(hfMode && hfMode.value === "attend");

    document.documentElement.lang = resolved;
    document.title = isAttendMode
        ? (hi ? "कार्यक्रम उपस्थिति" : "Event Attendance")
        : (hi ? "अभियान पंजीकरण" : "Campaign Registration");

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
    setText("formTitle", isAttendMode
        ? (hi ? "कार्यक्रम में उपस्थिति दर्ज करें" : "Mark Event Attendance")
        : (hi ? "हमारे अभियान से जुड़ें" : "Join Our Campaign"));
    setText("eventDetailsTitle", isAttendMode
        ? (hi ? "कार्यक्रम उपस्थिति विवरण" : "Event Attendance Details")
        : (hi ? "कार्यक्रम विवरण" : "Event Details"));
    setText("lblHeaderEventDate", hi ? "तारीख:" : "Date:");
    setText("lblHeaderEventTime", hi ? "समय:" : "Time:");
    setText("lblHeaderEventLocation", hi ? "स्थान:" : "Location:");
    setText("lblHeaderEventState", hi ? "राज्य:" : "State:");
    setText("formSubtitle", hi ? "उपयोगकर्ता विवरण" : "User Details");
    updateHeaderEventName(hi);

    var hfEventState = document.getElementById("hfEventState");
    var valHeaderEventState = document.getElementById("valHeaderEventState");
    if (hfEventState && valHeaderEventState) {
        var rawState = (hfEventState.value || "").trim();
        if (hi) {
            if (rawState === "Uttarakhand") valHeaderEventState.innerText = "उत्तराखंड";
            else if (rawState === "Uttar Pradesh") valHeaderEventState.innerText = "उत्तर प्रदेश";
            else valHeaderEventState.innerText = rawState;
        } else {
            valHeaderEventState.innerText = rawState;
        }
    }

    var ddlPost = document.getElementById("ddlPost");
    if (ddlPost && ddlPost.options) {
        var postLabels = {
            "": hi ? "पद चुनें" : "Select Post",
            "Mayor": hi ? "महापौर" : "Mayor",
            "Chairman": hi ? "अध्यक्ष" : "Chairman",
            "Councillor": hi ? "पार्षद" : "Councillor",
            "Member": hi ? "सदस्य" : "Member",
            "Other": hi ? "अन्य" : "Other",
            "None": hi ? "कोई नहीं" : "None"
        };
        for (var i = 0; i < ddlPost.options.length; i++) {
            var opt = ddlPost.options[i];
            if (Object.prototype.hasOwnProperty.call(postLabels, opt.value)) {
                opt.text = postLabels[opt.value];
            }
        }
    }

    if (window.StateDistrictHelper) {
        window.StateDistrictHelper.translateStateOptions("ddlState", hi);
    }

    var hfDistrict = document.getElementById("hfDistrict");
    var ddlDistrict = document.getElementById("ddlDistrict");
    var selectedDistrict = (ddlDistrict && ddlDistrict.value) || (hfDistrict && hfDistrict.value) || "";
    populateDistricts(selectedDistrict);

    setText("lblName", hi ? "पूरा नाम" : "Full Name");
    setText("lblPost", hi ? "पद" : "Post");
    setText("lblMobile", hi ? "मोबाइल नंबर" : "Mobile Number");
    setText("lblEmail", hi ? "ईमेल" : "Email");
    setText("lblAddress", hi ? "पता" : "Address");
    setText("lblState", hi ? "राज्य" : "State");
    setText("lblDistrict", hi ? "जिला" : "District");
    setText("lblConsent", isAttendMode
        ? (hi ? "मैं इस कार्यक्रम में अपनी उपस्थिति दर्ज करने के लिए सहमत हूं।" : "I confirm my attendance for this event.")
        : (hi ? "मैं अभियान के लिए पंजीकरण करने के लिए सहमत हूं।" : "I agree to register for the campaign."));

    setPlaceholder("TxtFullName", hi ? "अपना पूरा नाम दर्ज करें" : "Enter Full Name");
    setPlaceholder("TxtMobile", hi ? "10 अंकों का मोबाइल नंबर दर्ज करें" : "Enter 10-digit Mobile Number");
    setPlaceholder("TxtEmail", hi ? "ईमेल दर्ज करें" : "Enter Email");
    setPlaceholder("TxtAddress", hi ? "अपना पता दर्ज करें" : "Enter Address");

    var hfOutcome = document.getElementById("hfAttendanceOutcome");
    var outcome = hfOutcome ? hfOutcome.value : "registered";
    var successText;
    if (outcome === "marked_attended") {
        successText = hi
            ? "आपकी उपस्थिति सफलतापूर्वक दर्ज हो गई है।"
            : "Your attendance has been marked successfully.";
    } else if (outcome === "already_attended") {
        successText = hi
            ? "आपकी उपस्थिति इस कार्यक्रम के लिए पहले से दर्ज है।"
            : "Your attendance is already marked for this event.";
    } else if (outcome === "registered_and_attended") {
        successText = hi
            ? "आपका पंजीकरण और उपस्थिति सफलतापूर्वक दर्ज हो गई है।"
            : "Your registration and attendance have been completed successfully.";
    } else {
        successText = hi
            ? "आपका पंजीकरण सफलतापूर्वक पूरा हो गया है।"
            : "Your registration has been completed successfully.";
    }

    setText("successModalTitle", hi ? "🙏 धन्यवाद!" : "🙏 Thank You!");
    setText("successModalBody", successText);
    setText("btnSuccessOk", hi ? "ठीक है" : "OK");
    setText("btnSuccessHome", hi ? "मुख्य पृष्ठ पर जाएँ" : "Go to Home");

    var message = document.getElementById("lblMessage");
    if (message && message.innerText) {
        var msgText = message.innerText.trim();
        if (msgText === "Registration Submitted Successfully!" || msgText === "आपका पंजीकरण सफलतापूर्वक हो गया है!") {
            message.innerText = hi ? "आपका पंजीकरण सफलतापूर्वक हो गया है!" : "Registration Submitted Successfully!";
        } else if (msgText === "Please accept registration consent." || msgText === "कृपया पंजीकरण के लिए सहमति दें।") {
            message.innerText = hi ? "कृपया पंजीकरण के लिए सहमति दें।" : "Please accept registration consent.";
        } else if (msgText === "Invalid Event ID. Please scan the event QR Code again." || msgText === "अमान्य कार्यक्रम आईडी। कृपया कार्यक्रम का क्यूआर कोड फिर से स्कैन करें।") {
            message.innerText = hi ? "अमान्य कार्यक्रम आईडी। कृपया कार्यक्रम का क्यूआर कोड फिर से स्कैन करें।" : "Invalid Event ID. Please scan the event QR Code again.";
        } else if (msgText === "Please enter Full Name and Mobile Number." || msgText === "कृपया पूरा नाम और मोबाइल नंबर दर्ज करें।") {
            message.innerText = hi ? "कृपया पूरा नाम और मोबाइल नंबर दर्ज करें।" : "Please enter Full Name and Mobile Number.";
        } else if (msgText === "Please enter a valid 10-digit mobile number." || msgText === "कृपया सही 10 अंकों का मोबाइल नंबर दर्ज करें।") {
            message.innerText = hi ? "कृपया सही 10 अंकों का मोबाइल नंबर दर्ज करें।" : "Please enter a valid 10-digit mobile number.";
        } else if (msgText === "This event is no longer available or has been deleted." || msgText === "यह कार्यक्रम अब उपलब्ध नहीं है या हटा दिया गया है।") {
            message.innerText = hi ? "यह कार्यक्रम अब उपलब्ध नहीं है या हटा दिया गया है।" : "This event is no longer available or has been deleted.";
        } else if (hi && msgText.indexOf("Registration Error: ") === 0) {
            message.innerText = "पंजीकरण त्रुटि: " + msgText.substring("Registration Error: ".length);
        } else if (!hi && msgText.indexOf("पंजीकरण त्रुटि: ") === 0) {
            message.innerText = "Registration Error: " + msgText.substring("पंजीकरण त्रुटि: ".length);
        }
    }

    var btn = document.getElementById("btnSubmit");
    if (btn) {
        btn.value = isAttendMode
            ? (hi ? "उपस्थिति दर्ज करें" : "Mark Attendance")
            : (hi ? "पंजीकरण जमा करें" : "Submit Registration");
    }

    var cancelBtn = document.getElementById("btnCancel");
    if (cancelBtn) {
        cancelBtn.innerText = hi ? "रद्द करें" : "Cancel";
    }
}
