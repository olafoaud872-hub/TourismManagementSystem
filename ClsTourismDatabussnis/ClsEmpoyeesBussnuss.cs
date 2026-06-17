using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsEmpoyeesBussnuss
    {

            // ============================================
            // خصائص الفئة
            // ============================================
            public int EmployeeID { get; set; }
            public string EmployeeCode { get; set; }
            public string FullName { get; set; }
            public string Position { get; set; }
            public string Department { get; set; }
            public DateTime HireDate { get; set; }
            public decimal Salary { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public bool IsActive { get; set; }

            // ============================================
            // المنشئات
            // ============================================
            public ClsEmpoyeesBussnuss()
            {
                EmployeeID = -1;
                EmployeeCode = GenerateEmployeeCode();
                FullName = "";
                Position = "موظف";
                Department = "إداري";
                HireDate = DateTime.Now;
                Salary = 0;
                Phone = "";
                Email = "";
                IsActive = true;
            }

            public ClsEmpoyeesBussnuss(int employeeID)
            {
                this.EmployeeID = employeeID;
                LoadEmployeeInfo();
            }

            public ClsEmpoyeesBussnuss(
                int employeeID,
                string employeeCode,
                string fullName,
                string position,
                string department,
                DateTime hireDate,
                decimal salary,
                string phone,
                string email,
                bool isActive)
            {
                EmployeeID = employeeID;
                EmployeeCode = employeeCode;
                FullName = fullName;
                Position = position;
                Department = department;
                HireDate = hireDate;
                Salary = salary;
                Phone = phone;
                Email = email;
                IsActive = isActive;
            }

            // ============================================
            // 1. إضافة موظف جديد
            // ============================================
            public bool AddNewEmployee()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateEmployeeData();

                    // التأكد من عدم تكرار كود الموظف
                    if (IsEmployeeCodeExist(this.EmployeeCode))
                    {
                        throw new Exception("كود الموظف مسجل بالفعل");
                    }

                    // استدعاء دالة البيانات
                    int newEmployeeID = ClsEmployeesData.AddNewEmployee(
                        this.EmployeeCode,
                        this.FullName,
                        this.Position,
                        this.Department,
                        this.HireDate,
                        this.Salary,
                        this.Phone,
                        this.Email,
                        this.IsActive);

                    if (newEmployeeID > 0)
                    {
                        this.EmployeeID = newEmployeeID;
                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في إضافة الموظف: {ex.Message}");
                }
            }

            // ============================================
            // 2. جلب معلومات الموظف
            // ============================================
            public bool GetEmployeeInfoByID(int employeeID)
            {
                try
                {
                    return LoadEmployeeInfo(employeeID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في جلب معلومات الموظف: {ex.Message}");
                }
            }

            // ============================================
            // 3. تحديث بيانات الموظف
            // ============================================
            public bool UpdateEmployee()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateEmployeeData();

    // التأكد من وجود الموظف
                
                if (!ClsEmployeesData.IsEmployeeExist(this.EmployeeID))
                    {
                        throw new Exception("الموظف غير موجود");
                    }

                    // التحقق من عدم تكرار كود الموظف مع موظف آخر
                    if (IsEmployeeCodeExist(this.EmployeeCode, this.EmployeeID))
                    {
                        throw new Exception("كود الموظف مسجل لموظف آخر");
                    }

                    return ClsEmployeesData.UpdateEmployee(
                        this.EmployeeID,
                        this.EmployeeCode,
                        this.FullName,
                        this.Position,
                        this.Department,
                        this.HireDate,
                        this.Salary,
                        this.Phone,
                        this.Email,
                        this.IsActive);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث بيانات الموظف: {ex.Message}");
                }
            }

            // ============================================
            // 4. حذف موظف
            // ============================================
            public static bool DeleteEmployee(int employeeID)
            {
                try
                {
                    // يمكن إضافة شروط إضافية هنا قبل الحذف
                    // مثلاً: التحقق من عدم وجود مهام مرتبطة بالموظف

                    return ClsEmployeesData.DeleteEmployee(employeeID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في حذف الموظف: {ex.Message}");
                }
            }

            // ============================================
            // 5. التحقق من وجود موظف
            // ============================================
            public static bool IsEmployeeExist(int employeeID)
            {
                return ClsEmployeesData.IsEmployeeExist(employeeID);
            }

            // ============================================
            // 6. البحث عن موظف بالكود
            // ============================================
            public static DataTable FindEmployeeByCode(string employeeCode)
            {
                return ClsEmployeesData.FindEmployeeByCode(employeeCode);
            }

            // ============================================
            // 7. البحث عن موظف بالاسم
            // ============================================
            public static DataTable FindEmployeeByName(string name)
            {
                return ClsEmployeesData.FindEmployeeByName(name);
            }

            // ============================================
            // 8. البحث عن موظف بالقسم
            // ============================================
            public static DataTable FindEmployeeByDepartment(string department)
            {
                return ClsEmployeesData.FindEmployeeByDepartment(department);
            }

            // ============================================
            // 9. جلب جميع الموظفين
            // ============================================
            public static DataTable GetAllEmployees()
            {
                return ClsEmployeesData.GetAllEmployees();
            }

            // ============================================
            // 10. جلب الموظفين النشطين فقط
            // ============================================
            public static DataTable GetActiveEmployees()
            {
                return ClsEmployeesData.GetActiveEmployees();
            }

            // ============================================
            // 11. جلب عدد الموظفين
            // ============================================
            public static int GetEmployeesCount()
            {
                return ClsEmployeesData.GetEmployeesCount();
            }

         
            // ============================================
            // 12. جلب عدد الموظفين النشطين
            // ============================================
            public static int GetActiveEmployeesCount()
            {
                return ClsEmployeesData.GetActiveEmployeesCount();
            }

            // ============================================
            // 13. جلب عدد الموظفين حسب القسم
            // ============================================
            public static DataTable GetEmployeesCountByDepartment()
            {
                return ClsEmployeesData.GetEmployeesCountByDepartment();
            }

            // ============================================
            // 14. تحديث حالة الموظف (نشط/غير نشط)
            // ============================================
            public bool UpdateEmployeeStatus(bool isActive)
            {
                try
                {
                    this.IsActive = isActive;
                    return ClsEmployeesData.UpdateEmployeeStatus(this.EmployeeID, isActive);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث حالة الموظف: {ex.Message}");
                }
            }

            // ============================================
            // 15. تحديث راتب الموظف
            // ============================================
            public bool UpdateEmployeeSalary(decimal newSalary)
            {
                try
                {
                    if (newSalary < 0)
                        throw new Exception("الراتب يجب أن يكون أكبر من صفر");

                    this.Salary = newSalary;
                    return ClsEmployeesData.UpdateEmployeeSalary(this.EmployeeID, newSalary);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث الراتب: {ex.Message}");
                }
            }

            // ============================================
            // 16. جلب آخر 10 موظفين تم تعيينهم
            // ============================================
            public static DataTable GetLastHiredEmployees(int count = 10)
            {
                return ClsEmployeesData.GetLastHiredEmployees(count);
            }

            // ============================================
            // 17. البحث المتقدم في الموظفين
            // ============================================
            public static DataTable AdvancedEmployeeSearch(
                string employeeCode = "",
                string name = "",
                string position = "",
                string department = "",
                bool? isActive = null,
                DateTime? fromHireDate = null,
                DateTime? toHireDate = null)
            {
                return ClsEmployeesData.AdvancedEmployeeSearch(
                    employeeCode, name, position, department, isActive, fromHireDate, toHireDate);
            }

            // ============================================
            // 18. جلب الموظفين حسب المنصب
            // ============================================
            public static DataTable GetEmployeesByPosition(string position)
            {
                return ClsEmployeesData.GetEmployeesByPosition(position);
            }

            // ============================================
            // 19. جلب إجمالي الرواتب
            // ============================================
            public static decimal GetTotalSalaries()
            {
                return ClsEmployeesData.GetTotalSalaries();
            }

            // ============================================
            // 20. تحميل معلومات الموظف
            // ============================================
            private bool LoadEmployeeInfo(int employeeID = -1)
            {
                if (employeeID == -1 && this.EmployeeID == -1)
                    return false;

                int idToLoad = employeeID != -1 ? employeeID : this.EmployeeID;

                string employeeCode = "", fullName = "", position = "", department = "", phone = "", email = "";
                DateTime hireDate = DateTime.Now;
                decimal salary = 0;
                bool isActive = true;

               
            bool isFound = ClsEmployeesData.GetEmployeeInfoByID(
                    idToLoad,
                    ref employeeCode,
                    ref fullName,
                    ref position,
                    ref department,
                    ref hireDate,
                    ref salary,
                    ref phone,
                    ref email,
                    ref isActive);

                if (isFound)
                {
                    this.EmployeeID = idToLoad;
                    this.EmployeeCode = employeeCode;
                    this.FullName = fullName;
                    this.Position = position;
                    this.Department = department;
                    this.HireDate = hireDate;
                    this.Salary = salary;
                    this.Phone = phone;
                    this.Email = email;
                    this.IsActive = isActive;
                }

                return isFound;
            }

            // ============================================
            // 21. التحقق من صحة بيانات الموظف
            // ============================================
            private void ValidateEmployeeData()
            {
                if (string.IsNullOrWhiteSpace(this.EmployeeCode))
                    throw new Exception("كود الموظف مطلوب");

                if (string.IsNullOrWhiteSpace(this.FullName))
                    throw new Exception("اسم الموظف مطلوب");

                if (this.FullName.Length < 3)
                    throw new Exception("اسم الموظف يجب أن يكون 3 أحرف على الأقل");

                if (string.IsNullOrWhiteSpace(this.Position))
                    throw new Exception("المنصب الوظيفي مطلوب");

                if (string.IsNullOrWhiteSpace(this.Department))
                    throw new Exception("القسم مطلوب");

                if (this.HireDate > DateTime.Now)
                    throw new Exception("تاريخ التعيين لا يمكن أن يكون في المستقبل");

                if (this.Salary < 0)
                    throw new Exception("الراتب يجب أن يكون أكبر من أو يساوي صفر");

                if (!string.IsNullOrEmpty(this.Phone) && !System.Text.RegularExpressions.Regex.IsMatch(this.Phone, @"^[\d\s\-\+\(\)]+$"))
                    throw new Exception("رقم الهاتف غير صحيح");

                if (!string.IsNullOrEmpty(this.Email) && !IsValidEmail(this.Email))
                    throw new Exception("البريد الإلكتروني غير صحيح");
            }

            // ============================================
            // 22. التحقق من صحة البريد الإلكتروني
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
            // 23. التحقق من وجود كود الموظف
            // ============================================
            private bool IsEmployeeCodeExist(string employeeCode, int excludeEmployeeID = -1)
            {
                return ClsEmployeesData.IsEmployeeCodeExist(employeeCode, excludeEmployeeID);
            }

            // ============================================
            // 24. توليد كود موظف تلقائي
            // ============================================
            private string GenerateEmployeeCode()
            {
                string prefix = "EMP";
                string year = DateTime.Now.Year.ToString().Substring(2);
                string month = DateTime.Now.Month.ToString("D2");

                // يمكن جلب آخر كود من قاعدة البيانات وزيادته
                return $"{prefix}{year}{month}001";
            }

            // ============================================
            // 25. جلب الأقسام
            // ============================================
            public static DataTable GetDepartments()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("DeptID", typeof(string));
                dt.Columns.Add("DeptName", typeof(string));

             
                dt.Rows.Add("إداري", "الإدارة");
                dt.Rows.Add("استقبال", "الاستقبال");
                dt.Rows.Add("مبيعات", "المبيعات");
                dt.Rows.Add("حجوزات", "الحجوزات");
                dt.Rows.Add("مالي", "المالية");
                dt.Rows.Add("صيانة", "الصيانة");
                dt.Rows.Add("نظافة", "النظافة");
                dt.Rows.Add("مطعم", "المطعم");
                dt.Rows.Add("أمن", "الأمن");
                dt.Rows.Add("IT", "تقنية المعلومات");

                return dt;
            }

            // ============================================
            // 26. جلب المناصب الوظيفية
            // ============================================
            public static DataTable GetPositions()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("PosID", typeof(string));
                dt.Columns.Add("PosName", typeof(string));

                dt.Rows.Add("مدير", "مدير");
                dt.Rows.Add("نائب مدير", "نائب المدير");
                dt.Rows.Add("مشرف", "مشرف");
                dt.Rows.Add("موظف", "موظف");
                dt.Rows.Add("محاسب", "محاسب");
                dt.Rows.Add("سكرتير", "سكرتير");
                dt.Rows.Add("مندوب", "مندوب مبيعات");
                dt.Rows.Add("فني", "فني");
                dt.Rows.Add("حارس", "حارس أمن");
                dt.Rows.Add("عامل", "عامل");

                return dt;
            }

            // ============================================
            // 27. حساب مدة الخدمة
            // ============================================
            public int CalculateServiceDuration()
            {
                TimeSpan duration = DateTime.Now - this.HireDate;
                return (int)duration.TotalDays / 365; // عدد سنوات الخدمة
            }

            // ============================================
            // 28. حساب المكافأة السنوية
            // ============================================
            public decimal CalculateAnnualBonus()
            {
                int years = CalculateServiceDuration();
                if (years < 1) return 0;

                // مثال: 5% من الراتب لكل سنة خدمة
                return this.Salary * 0.05m * years;
            }

            // ============================================
            // 29. جلب معلومات الموظف كسلسلة نصية
            // ============================================
            public override string ToString()
            {
                string status = this.IsActive ? "نشط" : "غير نشط";
                return $"{this.FullName} ({this.EmployeeCode}) - {this.Position} - {status}";
            }

            // ============================================
            // 30. جلب ملخص الموظف
            // ============================================
            public string GetEmployeeSummary()
            {
                int years = CalculateServiceDuration();
                return $"الاسم: {this.FullName}\n" +
                       $"الكود: {this.EmployeeCode}\n" +
                       $"المنصب: {this.Position}\n" +
                       $"القسم: {this.Department}\n" +
                       $"الراتب: {this.Salary:C}\n" +
                       $"تاريخ التعيين: {this.HireDate:yyyy/MM/dd}\n" +
                       $"مدة الخدمة: {years} سنة\n" +
                       $"الحالة: {(this.IsActive ? "نشط" : "غير نشط")}";
            }

            // ============================================
            // 31. حساب الراتب الشهري بعد الخصومات
            // ============================================
            public decimal CalculateNetSalary()
            {
                decimal taxRate = 0.10m; // 10% ضريبة
                decimal insuranceRate = 0.07m; // 7% تأمينات
                decimal tax = this.Salary * taxRate;
                decimal insurance = this.Salary * insuranceRate;

                return this.Salary - tax - insurance;
            }

            // ============================================
            // 32. زيادة الراتب بنسبة مئوية
            // ============================================
            public bool ApplySalaryIncrease(decimal percentage)
            {
                try
                {
                    if (percentage <= 0 || percentage > 100)
                        throw new Exception("نسبة الزيادة يجب أن تكون بين 0 و 100");

                   
    decimal increaseAmount = this.Salary * (percentage / 100);
                    this.Salary += increaseAmount;

                    return UpdateEmployeeSalary(this.Salary);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تطبيق زيادة الراتب: {ex.Message}");
                }
            }

            // ============================================
            // 33. تغيير قسم الموظف
            // ============================================
            public bool ChangeDepartment(string newDepartment)
            {
                try
                {
                    this.Department = newDepartment;
                    return ClsEmployeesData.UpdateEmployee(
                        this.EmployeeID,
                        this.EmployeeCode,
                        this.FullName,
                        this.Position,
                        this.Department,
                        this.HireDate,
                        this.Salary,
                        this.Phone,
                        this.Email,
                        this.IsActive);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تغيير القسم: {ex.Message}");
                }
            }

            // ============================================
            // 34. تغيير منصب الموظف
            // ============================================
            public bool ChangePosition(string newPosition, decimal? newSalary = null)
            {
                try
                {
                    this.Position = newPosition;

                    if (newSalary.HasValue)
                        this.Salary = newSalary.Value;

                    return ClsEmployeesData.UpdateEmployee(
                        this.EmployeeID,
                        this.EmployeeCode,
                        this.FullName,
                        this.Position,
                        this.Department,
                        this.HireDate,
                        this.Salary,
                        this.Phone,
                        this.Email,
                        this.IsActive);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تغيير المنصب: {ex.Message}");
                }
            }

            // ============================================
            // 35. نسخ بيانات الموظف
            // ============================================
            public ClsEmpoyeesBussnuss Clone()
            {
                return new ClsEmpoyeesBussnuss(
                    this.EmployeeID,
                    this.EmployeeCode,
                    this.FullName,
                    this.Position,
                    this.Department,
                    this.HireDate,
                    this.Salary,
                    this.Phone,
                    this.Email,
                    this.IsActive);
            }

            // ============================================
            // 36. تصدير بيانات الموظف
            // ============================================
            public string ExportToCSV()
            {
                return $"{this.EmployeeID},{this.EmployeeCode},{this.FullName},{this.Position},{this.Department}," +
                       $"{this.HireDate:yyyy-MM-dd},{this.Salary},{this.Phone},{this.Email},{this.IsActive}";
            }

            // ============================================
            // 37. إنشاء بطاقة تعريف الموظف
            // ============================================
            public string GenerateEmployeeCard()
            {
                return $"========================================\n" +
                       $"          بطاقة تعريف الموظف\n" +
                       $"========================================\n" +
                       $"رقم الموظف: {this.EmployeeID}\n" +
                       $"الكود: {this.EmployeeCode}\n" +
                       $"الاسم: {this.FullName}\n" +
                       $"المنصب: {this.Position}\n" +
                       $"القسم: {this.Department}\n" +
                       $"تاريخ التعيين: {this.HireDate:yyyy/MM/dd}\n" +
                       $"========================================";
            }

        
            // ============================================
            // 38. حساب أيام الإجازة المتبقية
            // ============================================
            public int CalculateRemainingVacationDays()
            {
                int serviceYears = CalculateServiceDuration();
                int baseVacationDays = 21; // 21 يوم إجازة أساسية

                // زيادة يومين لكل 5 سنوات خدمة
                int additionalDays = (serviceYears / 5) * 2;

                return baseVacationDays + additionalDays;
            }
        }
    }
