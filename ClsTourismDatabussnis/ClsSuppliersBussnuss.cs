using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsSuppliersBussnuss
    {

   
            // ============================================
            // خصائص الفئة
            // ============================================
            public int SupplierID { get; set; }
            public string SupplierName { get; set; }
            public string ContactPerson { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string ServiceType { get; set; }
            public string BankAccount { get; set; }
            public string TaxRecord { get; set; }
            public string Notes { get; set; }
            public DateTime CreatedDate { get; set; }
            public bool IsActive { get; set; }

            // ============================================
            // المنشئات
            // ============================================
            public ClsSuppliersBussnuss()
            {
                SupplierID = -1;
                SupplierName = "";
                ContactPerson = "";
                Phone = "";
                Email = "";
                ServiceType = "عام";
                BankAccount = "";
                TaxRecord = "";
                Notes = "";
                CreatedDate = DateTime.Now;
                IsActive = true;
            }

            public ClsSuppliersBussnuss(int supplierID)
            {
                this.SupplierID = supplierID;
                LoadSupplierInfo();
            }

            public ClsSuppliersBussnuss(
                int supplierID,
                string supplierName,
                string contactPerson,
                string phone,
                string email,
                string serviceType,
                string bankAccount,
                string taxRecord,
                string notes,
                DateTime createdDate,
                bool isActive)
            {
                SupplierID = supplierID;
                SupplierName = supplierName;
                ContactPerson = contactPerson;
                Phone = phone;
                Email = email;
                ServiceType = serviceType;
                BankAccount = bankAccount;
                TaxRecord = taxRecord;
                Notes = notes;
                CreatedDate = createdDate;
                IsActive = isActive;
            }

            // ============================================
            // 1. إضافة مورد جديد
            // ============================================
            public bool AddNewSupplier()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateSupplierData();

                    // التأكد من عدم تكرار اسم المورد
                    if (IsSupplierNameExist(this.SupplierName))
                    {
                        throw new Exception("اسم المورد مسجل بالفعل");
                    }

                    // استدعاء دالة البيانات
                    int newSupplierID = ClsSuppliersData.AddNewSupplier(
                        this.SupplierName,
                        this.ContactPerson,
                        this.Phone,
                        this.Email,
                        this.ServiceType,
                        this.BankAccount,
                        this.TaxRecord,
                        this.Notes);

                    if (newSupplierID > 0)
                    {
                        this.SupplierID = newSupplierID;
                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في إضافة المورد: {ex.Message}");
                }
            }

            // ============================================
            // 2. جلب معلومات المورد
            // ============================================
            public bool GetSupplierInfoByID(int supplierID)
            {
                try
                {
                    return LoadSupplierInfo(supplierID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في جلب معلومات المورد: {ex.Message}");
                }
            }
        public static ClsSuppliersBussnuss Find(int SupplerID)
        {

            string SupplierName = "", ContactPerson = "", Phone = "", Email = "", ServiceType = "", BankAccount = "", TaxRecord = "", Notes = "";
            DateTime CreatedDate = DateTime.Now;
            bool IsActive=false;
           
        
            bool IsFound = ClsSuppliersData.GetSupplierInfoByID
                                (
                                      SupplerID,
                                 ref SupplierName,
                                 ref ContactPerson,
                                 ref Phone,
                                 ref Email,
                                 ref ServiceType,
                                 ref BankAccount,
                                 ref TaxRecord,
                                 ref Notes,
                                 ref IsActive,
                                 ref CreatedDate
                                );

            if (IsFound)
                //we return new object of that person with the right data
                return new ClsSuppliersBussnuss(
                                  SupplerID,
                                  SupplierName,
                                  ContactPerson,
                                  Phone,
                                  Email,
                                  ServiceType,
                                  BankAccount,
                                  TaxRecord,
                                  Notes,
                                   CreatedDate,
                                  IsActive
                                 );
            else
                return null;
        }

        // ============================================
        // 3. تحديث بيانات المورد
        // ============================================
        public bool UpdateSupplier()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateSupplierData();

                    // التأكد من وجود المورد
                    if (!ClsSuppliersData.IsSupplierExist(this.SupplierID))
                    {
                        throw new Exception("المورد غير موجود");
                    }

                    // التحقق من عدم تكرار اسم المورد مع مورد آخر
                    if (IsSupplierNameExist(this.SupplierName, this.SupplierID))
                    {
                        throw new Exception("اسم المورد مسجل لمورد آخر");
                    }

                    return ClsSuppliersData.UpdateSupplier(
                        this.SupplierID,
                        this.SupplierName,
                        this.ContactPerson,
                        this.Phone,
                        this.Email,
                        this.ServiceType,
                        this.BankAccount,
                        this.TaxRecord,
                        this.Notes);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث بيانات المورد: {ex.Message}");
                }
            }

            // ============================================
            // 4. تحديث حالة المورد
            // ============================================
            public bool UpdateSupplierStatus(bool isActive)
            {
                try
                {
                    this.IsActive = isActive;
                    return ClsSuppliersData.UpdateSupplierStatus(this.SupplierID, isActive);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث حالة المورد: {ex.Message}");
                }
            }

            // ============================================
            // 5. حذف مورد
            // ============================================
            public static bool DeleteSupplier(int supplierID)
            {
                try
                {
                    return ClsSuppliersData.DeleteSupplier(supplierID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في حذف المورد: {ex.Message}");
                }
            }

            // ============================================
            // 6. التحقق من وجود مورد
            // ============================================
            public static bool IsSupplierExist(int supplierID)
            {
                return ClsSuppliersData.IsSupplierExist(supplierID);
            }

            // ============================================
            // 7. البحث عن مورد بالاسم
            // ============================================
            public static DataTable FindSupplierByName(string supplierName)
            {
                return ClsSuppliersData.FindSupplierByName(supplierName);
            }

            // ============================================
            // 8. البحث عن مورد بنوع الخدمة
            // ============================================
            public static DataTable FindSupplierByServiceType(string serviceType)
            {
                return ClsSuppliersData.FindSupplierByServiceType(serviceType);
            }

            // ============================================
            // 9. البحث عن مورد بالهاتف
            // ============================================
            public static DataTable FindSupplierByPhone(string phone)
            {
                return ClsSuppliersData.FindSupplierByPhone(phone);
            }

            // ============================================
            // 10. البحث عن مورد بالبريد الإلكتروني
            // ============================================
            public static DataTable FindSupplierByEmail(string email)
            {
                return ClsSuppliersData.FindSupplierByEmail(email);
            }

           
            // ============================================
            // 11. جلب جميع الموردين
            // ============================================
            public static DataTable GetAllSuppliers()
            {
                return ClsSuppliersData.GetAllSuppliers();
            }

            // ============================================
            // 12. جلب الموردين النشطين فقط
            // ============================================
            public static DataTable GetActiveSuppliers()
            {
                return ClsSuppliersData.GetActiveSuppliers();
            }

            // ============================================
            // 13. جلب عدد الموردين
            // ============================================
            public static int GetSuppliersCount()
            {
                return ClsSuppliersData.GetSuppliersCount();
            }

            // ============================================
            // 14. جلب عدد الموردين النشطين
            // ============================================
            public static int GetActiveSuppliersCount()
            {
                return ClsSuppliersData.GetActiveSuppliersCount();
            }

            // ============================================
            // 15. جلب عدد الموردين حسب نوع الخدمة
            // ============================================
            public static DataTable GetSuppliersCountByServiceType()
            {
                return ClsSuppliersData.GetSuppliersCountByServiceType();
            }

            // ============================================
            // 16. البحث المتقدم في الموردين
            // ============================================
            public static DataTable AdvancedSupplierSearch(
                string supplierName = "",
                string serviceType = "",
                string phone = "",
                bool? isActive = null,
                DateTime? fromDate = null,
                DateTime? toDate = null)
            {
                return ClsSuppliersData.AdvancedSupplierSearch(
                    supplierName, serviceType, phone, isActive, fromDate, toDate);
            }

            // ============================================
            // 17. جلب آخر 10 موردين تم إضافتهم
            // ============================================
            public static DataTable GetLastAddedSuppliers(int count = 10)
            {
                return ClsSuppliersData.GetLastAddedSuppliers(count);
            }

            // ============================================
            // 18. جلب إحصائيات الموردين
            // ============================================
            public static DataTable GetSupplierStatistics()
            {
                return ClsSuppliersData.GetSupplierStatistics();
            }

            // ============================================
            // 19. جلب الموردين حسب الحساب البنكي
            // ============================================
            public static DataTable GetSuppliersWithBankAccount()
            {
                return ClsSuppliersData.GetSuppliersWithBankAccount();
            }

            // ============================================
            // 20. جلب الموردين حسب السجل الضريبي
            // ============================================
            public static DataTable GetSuppliersWithTaxRecord()
            {
                return ClsSuppliersData.GetSuppliersWithTaxRecord();
            }

            // ============================================
            // 21. جلب أنواع الخدمات المميزة
            // ============================================
            public static DataTable GetDistinctServiceTypes()
            {
                return ClsSuppliersData.GetDistinctServiceTypes();
            }

            // ============================================
            // 22. تحميل معلومات المورد
            // ============================================
            private bool LoadSupplierInfo(int supplierID = -1)
            {
                if (supplierID == -1 && this.SupplierID == -1)
                    return false;

                int idToLoad = supplierID != -1 ? supplierID : this.SupplierID;

              
               string supplierName = "", contactPerson = "", phone = "", email = "";
                string serviceType = "", bankAccount = "", taxRecord = "", notes = "";
                DateTime createdDate = DateTime.Now;
                bool isActive = true;

                bool isFound = ClsSuppliersData.GetSupplierInfoByID(
                    idToLoad,
                    ref supplierName,
                    ref contactPerson,
                    ref phone,
                    ref email,
                    ref serviceType,
                    ref bankAccount,
                    ref taxRecord,
                    ref notes,
                    ref isActive,
                    ref createdDate
                    );

                if (isFound)
                {
                    this.SupplierID = idToLoad;
                    this.SupplierName = supplierName;
                    this.ContactPerson = contactPerson;
                    this.Phone = phone;
                    this.Email = email;
                    this.ServiceType = serviceType;
                    this.BankAccount = bankAccount;
                    this.TaxRecord = taxRecord;
                    this.Notes = notes;
                    this.CreatedDate = createdDate;
                    this.IsActive = isActive;
                }

                return isFound;
            }

            // ============================================
            // 23. التحقق من صحة بيانات المورد
            // ============================================
            private void ValidateSupplierData()
            {
                if (string.IsNullOrWhiteSpace(this.SupplierName))
                    throw new Exception("اسم المورد مطلوب");

                if (this.SupplierName.Length < 2)
                    throw new Exception("اسم المورد يجب أن يكون حرفين على الأقل");

                if (string.IsNullOrWhiteSpace(this.Phone))
                    throw new Exception("رقم الهاتف مطلوب");

                if (!System.Text.RegularExpressions.Regex.IsMatch(this.Phone, @"^[\d\s\-\+\(\)]+$"))
                    throw new Exception("رقم الهاتف غير صحيح");

                if (!string.IsNullOrEmpty(this.Email) && !IsValidEmail(this.Email))
                    throw new Exception("البريد الإلكتروني غير صحيح");

                if (string.IsNullOrWhiteSpace(this.ServiceType))
                    throw new Exception("نوع الخدمة مطلوب");

                if (!string.IsNullOrEmpty(this.BankAccount) && this.BankAccount.Length < 5)
                    throw new Exception("رقم الحساب البنكي يجب أن يكون 5 أرقام على الأقل");
            }

            // ============================================
            // 24. التحقق من صحة البريد الإلكتروني
            // ============================================
            private bool IsValidEmail(string email)
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }

            // ============================================
            // 25. التحقق من وجود اسم المورد
            // ============================================
            private bool IsSupplierNameExist(string supplierName, int excludeSupplierID = -1)
            {
                return ClsSuppliersData.IsSupplierNameExist(supplierName, excludeSupplierID);
            }

            // ============================================
            // 26. جلب أنواع الخدمات
            // ============================================
            public static DataTable GetServiceTypes()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("TypeID", typeof(string));
                dt.Columns.Add("TypeName", typeof(string));
                dt.Columns.Add("Description", typeof(string));

                dt.Rows.Add("عام", "خدمات عامة", "خدمات متنوعة عامة");
                dt.Rows.Add("طعام", "توريد طعام", "توريد المواد الغذائية");

               
                dt.Rows.Add("شراب", "توريد مشروبات", "توريد المشروبات والعصائر");
                dt.Rows.Add("نظافة", "خدمات نظافة", "خدمات التنظيف والصيانة");
                dt.Rows.Add("أثاث", "تأثيث ومفروشات", "توريد الأثاث والمفروشات");
                dt.Rows.Add("كهرباء", "خدمات كهربائية", "توريد وتركيب كهرباء");
                dt.Rows.Add("سباكة", "خدمات سباكة", "توريد وتركيب سباكة");
                dt.Rows.Add("تكييف", "تكييف وتبريد", "توريد وتركيب أجهزة التكييف");
                dt.Rows.Add("أمن", "خدمات أمنية", "توريد خدمات الحراسة والأمن");
                dt.Rows.Add("نقل", "خدمات نقل", "خدمات النقل والتوصيل");
                dt.Rows.Add("IT", "خدمات تقنية", "خدمات تقنية المعلومات");
                dt.Rows.Add("تسويق", "خدمات تسويقية", "خدمات التسويق والإعلان");
                dt.Rows.Add("صيانة", "صيانة وإصلاحات", "خدمات الصيانة والإصلاح");
                dt.Rows.Add("أخرى", "خدمات أخرى", "خدمات متنوعة أخرى");

                return dt;
            }

            // ============================================
            // 27. جلب معلومات المورد كسلسلة نصية
            // ============================================
            public override string ToString()
            {
                string status = this.IsActive ? "نشط" : "غير نشط";
                return $"{this.SupplierName} - {this.ServiceType} - {status}";
            }

            // ============================================
            // 28. جلب ملخص المورد
            // ============================================
            public string GetSupplierSummary()
            {
                return $"الاسم: {this.SupplierName}\n" +
                       $"الشخص المسؤول: {this.ContactPerson}\n" +
                       $"الهاتف: {this.Phone}\n" +
                       $"البريد: {this.Email}\n" +
                       $"نوع الخدمة: {this.ServiceType}\n" +
                       $"الحساب البنكي: {this.BankAccount}\n" +
                       $"السجل الضريبي: {this.TaxRecord}\n" +
                       $"الحالة: {(this.IsActive ? "نشط" : "غير نشط")}\n" +
                       $"تاريخ الإضافة: {this.CreatedDate:yyyy/MM/dd}";
            }

            // ============================================
            // 29. إنشاء بطاقة المورد
            // ============================================
            public string GenerateSupplierCard()
            {
                return $"========================================\n" +
                       $"           بطاقة المورد\n" +
                       $"========================================\n" +
                       $"رقم المورد: {this.SupplierID}\n" +
                       $"الاسم: {this.SupplierName}\n" +
                       $"الشخص المسؤول: {this.ContactPerson}\n" +
                       $"الهاتف: {this.Phone}\n" +
                       $"البريد: {this.Email}\n" +
                       $"نوع الخدمة: {this.ServiceType}\n" +
                       $"الحساب البنكي: {this.BankAccount}\n" +
                       $"السجل الضريبي: {this.TaxRecord}\n" +
                       $"الحالة: {(this.IsActive ? "نشط" : "غير نشط")}\n" +
                       $"========================================";
            }

            // ============================================
            // 30. نسخ بيانات المورد
            // ============================================
            public ClsSuppliersBussnuss Clone()
            {
                return new ClsSuppliersBussnuss(
                    this.SupplierID,
                    this.SupplierName,
                    this.ContactPerson,
                    this.Phone,
                    this.Email,
                    this.ServiceType,
                    this.BankAccount,
                    this.TaxRecord,
                    this.Notes,
                    this.CreatedDate,
                    this.IsActive);
            }

            // ============================================
            // 31. تصدير بيانات المورد
            // ============================================
            public string ExportToCSV()
            {
                return $"{this.SupplierID},{this.SupplierName},{this.ContactPerson}," +
                       $"{this.Phone},{this.Email},{this.ServiceType}," +
                       $"{this.BankAccount},{this.TaxRecord},{this.Notes}," +
                       $"{this.CreatedDate:yyyy-MM-dd},{this.IsActive}";
            }

            
            // ============================================
            // 32. التحقق مما إذا كان المورد نشطاً
            // ============================================
            public bool IsActiveSupplier()
            {
                return this.IsActive;
            }

            // ============================================
            // 33. جلب معلومات الاتصال الكاملة
            // ============================================
            public string GetContactInfo()
            {
                return $"الاسم: {this.SupplierName}\n" +
                       $"الشخص المسؤول: {this.ContactPerson}\n" +
                       $"الهاتف: {this.Phone}\n" +
                       $"البريد الإلكتروني: {this.Email}";
            }

            // ============================================
            // 34. جلب المعلومات المالية
            // ============================================
            public string GetFinancialInfo()
            {
                return $"الحساب البنكي: {this.BankAccount}\n" +
                       $"السجل الضريبي: {this.TaxRecord}\n" +
                       $"نوع الخدمة: {this.ServiceType}";
            }

            // ============================================
            // 35. التحقق من اكتمال البيانات
            // ============================================
            public bool IsDataComplete()
            {
                return !string.IsNullOrWhiteSpace(this.SupplierName) &&
                       !string.IsNullOrWhiteSpace(this.Phone) &&
                       !string.IsNullOrWhiteSpace(this.ServiceType);
            }

            // ============================================
            // 36. جلب تقييم اكتمال البيانات
            // ============================================
            public int GetDataCompletionPercentage()
            {
                int totalFields = 9; // عدد الحقول الرئيسية
                int completedFields = 0;

                if (!string.IsNullOrWhiteSpace(this.SupplierName)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.ContactPerson)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.Phone)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.Email)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.ServiceType)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.BankAccount)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.TaxRecord)) completedFields++;
                if (!string.IsNullOrWhiteSpace(this.Notes)) completedFields++;
                // الحالة دائماً مكتملة

                return (completedFields * 100) / totalFields;
            }

            // ============================================
            // 37. إنشاء عقد مع المورد (نموذج)
            // ============================================
            public string GenerateContractTemplate()
            {
                return $"عقد توريد خدمات\n" +
                       $"=============================\n" +
                       $"بين فندق [اسم الفندق] والمورد {this.SupplierName}\n" +
                       $"للتوريد المستمر لخدمات {this.ServiceType}\n" +
                       $"الشروط والأحكام:\n" +
                       $"1. يلتزم المورد بتوريد الخدمات بجودة عالية\n" +
                       $"2. يتم الدفع عن طريق الحساب البنكي: {this.BankAccount}\n" +
                       $"3. السجل الضريبي: {this.TaxRecord}\n" +
                       $"4. للتواصل: {this.ContactPerson} - {this.Phone}\n" +
                       $"5. البريد الإلكتروني: {this.Email}";
            }

            // ============================================
            // 38. حساب مدة التعامل مع المورد
            // ============================================
            public int CalculateDealingDuration()
            {
                TimeSpan duration = DateTime.Now - this.CreatedDate;
                return (int)duration.TotalDays;
            }

            // ============================================
            // 39. جلب حالة المورد المفصلة
            // ============================================

           
             public string GetDetailedStatus()
            {
                int days = CalculateDealingDuration();

                if (!this.IsActive)
                    return "غير نشط - متوقف عن التعامل";
                else if (days < 30)
                    return "نشط - جديد (أقل من شهر)";
                else if (days < 365)
                    return $"نشط - منتظم ({days / 30} أشهر)";
                else
                    return $"نشط - قديم ({days / 365} سنوات)";
            }

            // ============================================
            // 40. جلب تقرير المورد
            // ============================================
            public string GetSupplierReport()
            {
                return $"تقرير المورد\n" +
                       $"=============================\n" +
                       $"معلومات أساسية:\n" +
                       $"{GetSupplierSummary()}\n\n" +
                       $"معلومات الاتصال:\n" +
                       $"{GetContactInfo()}\n\n" +
                       $"المعلومات المالية:\n" +
                       $"{GetFinancialInfo()}\n\n" +
                       $"التقييم:\n" +
                       $"اكتمال البيانات: {GetDataCompletionPercentage()}%\n" +
                       $"مدة التعامل: {CalculateDealingDuration()} يوم\n" +
                       $"الحالة: {GetDetailedStatus()}";
            }
        }
    }
