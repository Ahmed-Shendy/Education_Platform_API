# 🎓 Education Platform API

منصة تعليمية شاملة وحديثة مبنية باستخدام **ASP.NET Core 8.0** توفر حلول إدارة تعليمية متكاملة للمدارس والمراكز التعليمية.

---

## 📋 جدول المحتويات

- [نظرة عامة](#نظرة-عامة)
- [المميزات الرئيسية](#المميزات-الرئيسية)
- [البنية التحتية للمشروع](#البنية-التحتية-للمشروع)
- [المتطلبات](#المتطلبات)
- [التثبيت والإعداد](#التثبيت-والإعداد)
- [التكنولوجيا المستخدمة](#التكنولوجيا-المستخدمة)
- [أنظمة المستخدمين](#أنظمة-المستخدمين)
- [النماذج الأساسية](#النماذج-الأساسية)
- [المميزات الأمان](#المميزات-الأمان)
- [الخدمات الرئيسية](#الخدمات-الرئيسية)
- [واجهة برمجية REST](#واجهة-برمجية-rest)
- [المساهمة](#المساهمة)

---

## 🌟 نظرة عامة

**Education Platform API** هي منصة تعليمية متقدمة تهدف إلى تسهيل عمليات الإدارة التعليمية والتفاعل بين الطلاب والمعلمين والأولياء والإداريين. المنصة توفر:

- ✅ إدارة شاملة للطلاب والمعلمين والأولياء
- ✅ إدارة الدورات والمقررات الدراسية
- ✅ جدولة الفصول والجداول الأكاديمية
- ✅ إدارة الخطط الدراسية والسنوات الأكاديمية
- ✅ نظام تسجيل الحضور والغياب
- ✅ إدارة الأسعار والخصومات
- ✅ نظام المراجعات والتطبيقات

---

## ✨ المميزات الرئيسية

### 🔐 الأمان والمصادقة
- **JWT Token Authentication**: نظام مصادقة محمي بـ JWT
- **Refresh Token Mechanism**: آلية تحديث التوكنات تلقائياً
- **Role-Based Authorization**: تفويضات مبنية على الأدوار
- **Account Lockout Protection**: حماية من محاولات الدخول المتكررة
- **Email Verification**: التحقق من البريد الإلكتروني عند التسجيل

### 📚 إدارة المحتوى التعليمي
- إنشاء وإدارة الدورات والمقررات الدراسية
- تنظيم المقررات حسب المراحل والفصول الدراسية
- ربط المعلمين بالدورات والفصول
- إدارة تفاصيل المقررات (الفيديوهات والملفات)

### 👥 إدارة المستخدمين
- **أربع فئات رئيسية من المستخدمين**: طالب، معلم، ولي أمر، إدارة
- ملفات شاملة لكل مستخدم
- إدارة البيانات الشخصية والتعليمية
- نظام البحث والفلترة المتقدم

### 💰 نظام الأسعار والخصومات
- إدارة أسعار المقررات والخطط الدراسية
- نظام الخصومات الديناميكي
- كود خصم قابل للتخصيص
- خصومات خاصة بالوظائف والمهن

### 📅 الجدولة والتنظيم الأكاديمي
- إدارة السنوات الأكاديمية
- تحديد الفصول الدراسية
- جدولة المحاضرات والفصول
- إدارة أوقات الدروس والجداول الزمنية

### 📊 التقارير والإحصائيات
- عرض تفاصيل الطلاب والالتحاقات
- إحصائيات الدورات والمراحل
- تقارير الحضور والغياب
- معالجة ملفات Excel للبيانات الضخمة

### 🔔 الخدمات الخلفية
- **Hangfire Dashboard**: لإدارة المهام في الخلفية
- **تنظيف Refresh Tokens**: حذف تلقائي للتوكنات المنتهية الصلاحية كل 3 أيام
- **معالجة بيانات ضخمة**: دعم استيراد وتصدير ملفات Excel

---

## 🏗️ البنية التحتية للمشروع

```
Education Platform/
├── Models/                          # نماذج البيانات (Entities)
│   ├── User.cs                     # المستخدم الأساسي
│   ├── Student.cs                  # نموذج الطالب
│   ├── Teacher.cs                  # نموذج المعلم
│   ├── Parent.cs                   # نموذج ولي الأمر
│   ├── Course.cs                   # نموذج المقرر الدراسي
│   ├── Plan.cs                     # نموذج الخطة الدراسية
│   ├── AcademicYear.cs             # نموذج السنة الأكاديمية
│   ├── Semester.cs                 # نموذج الفصل الدراسي
│   ├── Stage.cs                    # نموذج المرحلة
│   ├── StudyLevel.cs               # نموذج المستوى الدراسي
│   ├── School_Class.cs             # نموذج الفصل (الفئة)
│   └── DbContext/
│       └── ApplicationDbContext.cs # سياق قاعدة البيانات
├── Entity/                          # كائنات DTOs والطلبات
│   ├── User/                       # كائنات خاصة بالمستخدمين
│   │   └── DefaultRoles.cs         # الأدوار الافتراضية
│   ├── Student/                    # كائنات خاصة بالطلاب
│   ├── Teacher/                    # كائنات خاصة بالمعلمين
│   ├── Parent/                     # كائنات خاصة بأولياء الأمور
│   ├── Admin/                      # كائنات خاصة بالإدارة
│   ├── Plans/                      # كائنات خاصة بالخطط
│   ├── Courses/                    # كائنات خاصة بالمقررات
│   └── Shared/                     # كائنات مشتركة
├── Services/                        # خدمات الأعمال
│   ├── AuthenticateServices.cs     # خدمات المصادقة
│   ├── CourseServices.cs           # خدمات المقررات
│   ├── StudentServices.cs          # خدمات الطلاب
│   ├── TeacherServices.cs          # خدمات المعلمين
│   ├── ParentServices.cs           # خدمات أولياء الأمور
│   ├── AdminServices.cs            # خدمات الإدارة
│   └── IServices/                  # الواجهات (Interfaces)
├── Controllers/                     # متحكمات API
│   ├── AuthController.cs           # التحكم بالمصادقة
│   ├── StudentController.cs        # التحكم بالطلاب
│   ├── TeacherController.cs        # التحكم بالمعلمين
│   ├── CourseController.cs         # التحكم بالمقررات
│   └── ...                         # متحكمات أخرى
├── Authentication/                  # مكونات المصادقة
│   ├── token.cs                    # فئة توليد JWT
│   └── Itoken.cs                   # واجهة التوكن
├── Errors/                          # فئات الأخطاء المخصصة
│   ├── UserErrors.cs               # أخطاء المستخدم
│   ├── CourseErrors.cs             # أخطاء المقررات
│   ├── StageErrors.cs              # أخطاء المراحل
│   └── AcademicYearErrors.cs       # أخطاء السنة الأكاديمية
├── Settings/                        # إعدادات التطبيق
│   ├── JwtOptions.cs               # إعدادات JWT
│   └── DefaultUsers.cs             # المستخدمون الافتراضيون
├── Configuration/                   # تكوينات قاعدة البيانات
├── Migrations/                      # ترحيل قاعدة البيانات
├── wwwroot/                         # الملفات الثابتة
│   ├── images/                     # صور المستخدمين والمقررات
│   └── files/                      # ملفات الدورات
├── Program.cs                       # نقطة البداية والإعدادات
├── DependencyInjection.cs          # حقن التبعيات
├── GlobalUsings.cs                 # الـ usings العامة
└── Education Platform.csproj       # ملف المشروع
```

---

## 🔧 المتطلبات

### متطلبات النظام
- **.NET 8.0 SDK** أو أحدث
- **SQL Server 2019** أو أحدث (أو أي قاعدة بيانات مدعومة من Entity Framework)
- **Visual Studio 2022** (موصى به)
- **Git**

### متطلبات الحزم الخارجية
جميع الحزم المطلوبة موجودة في ملف `Education Platform.csproj`:

```xml
- EPPlus (معالجة ملفات Excel)
- FluentValidation (التحقق من صحة البيانات)
- Hangfire (المهام في الخلفية)
- MailKit (إرسال البريد الإلكتروني)
- Mapster (تحويل الكائنات)
- Microsoft.AspNetCore.Authentication.JwtBearer (JWT)
- Microsoft.AspNetCore.Identity.EntityFrameworkCore (إدارة المستخدمين)
- Microsoft.EntityFrameworkCore (ORM)
- Swashbuckle.AspNetCore (Swagger/OpenAPI)
```

---

## 📥 التثبيت والإعداد

### 1️⃣ استنساخ المستودع
```bash
git clone https://github.com/Ahmed-Shendy/Education_Platform_API.git
cd Education_Platform_API
```

### 2️⃣ استعادة الحزم
```bash
dotnet restore
```

### 3️⃣ إعداد قاعدة البيانات

#### تحديث سلسلة الاتصال
قم بتحديث `appsettings.json` أو `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=EducationPlatformDB;Trusted_Connection=true;"
  },
  "JwtSettings": {
    "Key": "your-secret-key-here-at-least-32-characters-long",
    "Issuer": "EducationPlatform",
    "Audience": "EducationPlatformUsers",
    "ExpiryMinutes": 30
  },
  "HangfireSettings": {
    "Username": "admin",
    "Password": "password123"
  }
}
```

#### تطبيق الترحيلات
```bash
dotnet ef database update
```

أو يمكن استخدام Package Manager Console:
```powershell
Update-Database
```

### 4️⃣ تشغيل التطبيق
```bash
dotnet run
```

سيكون التطبيق متاحاً على `https://localhost:5001` أو `http://localhost:5000`

### 5️⃣ الدخول إلى Swagger
زيارة `https://localhost:5001/swagger` لعرض جميع endpoints المتاحة

---

## 🛠️ التكنولوجيا المستخدمة

| التكنولوجيا | الإصدار | الاستخدام |
|----------|---------|---------|
| **ASP.NET Core** | 8.0 | إطار العمل الرئيسي |
| **Entity Framework Core** | 9.0.7 | ORM لإدارة قاعدة البيانات |
| **SQL Server** | 2019+ | قاعدة البيانات |
| **JWT (JSON Web Tokens)** | - | المصادقة والتفويض |
| **Identity Framework** | 8.0.18 | إدارة المستخدمين والأدوار |
| **Hangfire** | 1.8.20 | المهام المجدولة في الخلفية |
| **Fluent Validation** | 11.11.0 | التحقق من صحة البيانات |
| **Mapster** | 7.4.0 | تحويل الكائنات (Object Mapping) |
| **MailKit** | 4.12.0 | إرسال البريد الإلكتروني |
| **EPPlus** | 6.2.19 | معالجة ملفات Excel |
| **Swagger/OpenAPI** | 6.6.2 | توثيق API تفاعلي |

---

## 👥 أنظمة المستخدمين

المنصة تدعم **4 أنماط رئيسية** من المستخدمين:

### 1. 🎓 **الطالب (Student)**

**الخصائص الرئيسية:**
- البيانات الشخصية (الاسم، تاريخ الميلاد، الصورة الشخصية)
- البيانات التعليمية (المرحلة، المستوى الدراسي، الفصل الدراسي)
- حالة الدفع والنشاط
- الخطة الدراسية والجدول الزمني

**الوظائف الرئيسية:**
- الالتحاق بالخطط والمقررات الدراسية
- عرض جداول الفصول
- تتبع الحضور والغياب
- الاطلاع على درجات الامتحانات

### 2. 👨‍🏫 **المعلم (Teacher)**

**الخصائص الرئيسية:**
- شهادات وملفات احترافية
- حالة العمل والجهة الموظفة
- أرقام الاتصال والبريد الإلكتروني
- نسبة الخصم على الدورات

**الوظائف الرئيسية:**
- إدارة الفصول والمقررات الموكلة له
- تسجيل الحضور والغياب
- إدارة درجات الطلاب
- عرض قائمة الطلاب المسجلين
- إدارة الجداول الزمنية

### 3. 👨‍👩‍👧 **ولي الأمر (Parent)**

**الخصائص الرئيسية:**
- تفاصيل الاتصال والعمل
- تاريخ توظيف الخصومات
- إدارة الأطفال التابعين
- تطبيقات الالتحاق

**الوظائف الرئيسية:**
- إدارة بيانات أطفاله
- تطبيق الخطط الدراسية لأطفاله
- تتبع تقدم الطالب الدراسي
- الاستفادة من الخصومات الخاصة

### 4. ⚙️ **الإدارة (Admin)**

**الخصائص الرئيسية:**
- صلاحيات إدارية كاملة
- إدارة جميع المستخدمين
- إدارة المحتوى التعليمي

**الوظائف الرئيسية:**
- إنشاء وإدارة المستخدمين (طلاب، معلمين، أولياء)
- إدارة الخطط والمقررات الدراسية
- إدارة السنوات الأكاديمية والفصول
- إدارة الأسعار والخصومات
- عرض التقارير والإحصائيات

---

## 📊 النماذج الأساسية

### User (المستخدم)
```csharp
public class User : IdentityUser
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string? ThirdName { get; set; }
    
    public DateOnly? BirthDate { get; set; }
    public string? SSN { get; set; } // رقم الهوية
    
    public string? Country { get; set; }
    public string? Governorate { get; set; }
    public string? Photo { get; set; }
    public string? Gender { get; set; }
    public string? ConfirmCode { get; set; }
    public DateTime? ConfirmCodeExpiresAt { get; set; }
    
    // العلاقات
    public virtual Student? Student { get; set; }
    public virtual Teacher? Teacher { get; set; }
    public virtual Parent? Parent { get; set; }
    public virtual Admin? Admin { get; set; }
    
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; }
    public virtual ICollection<ContactUs> ContactUs { get; set; }
}
```

### Course (المقرر الدراسي)
```csharp
public class Course
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public int? StageId { get; set; }
    public int SemesterId { get; set; }
    public int StudyLevelId { get; set; }
    public int AcademicYearId { get; set; }
    
    [Precision(18, 2)]
    public decimal Price { get; set; }
    [Precision(5, 2)]
    public decimal DiscountPercentage { get; set; } = 0;
    
    // العلاقات
    public Stage? Stage { get; set; }
    public Semester Semester { get; set; }
    public StudyLevel StudyLevel { get; set; }
    public AcademicYear AcademicYear { get; set; }
    public ICollection<StudentCourse> StudentCourses { get; set; }
    public ICollection<CoursesPlan> CoursesPlans { get; set; }
    public ICollection<TeacherCourse> TeacherCourses { get; set; }
}
```

### Plan (الخطة الدراسية)
```csharp
public class Plan
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    // العلاقات
    public ICollection<Plans_Levels> Plans_Levels { get; set; }
    public ICollection<Student> Students { get; set; }
    public ICollection<CoursesPlan> CoursesPlans { get; set; }
}
```

---

## 🔒 المميزات الأمان

### 🔐 المصادقة والتفويض
- **JWT Token**: توكن آمن للمصادقة
- **Refresh Token**: تحديث تلقائي للتوكنات
- **Role-Based Authorization**: تفويضات حسب الأدوار
- **Email Verification**: التحقق من البريد

### 🛡️ رؤوس الأمان
```
X-Frame-Options: SAMEORIGIN
X-Content-Type-Options: nosniff
X-XSS-Protection: 1; mode=block
```

### 🔒 حماية كلمة المرور
- طول أدنى 8 أحرف
- بها أرقام وأحرف كبيرة وصغيرة
- منع معاودة المحاولة بعد 5 محاولات فاشلة

---

## 🚀 الخدمات الرئيسية

### 1. AuthenticateServices
- تسجيل الدخول والخروج
- التسجيل والتحقق من البريد
- تحديث التوكن
- إعادة تعيين كلمة المرور

### 2. CourseServices
- إنشاء وإدارة المقررات
- ربط المقررات بالخطط
- إدارة الأسعار والخصومات

### 3. StudentServices
- إنشاء وإدارة حسابات الطلاب
- تسجيل الطلاب في المقررات
- إدارة الحضور والغياب

### 4. TeacherServices
- إنشاء وإدارة حسابات المعلمين
- ربط المعلمين بالمقررات
- إدارة الجداول الزمنية

### 5. AdminServices
- إدارة المراحل والمستويات الدراسية
- إدارة السنوات والفصول الأكاديمية
- إدارة الخصومات والأسعار

---

## 📡 واجهة برمجية REST

### نقاط نهاية المصادقة

#### تسجيل دخول
```http
POST /api/auth/login
Content-Type: application/json

{
    "email": "user@example.com",
    "password": "Password123"
}
```

#### تحديث التوكن
```http
POST /api/auth/refresh-token
Content-Type: application/json

{
    "userId": "user-id",
    "refreshToken": "refresh-token"
}
```

### نقاط نهاية الطلاب
```http
GET /api/student              # جميع الطلاب
GET /api/student/{id}         # طالب معين
POST /api/student             # إنشاء طالب جديد
PUT /api/student/{id}         # تعديل بيانات الطالب
```

### نقاط نهاية المقررات
```http
GET /api/course               # جميع المقررات
GET /api/course/{id}          # مقرر معين
POST /api/course              # إنشاء مقرر جديد
PUT /api/course/{id}          # تعديل المقرر
DELETE /api/course/{id}       # حذف المقرر
```

### لوحة تحكم Hangfire
```
https://localhost:5001/jobs
```

---

## 🤝 المساهمة

نرحب بالمساهمات! لتساهم:

1. Fork المستودع
2. أنشئ فرع جديد `git checkout -b feature/amazing-feature`
3. اكتب التغييرات `git commit -m 'إضافة ميزة'`
4. Push إلى الفرع `git push origin feature/amazing-feature`
5. افتح Pull Request

---

## 📄 الترخيص

هذا المشروع مرخص تحت MIT License.

---

## 📞 التواصل والدعم

- **GitHub Issues**: للإبلاغ عن الأخطاء
- **Discussions**: للنقاشات والاقتراحات

---

**Made with ❤️ by Ahmed Shendy** 🚀
