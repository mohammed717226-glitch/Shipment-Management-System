# نظام إدارة وتتبع الشحنات | Shipment Management & Tracking System

نظام مكتبي متكامل لإدارة شركات الشحن والطرود وتتبّع مسار الشحنات، مطوّر بلغة **C# (.NET Framework WinForms)** ومربوط بقاعدة بيانات **Microsoft SQL Server**.

An integrated desktop application for managing shipping operations, branches, employees, and customer shipment tracking, built with **C# (.NET Framework WinForms)** and **Microsoft SQL Server**.

---

## المميزات والواجهات الرئيسية | Key Features & Screens

1. **تسجيل الدخول وبوابة العملاء (`Form1`):** نظام مصادقة للموظفين والمديرين مع زر وصول مباشر لبوابة تتبّع العملاء.
2. **القائمة الرئيسية (`frmMain`):** لوحة تحكم مركزية للتنقل السريع بين أقسام النظام.
3. **إضافة شحنة جديدة (`frmAddShipment`):** تسجيل بيانات المرسل والمستلم، نوع الشحنة، الوزن، الفرع، وحساب التكلفة الإجمالية.
4. **تحديث مسار الشحنة (`frmUpdateStatus`):** البحث برقم الشحنة وتحديث حالتها والفرع الحالي.
5. **إدارة الفروع (`frmBranches`):** إضافة وتحديث وحذف بيانات الفروع والمحافظات.
6. **إدارة الموظفين (`frmEmployees`):** إدارة حسابات الموظفين، الصلاحيات، وتوزيعهم على الفروع.
7. **واجهة استعلام العميل (`frmCustomerPortal`):** تمكين العملاء من الاستعلام عن حالة شحناتهم وموقعها الحالي وتاريخ آخر تحديث.

---

## هيكلية المشروع | Project Structure

```text
Shipment_Management_System/
├── Database/
│   └── Database.sql              # ملف إنشاء قاعدة البيانات والجداول والبيانات (Schema & Data)
├── Screenshots/                  # لقطات شاشة لواجهات النظام
├── Shipment_Management_System/   # الكود المصدري للمشروع (C# WinForms)
├── .gitignore                    # تجاهل الملفات المؤقتة
└── README.md                     # ملف التوثيق والتعليمات
```

---

## خطوات التشغيل | Setup & Installation

1. **استنساخ المستودع (Clone):**
   ```bash
   git clone [https://github.com/mohammed717226-glitch/Shipment-Management-System.git](https://github.com/mohammed717226-glitch/Shipment-Management-System.git)
   ```
2. **إعداد قاعدة البيانات (Database Setup):**
   * افتح برنامج **SQL Server Management Studio (SSMS)**.
   * افتح ملف `Database/Database.sql` وقم بتنفيذه (`Execute`) لإنشاء قاعدة البيانات والجداول تلقائياً.
3. **ضبط جملة الاتصال (Connection String):**
   * افتح المشروع في **Visual Studio**.
   * تأكد من مطابقة اسم السيرفر في ملف `DatabaseHelper.cs` (مضبوط افتراضياً على `.`) مع اسم السيرفر على جهازك.
4. **تشغيل النظام:**
   * اضغط على **Start** في Visual Studio لتشغيل التطبيق.

---

## لقطات من النظام | Screenshots

| تسجيل الدخول (Login) | تسجيل الدخول 2 (Login View) |
| :---: | :---: |
| ![Login](Screenshots/Login.png) | ![Login 1](Screenshots/Login1.png) |

| القائمة الرئيسية (Dashboard) | إضافة شحنة (Add Shipment) |
| :---: | :---: |
| ![Dashboard](Screenshots/Dashbourd.png) | ![Add Shipment](Screenshots/Add%20Shipment%20From%20Dashbourd.png) |

| تحديث الحالة (Update Status) | إدارة الفروع (Branches Management) |
| :---: | :---: |
| ![Update Status](Screenshots/Update%20Status%20From%20Dashbourd.png) | ![Branches](Screenshots/Bransh%20Management%20From%20Dashbourd.png) |

| إدارة الموظفين (Employees Management) | بوابة استعلام العميل (Customer Portal) |
| :---: | :---: |
| ![Employees](Screenshots/Empolyees%20Management%20From%20Dashbourd.png) | ![Customer Portal](Screenshots/CustomerProtal.png) |

| تفاصيل استعلام العميل (Customer Portal Details) |
| :---: |
| ![Customer Portal 1](Screenshots/CustomerProtal1.png) |