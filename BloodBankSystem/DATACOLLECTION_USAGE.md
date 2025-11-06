# شرح نظام DataCollection - كيفية الاستخدام

## نظرة عامة

نظام DataCollection هو نظام تخزين في الذاكرة (In-Memory Storage) مصمم خصيصاً لهذا المشروع. يوفر واجهة برمجية سهلة الاستخدام لإدارة البيانات دون الحاجة لقاعدة بيانات خارجية.

## الفئات الرئيسية

### 1. DataStore<T>

هذه الفئة العامة (Generic Class) تعمل كحاوية لتخزين أي نوع من البيانات.

#### الخصائص
- Thread-Safe: آمن للاستخدام في بيئة متعددة الخيوط
- Generic: يمكن استخدامه مع أي نوع بيانات
- LINQ Support: يدعم استعلامات LINQ

#### الوظائف الأساسية

```csharp
// إنشاء مخزن بيانات جديد
var donorStore = new DataStore<Donor>();

// 1. إضافة عنصر واحد
donorStore.Add(newDonor);

// 2. إضافة عدة عناصر
donorStore.AddRange(listOfDonors);

// 3. الحصول على جميع العناصر
List<Donor> allDonors = donorStore.GetAll();

// 4. البحث عن عناصر (Find)
List<Donor> results = donorStore.Find(d => d.Age > 25);
List<Donor> oPositiveDonors = donorStore.Find(d => d.BloodType == BloodType.OPositive);

// 5. البحث عن عنصر واحد (FindOne)
Donor specificDonor = donorStore.FindOne(d => d.Id == "some-id");

// 6. تحديث عنصر
bool success = donorStore.Update(d => d.Id == donorId, updatedDonor);

// 7. حذف عناصر
int deletedCount = donorStore.Delete(d => d.Age < 18);

// 8. حذف عنصر واحد
bool deleted = donorStore.DeleteOne(d => d.Id == donorId);

// 9. عد العناصر
int totalCount = donorStore.Count();
int eligibleCount = donorStore.Count(d => d.IsEligibleToDonate);

// 10. التحقق من الوجود
bool exists = donorStore.Exists(d => d.PhoneNumber == "0123456789");

// 11. مسح جميع البيانات
donorStore.Clear();
```

### 2. BloodBankDatabase

هذه الفئة تمثل قاعدة البيانات الرئيسية وتستخدم نمط Singleton.

```csharp
// الحصول على نسخة قاعدة البيانات (Singleton)
var db = BloodBankDatabase.Instance;

// الوصول إلى المجموعات المختلفة
db.Donors        // DataStore<Donor>
db.BloodUnits    // DataStore<BloodUnit>
db.Patients      // DataStore<Patient>
db.BloodRequests // DataStore<BloodRequest>

// إعادة تعيين قاعدة البيانات
db.Reset();

// الحصول على الإحصائيات
var stats = db.GetStats();
```

## أمثلة عملية

### مثال 1: إضافة متبرع جديد

```csharp
var db = BloodBankDatabase.Instance;

var newDonor = new Donor
{
    Name = "محمد أحمد",
    Age = 28,
    BloodType = BloodType.APositive,
    PhoneNumber = "0123456789",
    Email = "mohamed@example.com"
};

// إضافة المتبرع إلى المجموعة
db.Donors.Add(newDonor);
```

### مثال 2: البحث عن متبرعين حسب فصيلة الدم

```csharp
var db = BloodBankDatabase.Instance;

// البحث عن جميع المتبرعين بفصيلة O+
var oPositiveDonors = db.Donors.Find(d => d.BloodType == BloodType.OPositive);

Console.WriteLine($"عدد المتبرعين بفصيلة O+: {oPositiveDonors.Count}");
foreach (var donor in oPositiveDonors)
{
    Console.WriteLine($"- {donor.Name}");
}
```

### مثال 3: تحديث معلومات متبرع

```csharp
var db = BloodBankDatabase.Instance;

// البحث عن المتبرع
var donor = db.Donors.FindOne(d => d.Id == donorId);

if (donor != null)
{
    // تحديث المعلومات
    donor.PhoneNumber = "0987654321";
    donor.Email = "newemail@example.com";

    // حفظ التحديث
    db.Donors.Update(d => d.Id == donorId, donor);
}
```

### مثال 4: عرض وحدات الدم المتاحة

```csharp
var db = BloodBankDatabase.Instance;

// البحث عن جميع الوحدات المتاحة وغير منتهية الصلاحية
var availableUnits = db.BloodUnits.Find(b =>
    b.Status == BloodUnitStatus.Available &&
    !b.IsExpired()
);

// تجميع حسب فصيلة الدم
var groupedByType = availableUnits.GroupBy(b => b.BloodType);

foreach (var group in groupedByType)
{
    Console.WriteLine($"{group.Key.ToDisplayString()}: {group.Count()} وحدة");
}
```

### مثال 5: الحصول على الطلبات الحرجة

```csharp
var db = BloodBankDatabase.Instance;

// البحث عن الطلبات الحرجة المعلقة
var criticalRequests = db.BloodRequests.Find(r =>
    r.Priority == RequestPriority.Critical &&
    (r.Status == RequestStatus.Pending || r.Status == RequestStatus.Approved)
);

Console.WriteLine($"عدد الطلبات الحرجة: {criticalRequests.Count}");
```

