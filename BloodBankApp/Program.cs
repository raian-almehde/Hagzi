using BloodBankApp.Models;
using BloodBankApp.Services;

namespace BloodBankApp
{
    public class Program
    {
        private static readonly DonorService donorService = new();
        private static readonly PatientService patientService = new();
        private static readonly DonationService donationService = new(donorService);

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("==============================");
                Console.WriteLine("   منظومة بنك الدم - الرئيسية   ");
                Console.WriteLine("==============================");
                Console.WriteLine("1. إدارة المتبرعين");
                Console.WriteLine("2. إدارة المرضى");
                Console.WriteLine("3. إدارة التبرعات");
                Console.WriteLine("4. تقرير المخزون");
                Console.WriteLine("0. خروج");
                Console.Write("اختر خياراً: ");
                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        DonorMenu();
                        break;
                    case "2":
                        PatientMenu();
                        break;
                    case "3":
                        DonationMenu();
                        break;
                    case "4":
                        ShowInventoryReport();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("خيار غير صحيح، حاول مرة أخرى.");
                        break;
                }
            }
        }

        private static void DonorMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("--- إدارة المتبرعين ---");
                Console.WriteLine("1. إضافة متبرع جديد");
                Console.WriteLine("2. تحديث معلومات متبرع");
                Console.WriteLine("3. حذف متبرع");
                Console.WriteLine("4. عرض كل المتبرعين");
                Console.WriteLine("5. البحث عن متبرع برقم الهوية");
                Console.WriteLine("0. رجوع");
                Console.Write("اختر خياراً: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        donorService.Add(CreateDonorFromInput());
                        Console.WriteLine("تمت إضافة المتبرع بنجاح.");
                        break;
                    case "2":
                        Console.Write("أدخل رقم الهوية: ");
                        var donorIdToUpdate = Console.ReadLine();
                        var existingDonor = donorService.FindByNationalId(donorIdToUpdate!);
                        if (existingDonor == null)
                        {
                            Console.WriteLine("لم يتم العثور على متبرع.");
                            break;
                        }
                        Console.WriteLine("أدخل المعلومات الجديدة (اترك الحقول فارغة للاحتفاظ بالقيمة الحالية):");
                        UpdateDonorFromInput(existingDonor);
                        Console.WriteLine("تم التحديث بنجاح.");
                        break;
                    case "3":
                        Console.Write("أدخل رقم الهوية: ");
                        var donorIdToDelete = Console.ReadLine();
                        if (donorService.Remove(donorIdToDelete!))
                        {
                            Console.WriteLine("تم الحذف بنجاح.");
                        }
                        else
                        {
                            Console.WriteLine("لم يتم العثور على متبرع بالرقم المدخل.");
                        }
                        break;
                    case "4":
                        foreach (var donor in donorService.GetAll())
                        {
                            Console.WriteLine(donor);
                        }
                        break;
                    case "5":
                        Console.Write("أدخل رقم الهوية: ");
                        var donorId = Console.ReadLine();
                        var donorFound = donorService.FindByNationalId(donorId!);
                        Console.WriteLine(donorFound?.ToString() ?? "لا يوجد متبرع بالرقم المدخل.");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("خيار غير صحيح.");
                        break;
                }
            }
        }

        private static void PatientMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("--- إدارة المرضى ---");
                Console.WriteLine("1. إضافة سجل مريض");
                Console.WriteLine("2. تحديث معلومات مريض");
                Console.WriteLine("3. حذف مريض");
                Console.WriteLine("4. عرض كل المرضى");
                Console.WriteLine("5. البحث عن مريض برقم الهوية");
                Console.WriteLine("0. رجوع");
                Console.Write("اختر خياراً: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        patientService.Add(CreatePatientFromInput());
                        Console.WriteLine("تمت إضافة المريض بنجاح.");
                        break;
                    case "2":
                        Console.Write("أدخل رقم الهوية: ");
                        var patientIdToUpdate = Console.ReadLine();
                        var existingPatient = patientService.FindByNationalId(patientIdToUpdate!);
                        if (existingPatient == null)
                        {
                            Console.WriteLine("لم يتم العثور على مريض.");
                            break;
                        }
                        Console.WriteLine("أدخل المعلومات الجديدة (اترك الحقول فارغة للاحتفاظ بالقيمة الحالية):");
                        UpdatePatientFromInput(existingPatient);
                        Console.WriteLine("تم التحديث بنجاح.");
                        break;
                    case "3":
                        Console.Write("أدخل رقم الهوية: ");
                        var patientIdToDelete = Console.ReadLine();
                        if (patientService.Remove(patientIdToDelete!))
                        {
                            Console.WriteLine("تم الحذف بنجاح.");
                        }
                        else
                        {
                            Console.WriteLine("لم يتم العثور على مريض بالرقم المدخل.");
                        }
                        break;
                    case "4":
                        foreach (var patient in patientService.GetAll())
                        {
                            Console.WriteLine(patient);
                        }
                        break;
                    case "5":
                        Console.Write("أدخل رقم الهوية: ");
                        var patientId = Console.ReadLine();
                        var patientFound = patientService.FindByNationalId(patientId!);
                        Console.WriteLine(patientFound?.ToString() ?? "لا يوجد مريض بالرقم المدخل.");
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("خيار غير صحيح.");
                        break;
                }
            }
        }

        private static void DonationMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("--- إدارة التبرعات ---");
                Console.WriteLine("1. تسجيل تبرع جديد");
                Console.WriteLine("2. تخصيص وحدات للمرضى");
                Console.WriteLine("3. عرض كل التبرعات");
                Console.WriteLine("0. رجوع");
                Console.Write("اختر خياراً: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterDonation();
                        break;
                    case "2":
                        AllocateUnitsToPatient();
                        break;
                    case "3":
                        foreach (var donation in donationService.GetAll())
                        {
                            Console.WriteLine(donation);
                        }
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("خيار غير صحيح.");
                        break;
                }
            }
        }

        private static void RegisterDonation()
        {
            Console.Write("أدخل رقم هوية المتبرع: ");
            var donorId = Console.ReadLine();
            var donor = donorService.FindByNationalId(donorId!);
            if (donor == null)
            {
                Console.WriteLine("المتبرع غير موجود. يرجى إضافته أولاً.");
                return;
            }

            Console.Write("أدخل كمية الوحدات المتبرع بها: ");
            if (!int.TryParse(Console.ReadLine(), out var units) || units <= 0)
            {
                Console.WriteLine("قيمة غير صحيحة.");
                return;
            }

            donationService.AddDonation(donor, units);
            Console.WriteLine("تم تسجيل التبرع بنجاح.");
        }

        private static void AllocateUnitsToPatient()
        {
            Console.Write("أدخل رقم هوية المريض: ");
            var patientId = Console.ReadLine();
            var patient = patientService.FindByNationalId(patientId!);
            if (patient == null)
            {
                Console.WriteLine("لا يوجد مريض بهذا الرقم.");
                return;
            }

            Console.Write("أدخل فصيلة الدم المطلوبة: ");
            var bloodType = Console.ReadLine();
            Console.Write("أدخل عدد الوحدات المطلوبة: ");
            if (!int.TryParse(Console.ReadLine(), out var units) || units <= 0)
            {
                Console.WriteLine("قيمة غير صحيحة.");
                return;
            }

            if (donationService.AllocateUnits(bloodType!, units))
            {
                Console.WriteLine("تم تخصيص الوحدات بنجاح للمريض " + patient.FullName);
            }
            else
            {
                Console.WriteLine("لا توجد وحدات كافية من هذه الفصيلة.");
            }
        }

        private static void ShowInventoryReport()
        {
            Console.WriteLine("--- تقرير المخزون ---");
            var stock = donationService.GetInventory();
            foreach (var item in stock)
            {
                Console.WriteLine($"الفصيلة {item.Key}: {item.Value} وحدة");
            }
        }

        private static Donor CreateDonorFromInput()
        {
            Console.Write("الاسم الكامل: ");
            var name = Console.ReadLine();
            Console.Write("رقم الهوية: ");
            var nationalId = Console.ReadLine();
            Console.Write("فصيلة الدم: ");
            var bloodType = Console.ReadLine();
            Console.Write("العنوان: ");
            var address = Console.ReadLine();
            Console.Write("رقم الهاتف: ");
            var phone = Console.ReadLine();

            return new Donor
            {
                FullName = name ?? string.Empty,
                NationalId = nationalId ?? string.Empty,
                BloodType = bloodType ?? string.Empty,
                Address = address ?? string.Empty,
                PhoneNumber = phone ?? string.Empty,
            };
        }

        private static void UpdateDonorFromInput(Donor donor)
        {
            Console.Write($"الاسم الكامل ({donor.FullName}): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) donor.FullName = name;

            Console.Write($"فصيلة الدم ({donor.BloodType}): ");
            var bloodType = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(bloodType)) donor.BloodType = bloodType;

            Console.Write($"العنوان ({donor.Address}): ");
            var address = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(address)) donor.Address = address;

            Console.Write($"رقم الهاتف ({donor.PhoneNumber}): ");
            var phone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(phone)) donor.PhoneNumber = phone;
        }

        private static Patient CreatePatientFromInput()
        {
            Console.Write("الاسم الكامل: ");
            var name = Console.ReadLine();
            Console.Write("رقم الهوية: ");
            var nationalId = Console.ReadLine();
            Console.Write("فصيلة الدم: ");
            var bloodType = Console.ReadLine();
            Console.Write("التشخيص أو الحالة: ");
            var diagnosis = Console.ReadLine();

            return new Patient
            {
                FullName = name ?? string.Empty,
                NationalId = nationalId ?? string.Empty,
                BloodType = bloodType ?? string.Empty,
                Diagnosis = diagnosis ?? string.Empty,
            };
        }

        private static void UpdatePatientFromInput(Patient patient)
        {
            Console.Write($"الاسم الكامل ({patient.FullName}): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) patient.FullName = name;

            Console.Write($"فصيلة الدم ({patient.BloodType}): ");
            var bloodType = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(bloodType)) patient.BloodType = bloodType;

            Console.Write($"التشخيص أو الحالة ({patient.Diagnosis}): ");
            var diagnosis = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(diagnosis)) patient.Diagnosis = diagnosis;
        }
    }
}
