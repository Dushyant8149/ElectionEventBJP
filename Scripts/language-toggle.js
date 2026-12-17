(function () {
    "use strict";

    var storageKey = "electionCampaignLanguage";
    var storageVersionKey = "electionCampaignLanguageVersion";
    var storageVersion = "3";
    var originalPageTitle = document.title;

    function ensureDefaultLanguage() {
        try {
            if (window.localStorage.getItem(storageVersionKey) !== storageVersion) {
                window.localStorage.setItem(storageKey, "hi");
                window.localStorage.setItem(storageVersionKey, storageVersion);
            }
        } catch (e) { }
    }
    var translations = {
        "Language": "भाषा",
        "Election Campaign Admin": "चुनाव अभियान प्रशासन",
        "BJP Nikay Prakoshth, Uttarakhand | Nikay Shankhnaad": "भाजपा निकाय प्रकोष्ठ, उत्तराखंड | निकाय शंखनाद",
        "Create Campaign Event": "अभियान कार्यक्रम बनाएँ",
        "Home": "होम",
        "Login": "लॉगिन",
        "Events": "कार्यक्रम",
        "Contact Us": "संपर्क करें",
        "Scan & Register": "स्कैन करें और पंजीकरण करें",
        "Register Now": "अभी पंजीकरण करें",
        "Join WhatsApp Group": "व्हाट्सऐप समूह से जुड़ें",
        "Join Now": "अभी जुड़ें",
        "Upcoming Events": "आगामी कार्यक्रम",
        "Latest Events": "नवीनतम कार्यक्रम",
        "View Events": "कार्यक्रम देखें",
        "Join & Support": "जुड़ें और सहयोग करें",
        "Get Involved": "अभियान से जुड़ें",
        "EVENTS & PROGRAMMES": "कार्यक्रम और आयोजन",
        "View All Events": "सभी कार्यक्रम देखें",
        "Event Poster": "कार्यक्रम का पोस्टर",
        "Event": "कार्यक्रम",
        "View Event Details": "कार्यक्रम का विवरण देखें",
        "No Upcoming Events": "कोई आगामी कार्यक्रम नहीं",
        "Upcoming campaign events will appear here.": "आगामी अभियान कार्यक्रम यहाँ दिखाई देंगे।",
        "Follow Us": "हमसे जुड़ें",
        "All Rights Reserved.": "सर्वाधिकार सुरक्षित।",
        "Open navigation": "नेविगेशन खोलें",
        "Main navigation": "मुख्य नेविगेशन",
        "Quick links": "त्वरित लिंक",
        "Nikay Shankhnaad campaign": "निकाय शंखनाद अभियान",
        "View event details": "कार्यक्रम का विवरण देखें",
        "BJP Uttarakhand home": "भाजपा उत्तराखंड होम",
        "BJP lotus emblem": "भाजपा का कमल चिह्न",
        "Facebook": "फेसबुक",
        "YouTube": "यूट्यूब",
        "Instagram": "इंस्टाग्राम",
        "Dashboard": "डैशबोर्ड",
        "Welcome to your Campaign Management Portal.": "आपके अभियान प्रबंधन पोर्टल में आपका स्वागत है।",
        "Total Events": "कुल कार्यक्रम",
        "All campaign events": "अभियान के सभी कार्यक्रम",
        "Active Events": "सक्रिय कार्यक्रम",
        "Currently active": "वर्तमान में सक्रिय",
        "Upcoming Events": "आगामी कार्यक्रम",
        "Scheduled events": "निर्धारित कार्यक्रम",
        "Completed Events": "पूर्ण कार्यक्रम",
        "Past events": "पिछले कार्यक्रम",
        "Registration Activity": "पंजीकरण गतिविधि",
        "Registration overview": "पंजीकरण का अवलोकन",
        "Overview": "अवलोकन",
        "Registration analytics": "पंजीकरण विश्लेषण",
        "Registration chart will appear here once registration data is connected.": "पंजीकरण डेटा जुड़ने पर यहाँ पंजीकरण चार्ट दिखाई देगा।",
        "Quick Actions": "त्वरित कार्य",
        "Frequently used features": "अक्सर उपयोग की जाने वाली सुविधाएँ",
        "Create Event": "कार्यक्रम बनाएँ",
        "Manage campaign events": "अभियान कार्यक्रम प्रबंधित करें",
        "Generate QR Code": "क्यूआर कोड बनाएँ",
        "Create a registration QR": "पंजीकरण के लिए क्यूआर कोड बनाएँ",
        "WhatsApp Broadcast": "व्हाट्सऐप प्रसारण",
        "Manage campaign communication": "अभियान संचार प्रबंधित करें",
        "Recent Events": "हाल के कार्यक्रम",
        "Latest campaign events": "अभियान के नवीनतम कार्यक्रम",
        "View All": "सभी देखें",
        "No events found.": "कोई कार्यक्रम नहीं मिला।",
        "Search by event name, location or state...": "कार्यक्रम के नाम, स्थान या राज्य से खोजें...",
        "Filter events by status": "स्थिति के अनुसार कार्यक्रम छाँटें",
        "All Status": "सभी स्थितियाँ",
        "Active": "सक्रिय",
        "Inactive": "निष्क्रिय",
        "Event Name": "कार्यक्रम का नाम",
        "Location": "स्थान",
        "State": "राज्य",
        "Event Date": "कार्यक्रम की तारीख",
        "Start Time": "शुरू होने का समय",
        "Status": "स्थिति",
        "No events match your search.": "आपकी खोज से मेल खाने वाला कोई कार्यक्रम नहीं मिला।",
        "MAIN MENU": "मुख्य मेनू",
        "Public Home": "सार्वजनिक होम पेज",
        "States & Locations": "राज्य और स्थान",
        "REGISTRATION": "पंजीकरण",
        "Registration Forms": "पंजीकरण फ़ॉर्म",
        "QR Code Management": "क्यूआर कोड प्रबंधन",
        "Registrations": "पंजीकरण",
        "Check-in / Scanner": "चेक-इन / स्कैनर",
        "COMMUNICATION": "संचार",
        "ADMINISTRATION": "प्रशासन",
        "Reports": "रिपोर्ट",
        "Admin Users": "व्यवस्थापक उपयोगकर्ता",
        "Settings": "सेटिंग्स",
        "Election Campaign": "चुनाव अभियान",
        "Campaign Management Portal": "अभियान प्रबंधन पोर्टल",
        "Toggle Sidebar": "साइडबार टॉगल करें",
        "Notifications": "सूचनाएँ",
        "Admin": "व्यवस्थापक",
        "Super Admin": "मुख्य व्यवस्थापक",
        "BJP – Bharatiya Janata Party": "भाजपा – भारतीय जनता पार्टी",
        "Nikay Prakoshth, Uttarakhand": "निकाय प्रकोष्ठ, उत्तराखंड",
        "BJP Logo": "भाजपा का लोगो",
        "Uttarakhand Skyline": "उत्तराखंड की रूपरेखा",
        "Empowered Local Bodies": "सशक्त स्थानीय निकाय",
        "Developed Uttarakhand": "विकसित उत्तराखंड",
        "Search by event name...": "कार्यक्रम के नाम से खोजें...",
        "Search, filter and manage your campaign events.": "अपने अभियान कार्यक्रम खोजें, छाँटें और प्रबंधित करें।",
        "Events Management": "कार्यक्रम प्रबंधन",
        "Create, manage and monitor your campaign events.": "अपने अभियान कार्यक्रम बनाएँ, प्रबंधित करें और उन पर नज़र रखें।",
        "All Events": "सभी कार्यक्रम",
        "Poster": "पोस्टर",
        "Time": "समय",
        "Actions": "कार्रवाई",
        "Showing the first 5 events.": "पहले 5 कार्यक्रम दिखाए जा रहे हैं।",
        "In Focus": "विशेष कार्यक्रम",
        "Explore the latest campaign events.": "अभियान के नवीनतम कार्यक्रम देखें।",
        "Previous events": "पिछले कार्यक्रम",
        "Next events": "अगले कार्यक्रम",
        "Browse and explore all campaign events, programs, and community activities.": "अभियान के सभी कार्यक्रमों और सामुदायिक गतिविधियों को देखें।",
        "Event summary": "कार्यक्रम सारांश",
        "All Campaign Events": "अभियान के सभी कार्यक्रम",
        "Search, filter, and view event details.": "कार्यक्रम खोजें, छाँटें और उनका विवरण देखें।",
        "Search by event name, location, state...": "कार्यक्रम के नाम, स्थान या राज्य से खोजें...",
        "Search events": "कार्यक्रम खोजें",
        "Filter events by status": "स्थिति के अनुसार कार्यक्रम छाँटें",
        "Upcoming": "आगामी",
        "Scheduled": "निर्धारित",
        "Completed": "पूर्ण",
        "Published": "प्रकाशित",
        "Draft": "मसौदा",
        "Cancelled": "रद्द",
        "All States": "सभी राज्य",
        "Filter events by state": "राज्य के अनुसार कार्यक्रम छाँटें",
        "Sort events": "कार्यक्रम क्रमबद्ध करें",
        "Newest First": "नवीनतम पहले",
        "Oldest First": "सबसे पुराने पहले",
        "Name A-Z": "नाम A-Z क्रम में",
        "Choose event layout": "कार्यक्रम लेआउट चुनें",
        "Grid view": "ग्रिड दृश्य",
        "List view": "सूची दृश्य",
        "Latest events first": "नवीनतम कार्यक्रम पहले",
        "No matching events found": "कोई मेल खाता कार्यक्रम नहीं मिला",
        "Try changing your search text or status filter.": "अपनी खोज या स्थिति फ़िल्टर बदलकर देखें।",
        "Event pages": "कार्यक्रम पृष्ठ",
        "QR Code Management": "क्यूआर कोड प्रबंधन",
        "Create and manage event registration QR codes.": "कार्यक्रम पंजीकरण के लिए क्यूआर कोड बनाएँ और प्रबंधित करें।",
        "Enter Event Name": "कार्यक्रम का नाम दर्ज करें",
        "Enter Event Location": "कार्यक्रम का स्थान दर्ज करें",
        "Generated QR Code": "तैयार क्यूआर कोड",
        "Welcome to SBJP Dashboard!": "एसबीजेपी डैशबोर्ड में आपका स्वागत है!",
        "Dashboard Overview": "डैशबोर्ड का अवलोकन",
        "Total Member": "कुल सदस्य",
        "Party Worker": "पार्टी कार्यकर्ता",
        "Party Member": "पार्टी सदस्य",
        "Recent Activity": "हाल की गतिविधि",
        "Welcome to SBJP Application.": "एसबीजेपी एप्लिकेशन में आपका स्वागत है।",
        "Dashboard is ready to use.": "डैशबोर्ड उपयोग के लिए तैयार है।",
        "Manage your users and application activities.": "अपने उपयोगकर्ताओं और एप्लिकेशन गतिविधियों का प्रबंधन करें।",
        "Send WhatsApp Message & Attachment (Free)": "व्हाट्सऐप संदेश और अटैचमेंट भेजें (निःशुल्क)",
        "Mobile Number(s)": "मोबाइल नंबर",
        "Message Text": "संदेश का पाठ",
        "Hindi Translation:": "हिंदी अनुवाद:",
        "Prepare Free WhatsApp Links": "निःशुल्क व्हाट्सऐप लिंक तैयार करें",
        "Open WhatsApp & Select Contact": "व्हाट्सऐप खोलें और संपर्क चुनें",
        "Access Token": "एक्सेस टोकन",
        "Graph API Version": "ग्राफ एपीआई संस्करण",
        "Add a new campaign event with details, media and publishing options.": "जानकारी, मीडिया और प्रकाशन विकल्पों के साथ नया अभियान कार्यक्रम जोड़ें।",
        "Back to Events": "कार्यक्रमों पर वापस जाएँ",
        "New Event": "नया कार्यक्रम",
        "Event Information": "कार्यक्रम की जानकारी",
        "Enter the basic details about your campaign event.": "अपने अभियान कार्यक्रम का मूल विवरण दर्ज करें।",
        "Event Title": "कार्यक्रम का शीर्षक",
        "Enter event title": "कार्यक्रम का शीर्षक दर्ज करें",
        "Event Description": "कार्यक्रम का विवरण",
        "Write a detailed description about the event...": "कार्यक्रम का विस्तृत विवरण लिखें...",
        "Start Time": "शुरू होने का समय",
        "End Time": "समाप्ति का समय",
        "Event Location / Venue": "कार्यक्रम का स्थान / स्थल",
        "Enter event location / address": "कार्यक्रम का स्थान / पता दर्ज करें",
        "Enter state": "राज्य दर्ज करें",
        "Event Status": "कार्यक्रम की स्थिति",
        "Required fields": "आवश्यक फ़ील्ड",
        "Media & Social Platforms": "मीडिया और सोशल प्लेटफ़ॉर्म",
        "Upload event media and choose where to publish it.": "कार्यक्रम मीडिया अपलोड करें और प्रकाशन प्लेटफ़ॉर्म चुनें।",
        "Media Type": "मीडिया का प्रकार",
        "Upload Event Media": "कार्यक्रम मीडिया अपलोड करें",
        "Drag & drop your media here, or click to browse": "मीडिया यहाँ खींचकर छोड़ें या ब्राउज़ करने के लिए क्लिक करें",
        "JPG, JPEG, PNG, WEBP or MP4 (Maximum 20 MB)": "JPG, JPEG, PNG, WEBP या MP4 (अधिकतम 20 MB)",
        "Choose File": "फ़ाइल चुनें",
        "Social Media Platforms": "सोशल मीडिया प्लेटफ़ॉर्म",
        "Select the platforms where this event should be shared.": "वे प्लेटफ़ॉर्म चुनें जहाँ यह कार्यक्रम साझा किया जाएगा।",
        "Facebook platform selection": "फेसबुक प्लेटफ़ॉर्म चयन",
        "Instagram platform selection": "इंस्टाग्राम प्लेटफ़ॉर्म चयन",
        "Connected account selection can be added when the social account integration is configured.": "सोशल अकाउंट एकीकरण सेट होने पर कनेक्टेड अकाउंट चयन जोड़ा जा सकता है।",
        "Publishing": "प्रकाशन",
        "Choose whether to save as draft, schedule, or save as published.": "मसौदे के रूप में सहेजें, समय निर्धारित करें या प्रकाशित करें।",
        "Schedule Date & Time": "प्रकाशन की तारीख और समय निर्धारित करें",
        "Required only when you choose Schedule Event.": "केवल कार्यक्रम निर्धारित करने पर आवश्यक।",
        "How publishing works": "प्रकाशन कैसे काम करता है",
        "Save Draft": "मसौदा सहेजें",
        "Save this event without scheduling.": "बिना समय निर्धारित किए कार्यक्रम सहेजें।",
        "Schedule Event": "कार्यक्रम निर्धारित करें",
        "Choose a future date and time to schedule it.": "कार्यक्रम निर्धारित करने के लिए भविष्य की तारीख और समय चुनें।",
        "Save Event": "कार्यक्रम सहेजें",
        "Save the event with Published status.": "कार्यक्रम को प्रकाशित स्थिति में सहेजें।",
        "Clear": "साफ़ करें",
        "Event Details": "कार्यक्रम का विवरण",
        "Breadcrumb": "ब्रेडक्रंब",
        "Campaign Posts Management": "अभियान पोस्ट प्रबंधन",
        "Create Campaign Post": "अभियान पोस्ट बनाएँ",
        "Post Title / Headline": "पोस्ट का शीर्षक / हेडलाइन",
        "Post title is required": "पोस्ट का शीर्षक आवश्यक है",
        "Post Caption / Message": "पोस्ट कैप्शन / संदेश",
        "Image": "छवि",
        "Video": "वीडियो",
        "New Post": "नई पोस्ट",
        "Enter a catchy title": "आकर्षक शीर्षक दर्ज करें",
        "Write your campaign message...": "अपने अभियान का संदेश लिखें...",
        "Upload Poster / Media": "पोस्टर / मीडिया अपलोड करें",
        "Schedule Date & Time (Optional)": "तारीख और समय निर्धारित करें (वैकल्पिक)",
        "Post Preview": "पोस्ट का पूर्वावलोकन",
        "No media selected": "कोई मीडिया नहीं चुना गया",
        "Like": "पसंद करें",
        "Comment": "टिप्पणी करें",
        "Share": "साझा करें",
        "This is a preview of how your post will look on Facebook.": "यह फेसबुक पर आपकी पोस्ट कैसी दिखेगी, उसका पूर्वावलोकन है।",
        "All Status": "सभी स्थितियाँ",
        "Search by title...": "शीर्षक से खोजें...",
        "View": "देखें",
        "Edit": "संपादित करें",
        "Delete": "हटाएँ",
        "No campaign posts found": "कोई अभियान पोस्ट नहीं मिली",
        "Create your first post from the left panel!": "बाएँ पैनल से अपनी पहली पोस्ट बनाएँ!",
        "भाषा": "Language",
        "Page Title": "पृष्ठ शीर्षक",
        "BJP Nikay Prakoshth, Uttarakhand": "भाजपा निकाय प्रकोष्ठ, उत्तराखंड",
        "Nikay Shankhnaad": "निकाय शंखनाद",
        "Events Management": "कार्यक्रम प्रबंधन",
        "Create, manage and monitor your campaign events.": "अपने अभियान कार्यक्रम बनाएँ, प्रबंधित करें और उनकी निगरानी करें।",
        "Search, filter and manage your campaign events.": "अपने अभियान कार्यक्रम खोजें, छाँटें और प्रबंधित करें।",
        "Search by event name...": "कार्यक्रम के नाम से खोजें...",
        "Poster": "पोस्टर",
        "Actions": "कार्रवाई",
        "Showing the first 5 events.": "पहले 5 कार्यक्रम दिखाए जा रहे हैं।",
        "In Focus": "विशेष कार्यक्रम",
        "Explore the latest campaign events.": "अभियान के नवीनतम कार्यक्रम देखें।",
        "Browse and explore all campaign events, programs, and community activities.": "अभियान के सभी कार्यक्रमों और सामुदायिक गतिविधियों को देखें।",
        "Search, filter, and view event details.": "कार्यक्रम खोजें, छाँटें और उनका विवरण देखें।",
        "Search by event name, location, state...": "कार्यक्रम के नाम, स्थान या राज्य से खोजें...",
        "All States": "सभी राज्य",
        "Filter events by state": "राज्य के अनुसार कार्यक्रम छाँटें",
        "Sort events": "कार्यक्रम क्रमबद्ध करें",
        "Name A-Z": "नाम A से Z तक",
        "Grid view": "ग्रिड दृश्य",
        "List view": "सूची दृश्य",
        "Latest events first": "नवीनतम कार्यक्रम पहले",
        "No matching events found": "कोई मेल खाता कार्यक्रम नहीं मिला",
        "Try changing your search text or status filter.": "अपनी खोज या स्थिति फ़िल्टर बदलकर देखें।",
        "Event pages": "कार्यक्रम पृष्ठ",
        "Create and manage event registration QR codes.": "कार्यक्रम पंजीकरण के लिए क्यूआर कोड बनाएँ और प्रबंधित करें।",
        "Enter Event Name": "कार्यक्रम का नाम दर्ज करें",
        "Enter Event Location": "कार्यक्रम का स्थान दर्ज करें",
        "Generated QR Code": "तैयार क्यूआर कोड",
        "Welcome to SBJP Dashboard!": "एसबीजेपी डैशबोर्ड में आपका स्वागत है!",
        "Dashboard Overview": "डैशबोर्ड का अवलोकन",
        "Total Member": "कुल सदस्य",
        "Party Worker": "पार्टी कार्यकर्ता",
        "Party Member": "पार्टी सदस्य",
        "Welcome to SBJP Application.": "एसबीजेपी एप्लिकेशन में आपका स्वागत है।",
        "Dashboard is ready to use.": "डैशबोर्ड उपयोग के लिए तैयार है।",
        "Manage your users and application activities.": "अपने उपयोगकर्ताओं और एप्लिकेशन गतिविधियों का प्रबंधन करें।",
        "Send WhatsApp Message & Attachment (Free)": "व्हाट्सऐप संदेश और फ़ाइलें निःशुल्क भेजें",
        "Upload an Excel file (.xls / .xlsx) with": "नाम और मोबाइल नंबर वाले Excel (.xls / .xlsx) फ़ाइल अपलोड करें।",
        "Name": "नाम",
        "Mobile Number(s)": "मोबाइल नंबर",
        "MobileNumber": "मोबाइल नंबर",
        "Message Text": "संदेश",
        "Hindi Translation:": "हिंदी अनुवाद:",
        "Prepare Free WhatsApp Links": "निःशुल्क व्हाट्सऐप लिंक तैयार करें",
        "Open WhatsApp & Select Contact": "व्हाट्सऐप खोलें और संपर्क चुनें",
        "Access Token": "एक्सेस टोकन",
        "Graph API Version": "ग्राफ एपीआई संस्करण",
        "Enter contact name (optional)": "संपर्क का नाम दर्ज करें (वैकल्पिक)",
        "Enter your message (optional if sending an attachment only)": "अपना संदेश लिखें (केवल फ़ाइल भेजने पर वैकल्पिक)",
        "Leave blank for direct message + attachment": "सीधा संदेश और फ़ाइल भेजने के लिए खाली छोड़ें",
        "Filter events by status": "स्थिति के अनुसार कार्यक्रम छाँटें",
        "Upcoming": "आगामी",
        "Scheduled": "निर्धारित",
        "Completed": "पूर्ण",
        "Published": "प्रकाशित",
        "Draft": "मसौदा",
        "Cancelled": "रद्द",
        "Previous page": "पिछला पृष्ठ",
        "Next page": "अगला पृष्ठ",
        "State": "राज्य",
        "Location": "स्थान",
        "Time": "समय",
        "View All Events": "सभी कार्यक्रम देखें",
        "All Campaign Events": "अभियान के सभी कार्यक्रम",
        "Schedule Date & Time": "तारीख और समय निर्धारित करें",
        "Event Title": "कार्यक्रम का शीर्षक",
        "Enter event title": "कार्यक्रम का शीर्षक दर्ज करें",
        "Write a detailed description about the event...": "कार्यक्रम का विस्तृत विवरण लिखें...",
        "End Time": "समाप्ति का समय",
        "Enter event location / address": "कार्यक्रम का स्थान / पता दर्ज करें",
        "Enter state": "राज्य दर्ज करें",
        "How publishing works": "प्रकाशन की प्रक्रिया",
        "Facebook": "फेसबुक",
        "Instagram": "इंस्टाग्राम",
        "X": "एक्स",
        "Create Event": "कार्यक्रम बनाएँ",
        "Registration Forms": "पंजीकरण फ़ॉर्म",
        "Check-in / Scanner": "चेक-इन / स्कैनर",
        "Public Home": "मुख्य वेबसाइट",
        "States & Locations": "राज्य और स्थान",
        "BJP – Bharatiya Janata Party": "भाजपा – भारतीय जनता पार्टी",
        "Nikay Prakoshth, Uttarakhand": "निकाय प्रकोष्ठ, उत्तराखंड",
        "Empowered Local Bodies": "सशक्त स्थानीय निकाय",
        "Developed Uttarakhand": "विकसित उत्तराखंड",
        "All Rights Reserved.": "सर्वाधिकार सुरक्षित।",
        "No media uploaded.": "कोई मीडिया अपलोड नहीं किया गया है।",
        "Current event media": "कार्यक्रम का वर्तमान मीडिया",
        "Publish on Facebook": "फेसबुक पर प्रकाशित करें",
        "Publish on Instagram": "इंस्टाग्राम पर प्रकाशित करें",
        "Your Event Title": "आपके कार्यक्रम का शीर्षक",
        "Your event description will appear here.": "आपके कार्यक्रम का विवरण यहाँ दिखाई देगा।",
        "Event location": "कार्यक्रम का स्थान",
        "Select event date": "कार्यक्रम की तारीख चुनें",
        "Event Date": "कार्यक्रम की तारीख",
        "Start time": "शुरू होने का समय",
        "Event Time": "कार्यक्रम का समय",
        "Drag & drop an image here, or click to browse": "छवि यहाँ खींचकर छोड़ें या ब्राउज़ करने के लिए क्लिक करें",
        "Drag & drop a video here, or click to browse": "वीडियो यहाँ खींचकर छोड़ें या ब्राउज़ करने के लिए क्लिक करें",
        "MP4 video (Maximum 20 MB)": "MP4 वीडियो (अधिकतम 20 MB)",
        "JPG, JPEG, PNG, WEBP (Maximum 20 MB)": "JPG, JPEG, PNG, WEBP (अधिकतम 20 MB)",
        "Please select an MP4 video file.": "कृपया MP4 वीडियो फ़ाइल चुनें।",
        "Please select a JPG, JPEG, PNG or WEBP image.": "कृपया JPG, JPEG, PNG या WEBP छवि चुनें।",
        "File size must not exceed 20 MB.": "फ़ाइल का आकार 20 MB से अधिक नहीं होना चाहिए।",
        "Selected event media preview": "चुने गए कार्यक्रम मीडिया का पूर्वावलोकन",
        "Show fewer": "कम दिखाएँ",
        "View all events": "सभी कार्यक्रम देखें",
        "Showing all matching events.": "खोज से मेल खाने वाले सभी कार्यक्रम दिखाए जा रहे हैं।",
        "No events to show.": "दिखाने के लिए कोई कार्यक्रम नहीं है।",
        "Events View All: required section was not found.": "कार्यक्रमों का 'सभी देखें' अनुभाग नहीं मिला।",
        "Events Back to In Focus: required section was not found.": "विशेष कार्यक्रम अनुभाग पर वापस जाने का लिंक नहीं मिला।",
        "Event summary": "कार्यक्रम सारांश",
        "Page": "पृष्ठ",
        "Go to event group": "कार्यक्रम समूह पर जाएँ",
        "Untitled Event": "बिना शीर्षक का कार्यक्रम",
        "Poster not found": "पोस्टर नहीं मिला",
        "Poster unavailable": "पोस्टर उपलब्ध नहीं है",
        "Explore this campaign event and stay updated with the latest information.": "इस अभियान कार्यक्रम की जानकारी देखें और नवीनतम अपडेट प्राप्त करें।",
        "Your campaign message will appear here.": "आपका अभियान संदेश यहाँ दिखाई देगा।",
        "Your post title": "आपकी पोस्ट का शीर्षक",
        "Edit Mode": "संपादन मोड",
        "Publish Now": "अभी प्रकाशित करें",
        "Update & Publish": "अपडेट करें और प्रकाशित करें",
        "Please enter Post Title.": "कृपया पोस्ट का शीर्षक दर्ज करें।",
        "Please enter Post Caption.": "कृपया पोस्ट का कैप्शन दर्ज करें।",
        "Caption cannot exceed 1000 characters.": "कैप्शन 1000 अक्षरों से अधिक नहीं होना चाहिए।",
        "Invalid Post ID.": "पोस्ट आईडी अमान्य है।",
        "Please select both Schedule Date and Time.": "कृपया निर्धारित करने की तारीख और समय दोनों चुनें।",
        "Invalid schedule date or time.": "निर्धारित तारीख या समय अमान्य है।",
        "Schedule date and time must be in the future.": "निर्धारित तारीख और समय भविष्य के होने चाहिए।",
        "Only JPG, JPEG, PNG, WEBP images or MP4 videos are allowed.": "केवल JPG, JPEG, PNG, WEBP छवियाँ या MP4 वीडियो स्वीकार्य हैं।",
        "You selected Image. Please upload an image file.": "आपने छवि चुनी है। कृपया छवि फ़ाइल अपलोड करें।",
        "You selected Video. Please upload an MP4 file.": "आपने वीडियो चुना है। कृपया MP4 फ़ाइल अपलोड करें।",
        "File size cannot exceed 20 MB.": "फ़ाइल का आकार 20 MB से अधिक नहीं हो सकता।",
        "Please enter a valid Event Date.": "कृपया कार्यक्रम की मान्य तारीख दर्ज करें।",
        "Please select Event State.": "कृपया कार्यक्रम का राज्य चुनें।",
        "Please create QR Code first.": "कृपया पहले क्यूआर कोड बनाएँ।",
        "A valid event ID is required.": "कार्यक्रम की मान्य आईडी आवश्यक है।",
        "Invalid event mode.": "कार्यक्रम का मोड अमान्य है।",
        "Event not found.": "कार्यक्रम नहीं मिला।",
        "View Event": "कार्यक्रम देखें",
        "Edit Event": "कार्यक्रम संपादित करें",
        "View mode is read-only. Use Edit to change this event.": "देखने का मोड केवल पढ़ने के लिए है। कार्यक्रम बदलने के लिए संपादन चुनें।",
        "Please enter Event Title, State and Location.": "कृपया कार्यक्रम का शीर्षक, राज्य और स्थान दर्ज करें।",
        "Please select a valid event date.": "कृपया कार्यक्रम की मान्य तारीख चुनें।",
        "Please select a valid start time.": "कृपया शुरू होने का मान्य समय चुनें।",
        "End time must be later than start time.": "समाप्ति का समय, शुरू होने के समय के बाद होना चाहिए।",
        "Please select a valid event status.": "कृपया कार्यक्रम की मान्य स्थिति चुनें।",
        "Please select a valid media type.": "कृपया मीडिया का मान्य प्रकार चुनें।",
        "Please select a future schedule date and time.": "कृपया भविष्य की तारीख और समय निर्धारित करें।",
        "Select Facebook or Instagram before scheduling.": "कार्यक्रम निर्धारित करने से पहले फेसबुक या इंस्टाग्राम चुनें।",
        "Select Facebook or Instagram before saving as Published.": "प्रकाशित के रूप में सहेजने से पहले फेसबुक या इंस्टाग्राम चुनें।",
        "Invalid event selected.": "चुना गया कार्यक्रम अमान्य है।",
        "Please upload event media.": "कृपया कार्यक्रम का मीडिया अपलोड करें।",
        "Media size cannot exceed 20 MB.": "मीडिया का आकार 20 MB से अधिक नहीं हो सकता।",
        "Event not found or it has already been deleted.": "कार्यक्रम नहीं मिला या इसे पहले ही हटाया जा चुका है।",
        "Unable to delete this event. Please check the database connection and sp_DeleteEvent procedure.": "कार्यक्रम हटाया नहीं जा सका। कृपया डेटाबेस कनेक्शन और sp_DeleteEvent प्रक्रिया जाँचें।",
        "Unable to load events. Please try again.": "कार्यक्रम लोड नहीं हो सके। कृपया फिर से प्रयास करें।",
        "1. Import Excel Contacts or Enter Number(s) Manually": "1. Excel संपर्क आयात करें या नंबर मैन्युअल रूप से दर्ज करें",
        "columns.": "कॉलम होने चाहिए।",
        "All valid numbers are automatically selected right away — you can uncheck any contact below before sending.": "सभी मान्य नंबर अपने-आप चुन लिए जाएँगे। भेजने से पहले नीचे किसी भी संपर्क का चयन हटाया जा सकता है।",
        "Import Excel & Select Numbers": "Excel आयात करें और नंबर चुनें",
        "Open Full Contact Search / Import Page": "संपर्क खोजने या आयात करने का पूरा पृष्ठ खोलें",
        "Enter one number or multiple numbers separated by commas or new lines (Name is optional).": "एक या अधिक नंबर दर्ज करें। नंबरों को अल्पविराम या नई पंक्ति से अलग करें। नाम देना वैकल्पिक है।",
        "Click": "क्लिक करें",
        "below after selecting a file to generate a": "फ़ाइल चुनने के बाद नीचे दिए गए विकल्प से बनाएँ",
        "to pick a contact directly inside WhatsApp.": "व्हाट्सऐप में सीधे संपर्क चुनने के लिए।",
        "Error: ": "त्रुटि: ",
        "Close": "बंद करें",
        "Current event media": "कार्यक्रम का वर्तमान मीडिया",
        "Search events": "कार्यक्रम खोजें",
        "Choose event layout": "कार्यक्रम का लेआउट चुनें",
        "Sort events": "कार्यक्रम क्रमबद्ध करें",
        "Sort events by": "कार्यक्रम इस क्रम में रखें",
        "Website information": "वेबसाइट की जानकारी",
        "Contact Us": "संपर्क करें",
        "Add Event": "कार्यक्रम जोड़ें",
        "Mark as Completed": "पूर्ण के रूप में चिह्नित करें",
        "Home Banners": "होम पेज बैनर",
        "Home Page Images": "होम पेज छवियाँ",
        "Home Page Banner & Carousel Images": "होम पेज बैनर और कैरोसेल छवियाँ",
        "Select or upload images to display dynamically in the public Home Page carousels.": "सार्वजनिक होम पेज कैरोसेल में गतिशील रूप से दिखाने के लिए छवियाँ चुनें या अपलोड करें।",
        "View Home Page": "होम पेज देखें",
        "Upload New Home Image": "नई होम छवि अपलोड करें",
        "Upload a JPG, JPEG, PNG or WEBP banner/poster image and choose where to show it on the Home Page.": "JPG, JPEG, PNG या WEBP बैनर/पोस्टर छवि अपलोड करें और चुनें कि इसे होम पेज पर कहाँ दिखाना है।",
        "Add to Top Hero Carousel": "शीर्ष हीरो कैरोसेल में जोड़ें",
        "Add to Join & Support Poster": "जुड़ें और सहयोग करें पोस्टर में जोड़ें",
        "Upload Image": "छवि अपलोड करें",
        "Select Images for Public Home Page": "सार्वजनिक होम पेज के लिए छवियाँ चुनें",
        "Check the images you want to display in the Home Page Hero Carousel and Join & Support Poster, then click Save Selection.": "होम पेज हीरो कैरोसेल और जुड़ें व सहयोग करें पोस्टर में दिखाने के लिए छवियाँ चुनें, फिर चयन सहेजें पर क्लिक करें।",
        "Top Hero Carousel": "शीर्ष हीरो कैरोसेल",
        "Join & Support Poster": "जुड़ें और सहयोग करें पोस्टर",
        "Order:": "क्रम:",
        "Delete uploaded banner": "अपलोड किया गया बैनर हटाएँ",
        "Selected images appear automatically in the Home Page carousels in the order specified.": "चुनी गई छवियाँ निर्धारित क्रम में होम पेज कैरोसेल में अपने-आप दिखाई देंगी।",
        "Save Selection": "चयन सहेजें",
        "Uploaded Banner": "अपलोड किया गया बैनर",
        "Site Image": "साइट छवि",
        "Please choose an image file to upload.": "कृपया अपलोड करने के लिए एक छवि फ़ाइल चुनें।",
        "Image uploaded successfully and added to your Home Page gallery.": "छवि सफलतापूर्वक अपलोड हो गई और आपकी होम पेज गैलरी में जोड़ दी गई।",
        "Home Page image selection saved.": "होम पेज छवि चयन सहेजा गया।",
        "Uploaded banner removed.": "अपलोड किया गया बैनर हटा दिया गया।",
        "Unable to remove the selected banner.": "चयनित बैनर हटाया नहीं जा सका।",
        "Unable to save selection. Please try again.": "चयन सहेजा नहीं जा सका। कृपया फिर से प्रयास करें।",
        "Campaign Events": "अभियान कार्यक्रम",
        "Explore upcoming and completed campaign programmes across Uttarakhand.": "उत्तराखंड में आगामी और पूर्ण अभियान कार्यक्रमों की जानकारी देखें।",
        "Back to Home": "होम पर वापस जाएँ",
        "Return to Home": "होम पेज पर लौटें",
        "Explore campaign event information, schedule, and venue details.": "अभियान कार्यक्रम की जानकारी, समय-सारणी और स्थान का विवरण देखें।",
        "About This Event": "इस कार्यक्रम के बारे में",
        "Venue / Location": "स्थान / स्थल",
        "Share Event": "कार्यक्रम साझा करें",
        "Share on Facebook": "फेसबुक पर साझा करें",
        "Share on X": "एक्स पर साझा करें",
        "Share on WhatsApp": "व्हाट्सऐप पर साझा करें",
        "Copy event link": "कार्यक्रम लिंक कॉपी करें",
        "Share by email": "ईमेल द्वारा साझा करें",
        "Previous banner": "पिछला बैनर",
        "Next banner": "अगला बैनर",
        "No events available": "कोई कार्यक्रम उपलब्ध नहीं है",
        "Unable to load events": "कार्यक्रम लोड नहीं हो सके",
        "Unable to load event": "कार्यक्रम लोड नहीं हो सका",
        "Event not found": "कार्यक्रम नहीं मिला",
        "The event may have been removed or is not available.": "यह कार्यक्रम हटाया जा चुका है या उपलब्ध नहीं है।",
        "BJP Nikay Prakoshth, Uttarakhand": "भाजपा निकाय प्रकोष्ठ, उत्तराखंड",
        "Admin Login": "व्यवस्थापक लॉगिन",
        "Portal overview": "पोर्टल अवलोकन",
        "Portal": "पोर्टल",
        "Welcome Admin! Manage your election campaign events, posts, and volunteers.": "स्वागत है व्यवस्थापक! अपने चुनाव अभियान के कार्यक्रमों, पोस्ट और कार्यकर्ताओं का प्रबंधन करें।",
        "Portal capabilities": "पोर्टल क्षमताएँ",
        "Broadcast": "प्रसारण",
        "Admin login": "व्यवस्थापक लॉगिन फ़ॉर्म",
        "Sign in to access the dashboard.": "डैशबोर्ड खोलने के लिए साइन इन करें।",
        "Username or Email": "उपयोगकर्ता नाम या ईमेल",
        "Username or Email address": "उपयोगकर्ता नाम या ईमेल पता",
        "Password": "पासवर्ड",
        "Show password": "पासवर्ड दिखाएँ",
        "Hide password": "पासवर्ड छिपाएँ",
        "Remember Me": "मुझे याद रखें",
        "Login →": "लॉगिन →",
        "Forgot Password?": "पासवर्ड भूल गए?",
        "Please contact your portal administrator to reset your admin credentials.": "अपने व्यवस्थापक क्रेडेंशियल रीसेट करने के लिए कृपया अपने पोर्टल व्यवस्थापक से संपर्क करें।",
        "Back to Public View": "सार्वजनिक पृष्ठ पर वापस जाएँ",
        "Please enter username and password.": "कृपया उपयोगकर्ता नाम और पासवर्ड दर्ज करें।",
        "Database connection string is not configured.": "डेटाबेस कनेक्शन स्ट्रिंग कॉन्फ़िगर नहीं है।",
        "Invalid Username or Password.": "अमान्य उपयोगकर्ता नाम या पासवर्ड।",
        "Delete": "हटाएँ",
        "Delete image": "छवि हटाएँ",
        "Banner image deleted successfully.": "बैनर छवि सफलतापूर्वक हटा दी गई।",
        "Restore Removed Images": "हटाई गई छवियाँ वापस लाएँ",
        "Removed images restored to the gallery.": "हटाई गई छवियाँ गैलरी में वापस आ गई हैं।",
        "Are you sure you want to delete this image from Home Banners?": "क्या आप वाकई इस छवि को होम पेज बैनर से हटाना चाहते हैं?",
        "Are you sure you want to mark this event as completed?": "क्या आप वाकई इस कार्यक्रम को पूर्ण के रूप में चिह्नित करना चाहते हैं?",
        "Are you sure you want to delete this event?": "क्या आप वाकई इस कार्यक्रम को हटाना चाहते हैं?",
        "Event link copied!": "कार्यक्रम लिंक कॉपी हो गया!",
        "Unable to mark this event as completed. Please check the database connection.": "इस कार्यक्रम को पूर्ण के रूप में चिह्नित नहीं किया जा सका। कृपया डेटाबेस कनेक्शन जाँचें।",
        "District": "जिला",
        "Select State": "राज्य चुनें",
        "Select District": "जिला चुनें",
        "Select State first": "पहले राज्य चुनें",
        "Uttarakhand": "उत्तराखंड",
        "Uttar Pradesh": "उत्तर प्रदेश",
        "Please enter Event Title, State, District and Location.": "कृपया कार्यक्रम का शीर्षक, राज्य, जिला और स्थान दर्ज करें।",
        "Event Registrations": "कार्यक्रम पंजीकरण",
        "Track event-wise registration counts and view registered user details.": "कार्यक्रम के अनुसार पंजीकरण संख्या और पंजीकृत उपयोगकर्ताओं का विवरण देखें।",
        "Export CSV": "CSV निर्यात करें",
        "Total Registrations": "कुल पंजीकरण",
        "All registered users": "सभी पंजीकृत उपयोगकर्ता",
        "Events with QR links": "क्यूआर लिंक वाले कार्यक्रम",
        "Showing Registrations": "दिखाए गए पंजीकरण",
        "Matching current filter": "वर्तमान फ़िल्टर से मेल खाते",
        "Districts Covered": "शामिल जिले",
        "Unique registered districts": "पंजीकृत विभिन्न जिले",
        "Event-wise Registration Summary": "कार्यक्रम-वार पंजीकरण सारांश",
        "Click View Users on any event to inspect its registered participants.": "किसी भी कार्यक्रम के पंजीकृत प्रतिभागियों को देखने के लिए उपयोगकर्ता देखें पर क्लिक करें।",
        "Total Registered": "कुल पंजीकृत",
        "View Users": "उपयोगकर्ता देखें",
        "Registered Users Details": "पंजीकृत उपयोगकर्ताओं का विवरण",
        "Filter by event or search by name, mobile, email, district, or state.": "कार्यक्रम के अनुसार छाँटें या नाम, मोबाइल, ईमेल, जिले या राज्य से खोजें।",
        "Search by name, mobile, email, district or event...": "नाम, मोबाइल, ईमेल, जिला या कार्यक्रम से खोजें...",
        "Full Name": "पूरा नाम",
        "Mobile Number": "मोबाइल नंबर",
        "Email": "ईमेल",
        "Address": "पता",
        "No matching registrations found": "कोई मेल खाता पंजीकरण नहीं मिला",
        "Try choosing another event or clearing your search text.": "कोई अन्य कार्यक्रम चुनें या खोज शब्द साफ़ करें।",
        "No Events Found": "कोई कार्यक्रम नहीं मिला",
        "Events and their registration counts will appear here.": "कार्यक्रम और उनकी पंजीकरण संख्या यहाँ दिखाई देगी।",
        "No Registrations Yet": "अभी तक कोई पंजीकरण नहीं",
        "User registrations submitted through the form will appear here.": "फ़ॉर्म के माध्यम से किए गए उपयोगकर्ता पंजीकरण यहाँ दिखाई देंगे।",
        "Unable to load registrations right now. Please check the database connection.": "अभी पंजीकरण लोड नहीं हो सके। कृपया डेटाबेस कनेक्शन जाँचें।",
        "Application name": "चुनाव अभियान",
        "Toggle navigation": "नेविगेशन टॉगल करें",
        "About": "हमारे बारे में",
        "Contact": "संपर्क",
        "My ASP.NET Application": "चुनाव अभियान पोर्टल",
        "Contact & Website Information": "संपर्क और वेबसाइट जानकारी",
        "Welcome to the BJP Nikay Prakoshth, Uttarakhand campaign website. Use this portal to browse campaign updates, find upcoming events, and access online registration.": "भाजपा निकाय प्रकोष्ठ, उत्तराखंड अभियान वेबसाइट में आपका स्वागत है। अभियान अपडेट देखने, आगामी कार्यक्रम खोजने और ऑनलाइन पंजीकरण करने के लिए इस पोर्टल का उपयोग करें।",
        "How can we help?": "हम आपकी क्या सहायता कर सकते हैं?",
        "Visit the campaign home page": "अभियान के होम पेज पर जाएँ",
        "for the latest highlights and updates.": "नवीनतम झलकियों और अपडेट के लिए।",
        "Browse campaign events": "अभियान के कार्यक्रम देखें",
        "for programme information.": "कार्यक्रम की जानकारी के लिए।",
        "Open online registration": "ऑनलाइन पंजीकरण खोलें",
        "to register for the campaign.": "अभियान के लिए पंजीकरण करने हेतु।",
        "Portal support": "पोर्टल सहायता",
        "For help with registration or using information on this website, please contact the campaign team through its official communication channels. Event-specific details are provided on each event listing.": "पंजीकरण या इस वेबसाइट की जानकारी के उपयोग में सहायता के लिए कृपया आधिकारिक संचार माध्यमों से अभियान टीम से संपर्क करें। प्रत्येक कार्यक्रम सूची में कार्यक्रम-विशिष्ट विवरण दिए गए हैं।",
        "Your application description page.": "आपका एप्लिकेशन विवरण पृष्ठ।",
        "Use this area to provide additional information.": "अतिरिक्त जानकारी प्रदान करने के लिए इस क्षेत्र का उपयोग करें।",
        "Contact - My ASP.NET Application": "संपर्क - चुनाव अभियान पोर्टल",
        "About - My ASP.NET Application": "हमारे बारे में - चुनाव अभियान पोर्टल",
        "Home Page - My ASP.NET Application": "होम पेज - चुनाव अभियान पोर्टल",
        "Scan QR to join the campaign": "QR को स्कैन कर अभियान से जुड़ें",
        "Lotus emblem": "कमल चिह्न",
        "Uttarakhand skyline": "उत्तराखंड की रूपरेखा छवि",
        "Event Location": "कार्यक्रम स्थान",
        "Event State": "कार्यक्रम राज्य",
        "-- Select State / Union Territory --": "-- राज्य / केंद्र शासित प्रदेश चुनें --",
        "Arunachal Pradesh": "अरुणाचल प्रदेश",
        "Bihar": "बिहार",
        "Chhattisgarh": "छत्तीसगढ़",
        "Goa": "गोवा",
        "Gujarat": "गुजरात",
        "Haryana": "हरियाणा",
        "Himachal Pradesh": "हिमाचल प्रदेश",
        "Jharkhand": "झारखंड",
        "Maharashtra": "महाराष्ट्र",
        "Punjab": "पंजाब",
        "Rajasthan": "राजस्थान",
        "West Bengal": "पश्चिम बंगाल",
        "Create QR": "क्यूआर बनाएँ",
        "Share to Home Page": "होम पेज पर साझा करें",
        "Please enter Event Name.": "कृपया कार्यक्रम का नाम दर्ज करें।",
        "Please select Event Date.": "कृपया कार्यक्रम की तारीख चुनें।",
        "Please enter Event Location.": "कृपया कार्यक्रम का स्थान दर्ज करें।",
        "Please select Event State.": "कृपया कार्यक्रम का राज्य चुनें।",
        "QR Code created successfully!": "क्यूआर कोड सफलतापूर्वक बन गया!",
        "General / Direct Registration": "सामान्य / प्रत्यक्ष पंजीकरण",
        "Whatsapp": "व्हाट्सऐप",
        "Manage your application and send WhatsApp messages and attachments directly.": "अपने एप्लिकेशन को प्रबंधित करें और सीधे व्हाट्सऐप संदेश व फ़ाइलें भेजें।",
        "and": "और",
        "columns. All valid numbers are automatically selected right away — you can uncheck any contact below before sending.": "कॉलम होने चाहिए। सभी मान्य नंबर तुरंत अपने-आप चुन लिए जाते हैं — भेजने से पहले आप नीचे किसी भी संपर्क का चयन हटा सकते हैं।",
        "Contact Name (Optional)": "संपर्क का नाम (वैकल्पिक)",
        "Open WhatsApp": "व्हाट्सऐप खोलें",
        "2. Compose Message & Attachment (Optional)": "2. संदेश लिखें और फ़ाइल जोड़ें (वैकल्पिक)",
        "Translate into Hindi": "हिंदी में अनुवाद करें",
        "Use Hindi Message": "हिंदी संदेश उपयोग करें",
        "Attachment (PDF, Image, Video, Audio, Word, Excel, PowerPoint)": "अटैचमेंट (PDF, छवि, वीडियो, ऑडियो, Word, Excel, PowerPoint)",
        "Supported: .pdf, .jpg, .jpeg, .png, .gif, .mp4, .3gp, .mp3, .aac, .ogg, .doc, .docx, .xls, .xlsx, .ppt, .pptx, .txt (max 25 MB). Click": "समर्थित: .pdf, .jpg, .jpeg, .png, .gif, .mp4, .3gp, .mp3, .aac, .ogg, .doc, .docx, .xls, .xlsx, .ppt, .pptx, .txt (अधिकतम 25 MB)।",
        "below after selecting a file to generate a shareable download link for every contact.": "फ़ाइल चुनने के बाद प्रत्येक संपर्क के लिए साझा करने योग्य डाउनलोड लिंक बनाने हेतु नीचे क्लिक करें।",
        "3. Send Free via WhatsApp": "3. व्हाट्सऐप के माध्यम से निःशुल्क भेजें",
        "100% Free using your own WhatsApp Web / WhatsApp App. Click": "आपके अपने WhatsApp Web / WhatsApp ऐप का उपयोग करके 100% निःशुल्क।",
        "to attach your message and file link to all selected numbers, or click": "सभी चुने गए नंबरों पर आपका संदेश और फ़ाइल लिंक जोड़ने के लिए क्लिक करें, या क्लिक करें",
        "Click here to open WhatsApp and select contact": "व्हाट्सऐप खोलने और संपर्क चुनने के लिए यहाँ क्लिक करें",
        "Optional: Automated Meta WhatsApp Cloud API (Free for 5 Sandbox Test Numbers / Paid for Live Bulk)": "वैकल्पिक: स्वचालित Meta WhatsApp Cloud API (5 सैंडबॉक्स टेस्ट नंबरों के लिए निःशुल्क / लाइव बल्क के लिए सशुल्क)",
        "If you have Meta WhatsApp Cloud API credentials, you can send messages and media attachments directly from the server without opening WhatsApp manually.": "यदि आपके पास Meta WhatsApp Cloud API क्रेडेंशियल हैं, तो आप व्हाट्सऐप को मैन्युअल रूप से खोले बिना सीधे सर्वर से संदेश और मीडिया भेज सकते हैं।",
        "Phone Number ID": "फ़ोन नंबर आईडी",
        "Default Country Code (for 10-digit numbers)": "डिफ़ॉल्ट देश कोड (10-अंकीय नंबरों के लिए)",
        "Approved Template Name (Optional)": "स्वीकृत टेम्पलेट नाम (वैकल्पिक)",
        "Template Language Code": "टेम्पलेट भाषा कोड",
        "Add Member": "सदस्य जोड़ें",
        "View Member": "सदस्य देखें",
        "Add Number(s)": "नंबर जोड़ें",
        "Clear Contact List": "संपर्क सूची साफ़ करें",
        "No contacts added yet. Import an Excel file or enter mobile number(s) manually above.": "अभी तक कोई संपर्क नहीं जोड़ा गया है। ऊपर Excel फ़ाइल आयात करें या मोबाइल नंबर मैन्युअल रूप से दर्ज करें।",
        "Select All": "सभी चुनें",
        "Free WhatsApp": "निःशुल्क व्हाट्सऐप",
        "Action": "कार्रवाई",
        "Remove": "हटाएँ",
        "Download / Verify File": "फ़ाइल डाउनलोड / सत्यापित करें",
        "Remove Attachment": "अटैचमेंट हटाएँ",
        "Prepare Free WhatsApp Links (with Attachment Link)": "निःशुल्क व्हाट्सऐप लिंक तैयार करें (अटैचमेंट लिंक सहित)",
        "Not Configured": "कॉन्फ़िगर नहीं है",
        "Paste Meta Graph API Bearer Token": "Meta Graph API बियरर टोकन पेस्ट करें",
        "Save API Settings": "API सेटिंग्स सहेजें",
        "Test WhatsApp Connection": "व्हाट्सऐप कनेक्शन जांचें",
        "Send Automatically via Meta Cloud API": "Meta Cloud API से स्वचालित रूप से भेजें",
        "JPG, JPEG, PNG, WEBP, MP4 (Max 20 MB)": "JPG, JPEG, PNG, WEBP, MP4 (अधिकतम 20 MB)",
        "Post On (Select Platforms)": "पोस्ट करें (प्लेटफ़ॉर्म चुनें)",
        "Schedule Post": "पोस्ट निर्धारित करें",
        "Facebook · Preview": "फेसबुक · पूर्वावलोकन",
        "Refresh List": "सूची ताज़ा करें",
        "Preview Post": "पोस्ट पूर्वावलोकन",
        "Edit Post": "पोस्ट संपादित करें",
        "Delete Post": "पोस्ट हटाएँ",
        "Post list synced with database.": "पोस्ट सूची डेटाबेस के साथ सिंक हो गई है।",
        "-- Select Event --": "-- कार्यक्रम चुनें --",
        "Please select an Event.": "कृपया कार्यक्रम चुनें।",
        "Showing registered users for the selected event only.": "केवल चुने गए कार्यक्रम के पंजीकृत उपयोगकर्ता दिखाए जा रहे हैं।",
        "Search by name, post, mobile, email or district...": "नाम, पद, मोबाइल, ईमेल या जिले से खोजें...",
        "Post": "पद",
        "Mayor": "महापौर",
        "Chairman": "अध्यक्ष",
        "Councillor": "पार्षद",
        "Member": "सदस्य",
        "Other": "अन्य",
        "None": "कोई नहीं",
        "Logout": "लॉगआउट",
        "Admin Menu": "व्यवस्थापक मेनू",
        "Account Settings": "खाता सेटिंग्स",
        "Theme Settings": "थीम सेटिंग्स",
        "Light Mode": "लाइट मोड",
        "Dark Mode": "डार्क मोड",
        "Signed-in administrator profile and portal preferences.": "लॉग-इन व्यवस्थापक प्रोफ़ाइल और पोर्टल प्राथमिकताएँ।",
        "Signed-in Username": "लॉग-इन उपयोगकर्ता नाम",
        "Role": "भूमिका",
        "Active Theme": "सक्रिय थीम",
        "Confirm Logout": "लॉगआउट की पुष्टि करें",
        "Are you sure you want to log out of the Admin Portal?": "क्या आप वाकई व्यवस्थापक पोर्टल से लॉगआउट करना चाहते हैं?",
        "Cancel": "रद्द करें",
        "Yes, Logout": "हाँ, लॉगआउट करें",
        "Event Registered Users": "कार्यक्रम के पंजीकृत उपयोगकर्ता",
        "Back to Event Registrations": "कार्यक्रम पंजीकरण सूची पर वापस जाएँ",
        "Download CSV": "CSV डाउनलोड करें",
        "Export Summary CSV": "सारांश CSV निर्यात करें",
        "Select any event below to view, filter, and download its registered users.": "किसी भी कार्यक्रम के पंजीकृत उपयोगकर्ताओं को देखने, छाँटने और डाउनलोड करने के लिए नीचे चुनें।",
        "All event-wise registered users": "सभी कार्यक्रमों के पंजीकृत उपयोगकर्ता",
        "Events with Users": "पंजीकरण वाले कार्यक्रम",
        "Events having registrations": "जिन कार्यक्रमों में पंजीकरण हैं",
        "Click on any event row or View Users to open its registered participants page.": "किसी भी कार्यक्रम के प्रतिभागियों का पृष्ठ खोलने के लिए उसकी पंक्ति या उपयोगकर्ता देखें पर क्लिक करें।",
        "Search by event name, date, location or state...": "कार्यक्रम के नाम, तारीख, स्थान या राज्य से खोजें...",
        "Users": "उपयोगकर्ता",
        "Registered": "पंजीकृत",
        "Today": "आज",
        "This Week": "इस सप्ताह",
        "This Month": "इस माह",
        "Registered Users List": "पंजीकृत उपयोगकर्ताओं की सूची",
        "Filter registered participants by search text, post, district, or state and download the list.": "पंजीकृत प्रतिभागियों को खोज, पद, जिला या राज्य के अनुसार छाँटें और सूची डाउनलोड करें।",
        "Search by name, mobile, email, address or district...": "नाम, मोबाइल, ईमेल, पता या जिले से खोजें...",
        "All Posts": "सभी पद",
        "All Districts": "सभी जिले",
        "Clear Filters": "फ़िल्टर साफ़ करें",
        "Registered Date": "पंजीकरण तारीख",
        "Filter by Post": "पद के अनुसार छाँटें",
        "Filter by District": "जिले के अनुसार छाँटें",
        "Filter by State": "राज्य के अनुसार छाँटें",
        "ATTENDANCE": "उपस्थिति",
        "Attendance QR": "उपस्थिति क्यूआर",
        "Attendance": "उपस्थिति",
        "Attendance QR Code": "उपस्थिति क्यूआर कोड",
        "Generate an event attendance QR code to track participants who attend the event.": "कार्यक्रम में शामिल होने वाले प्रतिभागियों की उपस्थिति दर्ज करने के लिए क्यूआर कोड बनाएँ।",
        "Generate Attendance QR": "उपस्थिति क्यूआर बनाएँ",
        "Generated Attendance QR Code": "तैयार उपस्थिति क्यूआर कोड",
        "Copy Link": "लिंक कॉपी करें",
        "View Event Attendance": "कार्यक्रम उपस्थिति देखें",
        "Attendance QR Code generated successfully!": "उपस्थिति क्यूआर कोड सफलतापूर्वक बन गया!",
        "Users who scan this QR with their registered mobile number are marked as Attended; new mobile numbers are automatically registered and marked Attended.": "जो उपयोगकर्ता अपने पंजीकृत मोबाइल नंबर से यह क्यूआर स्कैन करेंगे उनकी उपस्थिति दर्ज हो जाएगी; नए मोबाइल नंबर स्वतः पंजीकृत होकर उपस्थित दर्ज होंगे।",
        "Event Attendance": "कार्यक्रम उपस्थिति",
        "Select any event below to view, filter, and download its attended users list.": "किसी भी कार्यक्रम के उपस्थित उपयोगकर्ताओं की सूची देखने, छाँटने और डाउनलोड करने के लिए नीचे चुनें।",
        "Total Attended": "कुल उपस्थित",
        "All event-wise attended users": "सभी कार्यक्रमों के उपस्थित उपयोगकर्ता",
        "Total Registered": "कुल पंजीकृत",
        "Total registered participants": "कुल पंजीकृत प्रतिभागी",
        "Events with Attendance": "उपस्थिति वाले कार्यक्रम",
        "Events having attended users": "जिन कार्यक्रमों में उपस्थिति दर्ज हुई है",
        "Today's Attendance": "आज की उपस्थिति",
        "Marked attended today": "आज दर्ज की गई उपस्थिति",
        "Event-wise Attendance Summary": "कार्यक्रम-वार उपस्थिति सारांश",
        "Click on any event row or View Attended to open its attended participants list.": "किसी भी कार्यक्रम के उपस्थित प्रतिभागियों की सूची खोलने के लिए उसकी पंक्ति या उपस्थिति देखें पर क्लिक करें।",
        "Attended": "उपस्थित",
        "View Attended": "उपस्थिति देखें",
        "Event Attended Users": "कार्यक्रम के उपस्थित उपयोगकर्ता",
        "Back to Event Attendance": "कार्यक्रम उपस्थिति सूची पर वापस जाएँ",
        "Attended Users List": "उपस्थित उपयोगकर्ताओं की सूची",
        "Filter attended participants by search text, post, district, or state and download the list.": "उपस्थित प्रतिभागियों को खोज, पद, जिला या राज्य के अनुसार छाँटें और सूची डाउनलोड करें।",
        "Attended Date": "उपस्थिति तारीख",
        "No Attendance Marked Yet": "अभी तक कोई उपस्थिति दर्ज नहीं है",
        "Users who mark attendance via the Attendance QR will appear here.": "उपस्थिति क्यूआर स्कैन करने वाले उपयोगकर्ता यहाँ दिखाई देंगे।",
        "Unable to load attendance right now. Please check the database connection.": "अभी उपस्थिति डेटा लोड नहीं हो सका। कृपया डेटाबेस कनेक्शन जाँचें।",
        "Select an event, write a custom message or attach a document, and send it to all registered users in one click.": "एक कार्यक्रम चुनें, कस्टम संदेश लिखें या दस्तावेज़ संलग्न करें, और एक क्लिक में सभी पंजीकृत उपयोगकर्ताओं को भेजें।",
        "Select Event": "कार्यक्रम चुनें",
        "Compose Message & Attachment": "संदेश और दस्तावेज़ तैयार करें",
        "Your message and attached document will be sent to all selected event users.": "आपका संदेश और संलग्न दस्तावेज़ चयनित कार्यक्रम के सभी उपयोगकर्ताओं को भेजा जाएगा।",
        "Custom Message": "कस्टम संदेश",
        "Write your custom WhatsApp message here...": "अपना कस्टम व्हाट्सऐप संदेश यहाँ लिखें...",
        "Attach Document (Optional)": "दस्तावेज़ संलग्न करें (वैकल्पिक)",
        "Supported formats: PDF, DOC, DOCX, XLS, XLSX, PPT, PPTX, TXT, JPG, PNG, MP4 (max 25 MB).": "समर्थित प्रारूप: PDF, DOC, DOCX, XLS, XLSX, PPT, PPTX, TXT, JPG, PNG, MP4 (अधिकतम 25 MB)।",
        "Send Broadcast to All Event Users": "सभी कार्यक्रम उपयोगकर्ताओं को संदेश भेजें",
        "WhatsApp Cloud API Settings": "व्हाट्सऐप क्लाउड एपीआई सेटिंग्स",
        "Configure your Meta WhatsApp Cloud API credentials for direct one-click server delivery.": "एक क्लिक में सीधे सर्वर से संदेश भेजने के लिए अपने मेटा व्हाट्सऐप क्लाउड एपीआई विवरण दर्ज करें।",
        "Save API Settings": "एपीआई सेटिंग्स सहेजें",
        "Test Connection": "कनेक्शन जाँचें",
        "Event Registered Users": "कार्यक्रम के पंजीकृत उपयोगकर्ता",
        "Users registered under the selected event will receive the broadcast.": "चयनित कार्यक्रम में पंजीकृत उपयोगकर्ताओं को यह प्रसारण प्राप्त होगा।",
        "Search registered users...": "पंजीकृत उपयोगकर्ता खोजें...",
        "Status": "स्थिति",
        "Direct Send": "सीधा भेजें",
        "No Registered Users Yet": "अभी तक कोई पंजीकृत उपयोगकर्ता नहीं",
        "No users are registered for this event yet.": "इस कार्यक्रम के लिए अभी कोई उपयोगकर्ता पंजीकृत नहीं है।",
        "API Not Configured": "एपीआई कॉन्फ़िगर नहीं है",
        "Ready": "तैयार",
        "Preview": "पूर्वावलोकन",
        "Remove": "हटाएँ"
    };

    var reverseTranslations = {};
    Object.keys(translations).forEach(function (english) {
        var hindi = translations[english];
        if (!Object.prototype.hasOwnProperty.call(reverseTranslations, hindi)) {
            reverseTranslations[hindi] = english;
        }
    });

    function getSavedLanguage() {
        ensureDefaultLanguage();
        try {
            return window.localStorage.getItem(storageKey) === "en" ? "en" : "hi";
        } catch (e) {
            return "hi";
        }
    }

    var nativeAlert = window.alert;
    var nativeConfirm = window.confirm;

    if (typeof nativeAlert === "function") {
        window.alert = function (message) {
            var lang = getSavedLanguage();
            var text = typeof message === "string" && lang === "hi"
                ? translateValue(message, "hi")
                : message;
            return nativeAlert.call(window, text);
        };
    }

    if (typeof nativeConfirm === "function") {
        window.confirm = function (message) {
            var lang = getSavedLanguage();
            var text = typeof message === "string" && lang === "hi"
                ? translateValue(message, "hi")
                : message;
            return nativeConfirm.call(window, text);
        };
    }

    function translateValue(value, language) {
        var trimmed = value.trim();
        var normalized = trimmed.replace(/\s+/g, " ");
        var leadingWhitespace = value.match(/^\s*/)[0];
        var trailingWhitespace = value.match(/\s*$/)[0];
        var dynamicTranslation = null;

        if (language === "hi") {
            var recentEventsMatch = normalized.match(/^Showing (\d+) of (\d+) recent events\.?$/);
            var eventRangeMatch = normalized.match(/^Showing (\d+)\s*[–-]\s*(\d+) of (\d+) events\.?$/);
            var eventCountMatch = normalized.match(/^Showing (\d+) of (\d+) events?\.?$/);
            var regRangeMatch = normalized.match(/^Showing (\d+) of (\d+) registrations?\.?$/);
            var regCountMatch = normalized.match(/^Showing (\d+) registrations?\.?$/);
            var postRangeMatch = normalized.match(/^Showing (\d+)\s*[–-]\s*(\d+) of (\d+) posts?\.?$/);
            var postCountMatch = normalized.match(/^Showing (\d+) of (\d+) posts?\.?$/);
            var campaignPostsCountMatch = normalized.match(/^Campaign Posts \((\d+)\)$/);
            var matchingEventsMatch = normalized.match(/^Showing the first 5 of (\d+) matching events\.?$/);
            var allEventsMatch = normalized.match(/^Showing all (\d+) events\.?$/);
            var pageLabelMatch = normalized.match(/^Page (\d+)$/);
            var groupLabelMatch = normalized.match(/^Go to event group (\d+)$/);
            var eventNumberMatch = normalized.match(/^Event #(\d+)$/);
            var qrDetailsMatch = normalized.match(/^Event Name: (.+?) \| Event State: (.+?) \| Event ID: (\d+)$/);

            if (recentEventsMatch) {
                dynamicTranslation = "हाल के " + recentEventsMatch[2] + " कार्यक्रमों में से " + recentEventsMatch[1] + " दिखाए जा रहे हैं।";
            } else if (eventRangeMatch) {
                dynamicTranslation = "कुल " + eventRangeMatch[3] + " कार्यक्रमों में से " + eventRangeMatch[1] + " से " + eventRangeMatch[2] + " दिखाए जा रहे हैं।";
            } else if (eventCountMatch) {
                dynamicTranslation = "कुल " + eventCountMatch[2] + " कार्यक्रमों में से " + eventCountMatch[1] + " दिखाए जा रहे हैं।";
            } else if (regRangeMatch) {
                dynamicTranslation = "कुल " + regRangeMatch[2] + " पंजीकरणों में से " + regRangeMatch[1] + " दिखाए जा रहे हैं।";
            } else if (regCountMatch) {
                dynamicTranslation = "कुल " + regCountMatch[1] + " पंजीकरण दिखाए जा रहे हैं।";
            } else if (postRangeMatch) {
                dynamicTranslation = "कुल " + postRangeMatch[3] + " पोस्टों में से " + postRangeMatch[1] + " से " + postRangeMatch[2] + " दिखाई जा रही हैं।";
            } else if (postCountMatch) {
                dynamicTranslation = "कुल " + postCountMatch[2] + " पोस्टों में से " + postCountMatch[1] + " दिखाई जा रही हैं।";
            } else if (campaignPostsCountMatch) {
                dynamicTranslation = "अभियान पोस्ट (" + campaignPostsCountMatch[1] + ")";
            } else if (matchingEventsMatch) {
                dynamicTranslation = "कुल " + matchingEventsMatch[1] + " मेल खाते कार्यक्रमों में से पहले 5 दिखाए जा रहे हैं।";
            } else if (allEventsMatch) {
                dynamicTranslation = "कुल " + allEventsMatch[1] + " कार्यक्रम दिखाए जा रहे हैं।";
            } else if (pageLabelMatch) {
                dynamicTranslation = "पृष्ठ " + pageLabelMatch[1];
            } else if (groupLabelMatch) {
                dynamicTranslation = "कार्यक्रम समूह " + groupLabelMatch[1] + " पर जाएँ";
            } else if (eventNumberMatch) {
                dynamicTranslation = "कार्यक्रम #" + eventNumberMatch[1];
            } else if (qrDetailsMatch) {
                dynamicTranslation = "कार्यक्रम का नाम: " + qrDetailsMatch[1] + " | कार्यक्रम का राज्य: " + qrDetailsMatch[2] + " | कार्यक्रम आईडी: " + qrDetailsMatch[3];
            }
        } else {
            var hiRegCountMatch = normalized.match(/^कुल (\d+) पंजीकरण दिखाए जा रहे हैं।?$/);
            var hiCampaignPostsCountMatch = normalized.match(/^अभियान पोस्ट \((\d+)\)$/);
            var hiEventNumberMatch = normalized.match(/^कार्यक्रम #(\d+)$/);
            var hiQrDetailsMatch = normalized.match(/^कार्यक्रम का नाम: (.+?) \| कार्यक्रम का राज्य: (.+?) \| कार्यक्रम आईडी: (\d+)$/);
            if (hiRegCountMatch) {
                dynamicTranslation = "Showing " + hiRegCountMatch[1] + " registrations.";
            } else if (hiCampaignPostsCountMatch) {
                dynamicTranslation = "Campaign Posts (" + hiCampaignPostsCountMatch[1] + ")";
            } else if (hiEventNumberMatch) {
                dynamicTranslation = "Event #" + hiEventNumberMatch[1];
            } else if (hiQrDetailsMatch) {
                dynamicTranslation = "Event Name: " + hiQrDetailsMatch[1] + " | Event State: " + hiQrDetailsMatch[2] + " | Event ID: " + hiQrDetailsMatch[3];
            }
        }

        if (dynamicTranslation) {
            return leadingWhitespace + dynamicTranslation + trailingWhitespace;
        }

        var copyrightMatch = language === "hi"
            ? normalized.match(/^©\s+(\d{4})\s+BJP Nikay Prakoshth, Uttarakhand\.\s+All Rights Reserved\.$/)
            : null;
        if (copyrightMatch) {
            return leadingWhitespace + "© " + copyrightMatch[1] + " भाजपा निकाय प्रकोष्ठ, उत्तराखंड। सर्वाधिकार सुरक्षित।" + trailingWhitespace;
        }

        var copyrightReverseMatch = language === "en"
            ? normalized.match(/^©\s+(\d{4})\s+भाजपा निकाय प्रकोष्ठ, उत्तराखंड।\s*सर्वाधिकार सुरक्षित।$/)
            : null;
        if (copyrightReverseMatch) {
            return leadingWhitespace + "© " + copyrightReverseMatch[1] + " BJP Nikay Prakoshth, Uttarakhand. All Rights Reserved." + trailingWhitespace;
        }

        if (language === "hi" && normalized.indexOf("Login error: ") === 0) {
            return leadingWhitespace + "लॉगिन त्रुटि: " + normalized.substring("Login error: ".length) + trailingWhitespace;
        }

        if (language === "en" && normalized.indexOf("लॉगिन त्रुटि: ") === 0) {
            return leadingWhitespace + "Login error: " + normalized.substring("लॉगिन त्रुटि: ".length) + trailingWhitespace;
        }

        var translated = language === "hi"
            ? (translations[trimmed] || translations[normalized])
            : (reverseTranslations[trimmed] || reverseTranslations[normalized]);

        if (!translated) {
            return value;
        }

        return leadingWhitespace + translated + trailingWhitespace;
    }

    function translateTextNode(textNode, language) {
        if (!textNode.__languageOriginal || textNode.nodeValue !== textNode.__languageApplied) {
            textNode.__languageOriginal = textNode.nodeValue;
        }

        var translated = translateValue(textNode.__languageOriginal, language);
        if (textNode.nodeValue !== translated) {
            textNode.__languageApplied = translated;
            textNode.nodeValue = translated;
        } else {
            textNode.__languageApplied = textNode.nodeValue;
        }
    }

    function translateText(root, language) {
        if (root.nodeType === Node.TEXT_NODE) {
            translateTextNode(root, language);
            return;
        }

        var walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT);
        var textNode;

        while ((textNode = walker.nextNode())) {
            translateTextNode(textNode, language);
        }
    }

    function translateAttributes(root, language) {
        var elements = [root];
        if (root.querySelectorAll) {
            elements = elements.concat(Array.prototype.slice.call(root.querySelectorAll("[placeholder], [title], [aria-label], [alt]")));
        }
        elements.forEach(function (element) {
            ["placeholder", "title", "aria-label", "alt"].forEach(function (attribute) {
                if (!element.hasAttribute || !element.hasAttribute(attribute)) {
                    return;
                }
                var originalKey = "__languageOriginal_" + attribute;
                var appliedKey = "__languageApplied_" + attribute;
                var currentValue = element.getAttribute(attribute);
                if (!element[originalKey] || currentValue !== element[appliedKey]) {
                    element[originalKey] = currentValue;
                }
                var translatedValue = translateValue(element[originalKey], language);
                if (currentValue !== translatedValue) {
                    element.setAttribute(attribute, translatedValue);
                }
                element[appliedKey] = translatedValue;
            });
        });

        var buttonInputs = [];
        if (root.matches && root.matches("input[type='submit'], input[type='button'], input[type='reset']")) {
            buttonInputs.push(root);
        }
        if (root.querySelectorAll) {
            buttonInputs = buttonInputs.concat(Array.prototype.slice.call(root.querySelectorAll("input[type='submit'], input[type='button'], input[type='reset']")));
        }
        buttonInputs.forEach(function (input) {
            var currentValue = input.value;
            if (!input.__languageOriginal_value || currentValue !== input.__languageApplied_value) {
                input.__languageOriginal_value = currentValue;
            }
            var translatedValue = translateValue(input.__languageOriginal_value, language);
            if (currentValue !== translatedValue) {
                input.value = translatedValue;
            }
            input.__languageApplied_value = translatedValue;
        });
    }

    function applyLanguage(language) {
        var resolvedLanguage = language === "en" ? "en" : "hi";
        document.documentElement.lang = resolvedLanguage;
        document.title = translateValue(originalPageTitle, resolvedLanguage);
        if (document.title === originalPageTitle && originalPageTitle.indexOf(" | ") !== -1) {
            document.title = originalPageTitle.split(" | ").map(function (part) {
                return translateValue(part, resolvedLanguage);
            }).join(" | ");
        }
        translateText(document.body, resolvedLanguage);
        translateAttributes(document.body, resolvedLanguage);

        var selectors = document.querySelectorAll(".language-select");
        Array.prototype.forEach.call(selectors, function (selector) {
            selector.value = resolvedLanguage;
        });

        try {
            window.localStorage.setItem(storageKey, resolvedLanguage);
            window.localStorage.setItem(storageVersionKey, storageVersion);
        } catch (e) { }
        document.dispatchEvent(new CustomEvent("campaignlanguagechange", {
            detail: { language: resolvedLanguage }
        }));
    }

    function initialize() {
        var selectors = document.querySelectorAll(".language-select");
        var language = getSavedLanguage();

        Array.prototype.forEach.call(selectors, function (selector) {
            selector.addEventListener("change", function () {
                applyLanguage(selector.value);
            });
        });

        var observer = new MutationObserver(function (mutations) {
            var currentLanguage = getSavedLanguage();
            mutations.forEach(function (mutation) {
                if (mutation.type === "characterData") {
                    translateTextNode(mutation.target, currentLanguage);
                    return;
                }

                if (mutation.type === "attributes") {
                    translateAttributes(mutation.target, currentLanguage);
                    return;
                }

                Array.prototype.forEach.call(mutation.addedNodes, function (node) {
                    if (node.nodeType === Node.ELEMENT_NODE || node.nodeType === Node.TEXT_NODE) {
                        translateText(node, currentLanguage);
                        if (node.nodeType === Node.ELEMENT_NODE) {
                            translateAttributes(node, currentLanguage);
                        }
                    }
                });
            });
        });
        observer.observe(document.body, {
            childList: true,
            characterData: true,
            attributes: true,
            attributeFilter: ["placeholder", "title", "aria-label", "alt", "value"],
            subtree: true
        });

        applyLanguage(language);
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initialize);
    } else {
        initialize();
    }
})();