### مثال 6: حذف المتبرعين غير النشطين

```csharp
var db = BloodBankDatabase.Instance;

// حذف المتبرعين الذين لم يتبرعوا منذ أكثر من 5 سنوات
int deletedCount = db.Donors.Delete(d =>
    d.LastDonationDate != DateTime.MinValue &&
    (DateTime.Now - d.LastDonationDate).TotalDays > 1825
);

Console.WriteLine($"تم حذف {deletedCount} متبرع غير نشط");
```

## استعلامات متقدمة باستخدام LINQ

```csharp
var db = BloodBankDatabase.Instance;

// 1. المتبرعين الأكثر تبرعاً
var topDonors = db.Donors.GetAll()
    .OrderByDescending(d => d.TotalDonations)
    .Take(10)
    .ToList();

// 2. متوسط عمر المتبرعين حسب فصيلة الدم
var averageAgeByBloodType = db.Donors.GetAll()
    .GroupBy(d => d.BloodType)
    .Select(g => new
    {
        BloodType = g.Key,
        AverageAge = g.Average(d => d.Age)
    })
    .ToList();

// 3. الوحدات التي ستنتهي خلال أسبوع
var expiringSoon = db.BloodUnits.GetAll()
    .Where(b => b.Status == BloodUnitStatus.Available)
    .Where(b => (b.ExpiryDate - DateTime.Now).TotalDays <= 7)
    .OrderBy(b => b.ExpiryDate)
    .ToList();

// 4. إحصائيات الطلبات حسب المستشفى
var requestsByHospital = db.BloodRequests.GetAll()
    .Join(db.Patients.GetAll(),
        r => r.PatientId,
        p => p.Id,
        (r, p) => new { Request = r, Patient = p })
    .GroupBy(x => x.Patient.Hospital)
    .Select(g => new
    {
        Hospital = g.Key,
        TotalRequests = g.Count(),
        TotalUnits = g.Sum(x => x.Request.UnitsRequired)
    })
    .ToList();
```

## مميزات نظام DataCollection

### 1. Thread Safety
جميع العمليات محمية بـ `lock` لضمان سلامة البيانات في بيئة متعددة الخيوط:

```csharp
lock (_lock)
{
    _data.Add(item);
}
```

### 2. Predicate-Based Queries
استخدام Predicates لإجراء استعلامات مرنة:

```csharp
// يمكن استخدام أي تعبير شرطي
var results = store.Find(item => item.Age > 25 && item.Name.StartsWith("A"));
```

### 3. Return New Copies
الوظائف تعيد نسخاً جديدة من البيانات لتجنب التعديلات غير المقصودة:

```csharp
public List<T> GetAll()
{
    lock (_lock)
    {
        return new List<T>(_data);  // نسخة جديدة
    }
}
```

## الفرق بين DataCollection وقواعد البيانات التقليدية

| DataCollection | قواعد البيانات التقليدية |
|---------------|-------------------------|
| تخزين في الذاكرة | تخزين على القرص |
| سرعة عالية جداً | سرعة متوسطة |
| البيانات مؤقتة | البيانات دائمة |
| لا يحتاج إعداد | يحتاج إعداد وتثبيت |
| مثالي للتطوير والاختبار | مثالي للإنتاج |
| بسيط وسهل الاستخدام | يحتاج معرفة SQL |

## متى نستخدم DataCollection؟

✅ **استخدمه عندما:**
- تطوير Prototype أو POC
- الاختبار والتجريب
- تطبيقات صغيرة ومتوسطة
- لا تحتاج لحفظ البيانات بشكل دائم
- تريد سرعة في التطوير

❌ **لا تستخدمه عندما:**
- تحتاج لحفظ البيانات بشكل دائم
- كمية البيانات كبيرة جداً
- تطبيقات متعددة المستخدمين
- تحتاج لـ Transactions معقدة
- بيئة الإنتاج (Production)

## التحويل إلى قاعدة بيانات حقيقية

إذا أردت لاحقاً التحويل إلى قاعدة بيانات حقيقية (SQL Server، MySQL، إلخ)، يمكنك:

1. إنشاء Interface للخدمات:
```csharp
public interface IDonorRepository
{
    void Add(Donor donor);
    Donor GetById(string id);
    List<Donor> GetAll();
    // ...
}
```

2. تنفيذ النسخة بـ DataCollection:
```csharp
public class DonorRepositoryMemory : IDonorRepository
{
    private DataStore<Donor> _store;
    // Implementation using DataCollection
}
```

3. تنفيذ النسخة بقاعدة بيانات:
```csharp
public class DonorRepositorySQL : IDonorRepository
{
    private DbContext _context;
    // Implementation using Entity Framework
}
```

هذا يسمح لك بتبديل التنفيذ بسهولة دون تغيير كود التطبيق!

## الخلاصة

نظام DataCollection هو حل عملي وسريع لتخزين البيانات في الذاكرة، مثالي للمشاريع التعليمية والتطبيقات الصغيرة. يوفر API بسيط وسهل الاستخدام مع دعم كامل لـ LINQ والاستعلامات المعقدة.
