SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.HelpFaq','U') IS NULL
BEGIN
    CREATE TABLE dbo.HelpFaq(
        FaqId INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(20) NOT NULL,
        ArticleId INT NULL,
        QuestionEn NVARCHAR(300) NOT NULL,
        AnswerEn NVARCHAR(1000) NOT NULL,
        QuestionHi NVARCHAR(300) NULL,
        AnswerHi NVARCHAR(1000) NULL,
        QuestionHinglish NVARCHAR(300) NULL,
        AnswerHinglish NVARCHAR(1000) NULL,
        SortOrder INT NOT NULL DEFAULT(0),
        IsPublished BIT NOT NULL DEFAULT(1)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SchemaMigrations WHERE ScriptName='31_HelpFaqRich.sql')
BEGIN
    -- Remove auto-generated placeholder FAQs so curated Q&As appear first.
    DELETE FROM dbo.HelpFaq
    WHERE QuestionEn LIKE N'How do I use How to use %'
       OR QuestionEn LIKE N'What are common mistakes in %';

    INSERT INTO dbo.HelpFaq (RoleName, ArticleId, QuestionEn, AnswerEn, QuestionHi, AnswerHi, QuestionHinglish, AnswerHinglish, SortOrder, IsPublished)
    VALUES
    -- Common FAQs
    (N'Common', NULL,
     N'How do I reset or change my password?',
     N'Open Settings > Account from the top-right menu (or sidebar) to change your current password. If you cannot sign in, click Forgot password on the login page to receive a reset link via email, or ask an administrator to reset your account.',
     N'मैं अपना पासवर्ड कैसे बदलूं या रीसेट करूं?',
     N'पासवर्ड बदलने के लिए Settings > Account खोलें। यदि आप साइन इन नहीं कर पा रहे हैं, तो लॉगिन पेज पर Forgot password पर क्लिक करें या एडमिनिस्ट्रेटर से संपर्क करें।',
     N'Apna password kaise change ya reset karein?',
     N'Password change karne ke liye Settings > Account kholein. Agar login nahi ho raha toh login page par Forgot password par click karein ya Admin se contact karein.',
     1, 1),

    (N'Common', NULL,
     N'How do I change theme, text size, or interface zoom?',
     N'Use A- / A / A+ in the top bar for text size and - / 100% / + for interface zoom (Ctrl+Alt+Plus, Ctrl+Alt+Minus, Ctrl+Alt+0 also work). Theme options (Light, Dark, Eye-care) and reduced motion live in Settings > Appearance.',
     N'थीम, टेक्स्ट साइज़ या ज़ूम कैसे बदलें?',
     N'ऊपर बार में A- / A / A+ से टेक्स्ट साइज़ और - / 100% / + से ज़ूम बदलें। थीम (Light, Dark, Eye-care) के लिए Settings > Appearance खोलें।',
     N'Theme, text size aur zoom kaise badlein?',
     N'Top bar mein A- / A / A+ se text size aur - / 100% / + se zoom badal sakte hain. Theme (Light, Dark, Eye-care) ke liye Settings > Appearance kholein.',
     2, 1),

    (N'Common', NULL,
     N'How do I enable Two-Factor Authentication (2FA)?',
     N'Go to Settings > Account and enable Two-Factor Authentication. Scan the QR code with an authenticator app (Google Authenticator or Microsoft Authenticator) and enter the 6-digit code to confirm.',
     N'टू-फैक्टर ऑथेंटिकेशन (2FA) कैसे चालू करें?',
     N'Settings > Account में जाकर Two-Factor Authentication चालू करें, QR कोड को ऑथेंटिकेटर ऐप से स्कैन करें और 6-अंकों का कोड डालकर कन्फर्म करें।',
     N'Two-Factor Authentication (2FA) kaise enable karein?',
     N'Settings > Account mein jaakar 2FA enable karein, authenticator app se QR code scan karein aur 6-digit code daalkar confirm karein.',
     3, 1),

    (N'Common', NULL,
     N'How do I quickly jump to any page or use the AI assistant?',
     N'Press Ctrl+K or / anywhere in the app to open quick navigation, or type in the sidebar search box. You can also open the AI Assistant from the sidebar to ask questions about your schedule, fees, or how to use the system.',
     N'किसी भी पेज पर जल्दी कैसे जाएं या AI असिस्टेंट कैसे उपयोग करें?',
     N'क्विक नेविगेशन के लिए Ctrl+K या / दबाएं। अपने शेड्यूल, फीस या सिस्टम से जुड़े सवाल पूछने के लिए साइडबार से AI Assistant खोलें।',
     N'Kisi bhi page par jaldi kaise jaayein ya AI Assistant kaise use karein?',
     N'Quick navigation ke liye Ctrl+K ya / dabayein. Apne schedule, fees ya app ke baare mein poochhne ke liye sidebar se AI Assistant kholein.',
     4, 1),

    -- Admin FAQs
    (N'Admin', NULL,
     N'How do I add a new student or faculty member?',
     N'Open Admin > Students & Users and click Add person. Enter their full name, email, role (Student, Faculty, or Admin), and course/department. They will receive login credentials or a verification email if Mail Center is configured.',
     N'नया छात्र या फैकल्टी सदस्य कैसे जोड़ें?',
     N'Admin > Students & Users खोलें और Add person पर क्लिक करें। नाम, ईमेल, रोल और कोर्स भरें। मेल कॉन्फ़िगर होने पर उन्हें लॉगिन विवरण ईमेल से मिल जाएगा।',
     N'Naya student ya faculty member kaise add karein?',
     N'Admin > Students & Users kholein aur Add person par click karein. Naam, email, role aur course bharein.',
     10, 1),

    (N'Admin', NULL,
     N'How do I configure Gmail or Outlook in Mail Center?',
     N'Open Mail Center > Setup, click a provider preset (Gmail, Outlook, Yahoo, or Zoho), enter your email address and a 16-character App Password (from Google Account > Security > App passwords), then click Save account and Test.',
     N'Mail Center में Gmail या Outlook कैसे सेटअप करें?',
     N'Mail Center > Setup खोलें, Gmail/Outlook प्रीसेट चुनें, अपना ईमेल और App Password डालें, फिर Save account और Test पर क्लिक करें।',
     N'Mail Center mein Gmail ya Outlook kaise configure karein?',
     N'Mail Center > Setup kholein, Gmail ya Outlook preset select karein, apna email aur App Password daalein, phir Save account aur Test click karein.',
     11, 1),

    (N'Admin', NULL,
     N'How do I create and publish a fee structure?',
     N'Open Admin > Fee Structures, select a course and academic session, add fee heads (Tuition, Lab, Library, etc.) with due dates, and click Publish. Published fee plans immediately appear on students'' Fees & Payments pages.',
     N'फीस स्ट्रक्चर कैसे बनाएं और पब्लिश करें?',
     N'Admin > Fee Structures खोलें, कोर्स और सेशन चुनें, फीस हेड जोड़ें और Publish पर क्लिक करें।',
     N'Fee structure kaise banayein aur publish karein?',
     N'Admin > Fee Structures kholein, course aur session select karein, fee items add karein aur Publish par click karein.',
     12, 1),

    (N'Admin', NULL,
     N'How do I create and publish an Online Test?',
     N'Open Admin > Online Tests, create a test with subject, duration, and schedule window, add questions from the question bank or inline, configure proctoring options if needed, and click Publish.',
     N'ऑनलाइन टेस्ट कैसे बनाएं और पब्लिश करें?',
     N'Admin > Online Tests खोलें, विषय और समय चुनें, प्रश्न जोड़ें और Publish पर क्लिक करें।',
     N'Online Test kaise banayein aur publish karein?',
     N'Admin > Online Tests kholein, subject aur duration set karein, questions add karein aur Publish karein.',
     13, 1),

    (N'Admin', NULL,
     N'How do I back up or restore the database?',
     N'Open Admin > Backup & Restore to download a full .bak database backup or restore from an existing backup file. Always create a backup before bulk imports or major updates.',
     N'डेटाबेस का बैकअप या रीस्टोर कैसे करें?',
     N'Admin > Backup & Restore खोलें और नया बैकअप बनाएं या पुरानी बैकअप फ़ाइल से रीस्टोर करें।',
     N'Database backup ya restore kaise karein?',
     N'Admin > Backup & Restore kholein aur backup download karein ya existing file se restore karein.',
     14, 1),

    (N'Admin', NULL,
     N'How do I approve pending student or staff registrations?',
     N'Open Admin > People / Approvals to review self-registered accounts. You can approve or reject pending requests individually or in bulk.',
     N'पेंडिंग रजिस्ट्रेशन को कैसे अप्रूव करें?',
     N'Admin > People खोलें और पेंडिंग रजिस्ट्रेशन की समीक्षा करके Approve या Reject करें।',
     N'Pending registrations kaise approve karein?',
     N'Admin > People kholein aur pending requests ko Approve ya Reject karein.',
     15, 1),

    -- Faculty FAQs
    (N'Faculty', NULL,
     N'How do I mark daily class attendance?',
     N'Open Faculty > Take Attendance, choose your course, subject, and date. Everyone defaults to Present—uncheck or mark Absent/Late for exceptions and click Save Attendance.',
     N'दैनिक उपस्थिति (Attendance) कैसे दर्ज करें?',
     N'Faculty > Take Attendance खोलें, कोर्स, विषय और तारीख चुनें, अनुपस्थित छात्रों को मार्क करें और Save Attendance पर क्लिक करें।',
     N'Daily class attendance kaise mark karein?',
     N'Faculty > Take Attendance kholein, course, subject aur date select karein, absent students ko mark karein aur Save karein.',
     20, 1),

    (N'Faculty', NULL,
     N'How do I enter exam marks for students?',
     N'Open Faculty > Marks & Results, select the exam and subject, type marks inline for each student, and click Save. Students can view results once the administrator publishes them.',
     N'छात्रों के अंक (Marks) कैसे दर्ज करें?',
     N'Faculty > Marks & Results खोलें, परीक्षा और विषय चुनें, अंक भरें और Save करें।',
     N'Students ke marks kaise enter karein?',
     N'Faculty > Marks & Results kholein, exam aur subject select karein, marks fill karein aur Save karein.',
     21, 1),

    (N'Faculty', NULL,
     N'How do I email my class or send an announcement?',
     N'Open Mail Center > Compose, choose your course under Audience, write your subject and message (you can use {{name}} merge tags), and click Send now or Schedule. You can also post notices under Announcements.',
     N'अपनी क्लास को ईमेल या सूचना कैसे भेजें?',
     N'Mail Center > Compose खोलें, Audience में अपना कोर्स चुनें, संदेश लिखें और Send now पर क्लिक करें।',
     N'Apni class ko email ya announcement kaise bhejein?',
     N'Mail Center > Compose kholein, Audience mein apna course select karein, message likhein aur Send now click karein.',
     22, 1),

    (N'Faculty', NULL,
     N'How do I reply to student complaints?',
     N'Open Faculty > Complaint Replies, select an open ticket, write your response in the thread, and update the status to Resolved when the issue is addressed.',
     N'छात्रों की शिकायतों का जवाब कैसे दें?',
     N'Faculty > Complaint Replies खोलें, ओपन टिकट चुनें, जवाब लिखें और समस्या हल होने पर Resolved मार्क करें।',
     N'Student complaints ka reply kaise dein?',
     N'Faculty > Complaint Replies kholein, open ticket select karein, reply likhein aur issue solve hone par Resolved set karein.',
     23, 1),

    -- Student FAQs
    (N'Student', NULL,
     N'Where can I check my timetable and today''s classes?',
     N'Your Student Dashboard shows today''s classes and upcoming deadlines. Open My Timetable from the sidebar to see your complete weekly schedule.',
     N'मैं अपना टाइमटेबल और आज की क्लास कहां देख सकता हूं?',
     N'आपका Student Dashboard आज की क्लास दिखाता है। पूरा साप्ताहिक शेड्यूल देखने के लिए साइडबार से My Timetable खोलें।',
     N'Apna timetable aur aaj ki classes kahan dekhein?',
     N'Aapke Student Dashboard par aaj ki classes dikhti hain. Poora weekly schedule dekhne ke liye sidebar se My Timetable kholein.',
     30, 1),

    (N'Student', NULL,
     N'How do I check my attendance percentage and exam results?',
     N'Open Student > Attendance for subject-wise attendance percentages and missed dates. Open Student > Results to view published marks, grades, and downloadable scorecards.',
     N'मैं अपनी उपस्थिति प्रतिशत और परीक्षा परिणाम कैसे देखूं?',
     N'विषयवार उपस्थिति के लिए Student > Attendance और प्रकाशित अंक व ग्रेड देखने के लिए Student > Results खोलें।',
     N'Apni attendance percentage aur exam results kaise dekhein?',
     N'Subject-wise attendance ke liye Student > Attendance aur published marks dekhne ke liye Student > Results kholein.',
     31, 1),

    (N'Student', NULL,
     N'How do I pay my fees online and download a receipt?',
     N'Open Student > Fees & Payments, find any pending fee instalment, and click Pay online. After payment completes (or in Demo mode), you can download the official PDF/HTML receipt right from the same page.',
     N'मैं ऑनलाइन फीस कैसे भरूं और रसीद कैसे डाउनलोड करूं?',
     N'Student > Fees & Payments खोलें, बकाया फीस पर Pay online क्लिक करें। भुगतान के बाद आप वहीं से रसीद डाउनलोड कर सकते हैं।',
     N'Online fees kaise pay karein aur receipt kaise download karein?',
     N'Student > Fees & Payments kholein, pending fee par Pay online click karein. Payment ke baad aap wahin se receipt download kar sakte hain.',
     32, 1),

    (N'Student', NULL,
     N'How do I take an Online Test?',
     N'Open Student > Online Tests to see active and upcoming tests. Click Start test during the scheduled window, answer each question, and submit before the timer runs out. Avoid switching tabs if proctoring is enabled.',
     N'ऑनलाइन टेस्ट कैसे दें?',
     N'Student > Online Tests खोलें और सक्रिय टेस्ट पर Start test क्लिक करें। समय समाप्त होने से पहले सबमिट करें।',
     N'Online Test kaise dein?',
     N'Student > Online Tests kholein aur active test par Start test click karein. Timer khatam hone se pehle submit karein.',
     33, 1),

    (N'Student', NULL,
     N'How do I raise a complaint or request leave?',
     N'Open Student > Complaints to submit a ticket to faculty or administration, or use Leave Requests to apply for absence with dates and a reason. You can track replies directly on the same page.',
     N'शिकायत कैसे दर्ज करें या छुट्टी के लिए आवेदन कैसे करें?',
     N'शिकायत दर्ज करने के लिए Student > Complaints खोलें या छुट्टी के लिए Leave Requests का उपयोग करें।',
     N'Complaint kaise raise karein ya leave ke liye apply kaise karein?',
     N'Complaint ke liye Student > Complaints kholein ya chhutti ke liye Leave Requests use karein.',
     34, 1);

    INSERT INTO dbo.SchemaMigrations (ScriptName) VALUES ('31_HelpFaqRich.sql');
END
GO
