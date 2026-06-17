using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsExpensesBussnuss
    {

 
            // ============================================
            // خصائص الفئة
            // ============================================
            public int ExpenseID { get; set; }
            public DateTime ExpenseDate { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public decimal Amount { get; set; }
            public string PaymentMethod { get; set; }
            public string ReceiptNumber { get; set; }
            public int? TripID { get; set; }
            public int? ApprovedBy { get; set; }
            public string Notes { get; set; }
            public DateTime CreatedDate { get; set; }

            // معلومات إضافية للعرض
            public string TripName { get; set; }
            public string ApprovedByName { get; set; }
            public string Status { get; set; }

            // ============================================
            // المنشئات
            // ============================================
            public ClsExpensesBussnuss()
            {
                ExpenseID = -1;
                ExpenseDate = DateTime.Now;
                Category = "عام";
                Description = "";
                Amount = 0;
                PaymentMethod = "نقدي";
                ReceiptNumber = GenerateReceiptNumber();
                TripID = null;
                ApprovedBy = null;
                Notes = "";
                CreatedDate = DateTime.Now;
                TripName = "";
                ApprovedByName = "";
                Status = "غير معتمد";
            }

            public ClsExpensesBussnuss(int expenseID)
            {
                this.ExpenseID = expenseID;
                LoadExpenseInfo();
            }

            public ClsExpensesBussnuss(
                int expenseID,
                DateTime expenseDate,
                string category,
                string description,
                decimal amount,
                string paymentMethod,
                string receiptNumber,
                int? tripID,
                int? approvedBy,
                string notes,
                DateTime createdDate)
            {
                ExpenseID = expenseID;
                ExpenseDate = expenseDate;
                Category = category;
                Description = description;
                Amount = amount;
                PaymentMethod = paymentMethod;
                ReceiptNumber = receiptNumber;
                TripID = tripID;
                ApprovedBy = approvedBy;
                Notes = notes;
                CreatedDate = createdDate;
                UpdateStatus();
            }

            // ============================================
            // 1. إضافة مصروف جديد
            // ============================================
            public bool AddNewExpense()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateExpenseData();

                    // التأكد من عدم تكرار رقم الإيصال
                    if (!string.IsNullOrEmpty(this.ReceiptNumber) &&
                        IsReceiptNumberExist(this.ReceiptNumber))
                    {
                        throw new Exception("رقم الإيصال مسجل بالفعل");
                    }

                    // استدعاء دالة البيانات
                    int newExpenseID = ClsExpensesData.AddNewExpense(
                        this.ExpenseDate,
                        this.Category,
                        this.Description,
                        this.Amount,
                        this.PaymentMethod,
                        this.ReceiptNumber,
                        this.TripID,
                        this.ApprovedBy,
                        this.Notes);

                    if (newExpenseID > 0)
                    {
                        this.ExpenseID = newExpenseID;
                        UpdateStatus();
                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في إضافة المصروف: {ex.Message}");
                }
            }

            
            // ============================================
            // 2. جلب معلومات المصروف
            // ============================================
            public bool GetExpenseInfoByID(int expenseID)
            {
                try
                {
                    return LoadExpenseInfo(expenseID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في جلب معلومات المصروف: {ex.Message}");
                }
            }

            // ============================================
            // 3. تحديث بيانات المصروف
            // ============================================
            public bool UpdateExpense()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateExpenseData();

                    // التأكد من وجود المصروف
                    if (!ClsExpensesData.IsExpenseExist(this.ExpenseID))
                    {
                        throw new Exception("المصروف غير موجود");
                    }

                    // التحقق من عدم تكرار رقم الإيصال مع مصروف آخر
                    if (!string.IsNullOrEmpty(this.ReceiptNumber) &&
                        IsReceiptNumberExist(this.ReceiptNumber, this.ExpenseID))
                    {
                        throw new Exception("رقم الإيصال مسجل لمصروف آخر");
                    }

                    return ClsExpensesData.UpdateExpense(
                        this.ExpenseID,
                        this.ExpenseDate,
                        this.Category,
                        this.Description,
                        this.Amount,
                        this.PaymentMethod,
                        this.ReceiptNumber,
                        this.TripID,
                        this.ApprovedBy,
                        this.Notes);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث بيانات المصروف: {ex.Message}");
                }
            }

            // ============================================
            // 4. حذف مصروف
            // ============================================
            public static bool DeleteExpense(int expenseID)
            {
                try
                {
                    return ClsExpensesData. DeleteExpense(expenseID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في حذف المصروف: {ex.Message}");
                }
            }

            // ============================================
            // 5. التحقق من وجود مصروف
            // ============================================
            public static bool IsExpenseExist(int expenseID)
            {
                return ClsExpensesData.IsExpenseExist(expenseID);
            }

            // ============================================
            // 6. البحث عن مصروف برقم الإيصال
            // ============================================
            public static DataTable FindExpenseByReceiptNumber(string receiptNumber)
            {
                return ClsExpensesData.FindExpenseByReceiptNumber(receiptNumber);
            }

            // ============================================
            // 7. البحث عن مصروف بالوصف
            // ============================================
            public static DataTable FindExpenseByDescription(string description)
            {
                return ClsExpensesData.FindExpenseByDescription(description);
            }

            // ============================================
            // 8. جلب جميع المصروفات
            // ============================================
            public static DataTable GetAllExpenses()
            {
                return ClsExpensesData.GetAllExpenses();
            }

            // ============================================
            // 9. جلب المصروفات حسب الفئة
            // ============================================
            public static DataTable GetExpensesByCategory(string category)
            {
                return ClsExpensesData.GetExpensesByCategory(category);
            }

           
            // ============================================
            // 10. جلب المصروفات حسب التاريخ
            // ============================================
            public static DataTable GetExpensesByDateRange(DateTime fromDate, DateTime toDate)
            {
                return ClsExpensesData.GetExpensesByDateRange(fromDate, toDate);
            }

            // ============================================
            // 11. جلب المصروفات حسب الرحلة
            // ============================================
            public static DataTable GetExpensesByTrip(int tripID)
            {
                return ClsExpensesData.GetExpensesByTrip(tripID);
            }

            // ============================================
            // 12. جلب عدد المصروفات
            // ============================================
            public static int GetExpensesCount()
            {
                return ClsExpensesData.GetExpensesCount();
            }

            // ============================================
            // 13. جلب إجمالي المصروفات
            // ============================================
            public static decimal GetTotalExpenses()
            {
                return ClsExpensesData.GetTotalExpenses();
            }

            // ============================================
            // 14. جلب إجمالي المصروفات حسب الفئة
            // ============================================
            public static DataTable GetTotalExpensesByCategory()
            {
                return ClsExpensesData.GetTotalExpensesByCategory();
            }

            // ============================================
            // 15. جلب إجمالي المصروفات حسب الشهر
            // ============================================
            public static DataTable GetMonthlyExpenses(int year)
            {
                return ClsExpensesData.GetMonthlyExpenses(year);
            }

            // ============================================
            // 16. جلب المصروفات المعتمدة
            // ============================================
            public static DataTable GetApprovedExpenses()
            {
                return ClsExpensesData.GetApprovedExpenses();
            }

            // ============================================
            // 17. جلب المصروفات غير المعتمدة
            // ============================================
            public static DataTable GetUnapprovedExpenses()
            {
                return ClsExpensesData.GetUnapprovedExpenses();
            }

            // ============================================
            // 18. اعتماد المصروف
            // ============================================
            public bool ApproveExpense(int approvedByEmployeeID)
            {
                try
                {
                    if (approvedByEmployeeID <= 0)
                        throw new Exception("يجب تحديد الموظف المعتمد");

                    this.ApprovedBy = approvedByEmployeeID;
                    bool result = ClsExpensesData.ApproveExpense(this.ExpenseID, approvedByEmployeeID);

                    if (result)
                    {
                        UpdateStatus();
                        LoadApproverInfo();
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في اعتماد المصروف: {ex.Message}");
                }
            }

            // ============================================
            // 19. جلب آخر 10 مصروفات
            // ============================================
            public static DataTable GetLastExpenses(int count = 10)
            {
                return ClsExpensesData.GetLastExpenses(count);
            }

            // ============================================
            // 20. البحث المتقدم في المصروفات
            // ============================================

    
    public static DataTable AdvancedExpenseSearch(
                string category = "",
                string description = "",
                string receiptNumber = "",
                int? tripID = null,
                int? approvedBy = null,
                DateTime? fromDate = null,
                DateTime? toDate = null,
                decimal? minAmount = null,
                decimal? maxAmount = null)
            {
                return ClsExpensesData.AdvancedExpenseSearch(
                    category, description, receiptNumber, tripID, approvedBy,
                    fromDate, toDate, minAmount, maxAmount);
            }

            // ============================================
            // 21. جلب إحصائيات المصروفات
            // ============================================
            public static DataTable GetExpenseStatistics()
            {
                return ClsExpensesData.GetExpenseStatistics();
            }

            // ============================================
            // 22. جلب المصروفات حسب طريقة الدفع
            // ============================================
            public static DataTable GetExpensesByPaymentMethod()
            {
                return ClsExpensesData.GetExpensesByPaymentMethod();
            }

            // ============================================
            // 23. تحميل معلومات المصروف
            // ============================================
            private bool LoadExpenseInfo(int expenseID = -1)
            {
                if (expenseID == -1 && this.ExpenseID == -1)
                    return false;

                int idToLoad = expenseID != -1 ? expenseID : this.ExpenseID;

                DateTime expenseDate = DateTime.Now, createdDate = DateTime.Now;
                string category = "", description = "", paymentMethod = "", receiptNumber = "", notes = "";
                decimal amount = 0;
                int? tripID = null, approvedBy = null;

                bool isFound = ClsExpensesData.GetExpenseInfoByID(
                    idToLoad,
                    ref expenseDate,
                    ref category,
                    ref description,
                    ref amount,
                    ref paymentMethod,
                    ref receiptNumber,
                    ref tripID,
                    ref approvedBy,
                    ref notes,
                    ref createdDate);

                if (isFound)
                {
                    this.ExpenseID = idToLoad;
                    this.ExpenseDate = expenseDate;
                    this.Category = category;
                    this.Description = description;
                    this.Amount = amount;
                    this.PaymentMethod = paymentMethod;
                    this.ReceiptNumber = receiptNumber;
                    this.TripID = tripID;
                    this.ApprovedBy = approvedBy;
                    this.Notes = notes;
                    this.CreatedDate = createdDate;

                    UpdateStatus();

                    // تحميل معلومات إضافية
                    if (this.ApprovedBy.HasValue)
                        LoadApproverInfo();

                    if (this.TripID.HasValue)
                        LoadTripInfo();
                }

                return isFound;
            }

            // ============================================
            // 24. التحقق من صحة بيانات المصروف
            // ============================================
            private void ValidateExpenseData()
            {
                if (this.ExpenseDate > DateTime.Now)
                    throw new Exception("تاريخ المصروف لا يمكن أن يكون في المستقبل");

                if (string.IsNullOrWhiteSpace(this.Category))
                    throw new Exception("فئة المصروف مطلوبة");

                if (string.IsNullOrWhiteSpace(this.Description))
                    throw new Exception("وصف المصروف مطلوب");

                if (this.Description.Length < 3)
                    throw new Exception("وصف المصروف يجب أن يكون 3 أحرف على الأقل");

                if (this.Amount <= 0)
                    throw new Exception("قيمة المصروف يجب أن تكون أكبر من صفر");

              
            if (string.IsNullOrWhiteSpace(this.PaymentMethod))
                    throw new Exception("طريقة الدفع مطلوبة");
            }

            // ============================================
            // 25. التحقق من وجود رقم الإيصال
            // ============================================
            private bool IsReceiptNumberExist(string receiptNumber, int excludeExpenseID = -1)
            {
                return ClsExpensesData.IsReceiptNumberExist(receiptNumber, excludeExpenseID);
            }

            // ============================================
            // 26. توليد رقم إيصال تلقائي
            // ============================================
            private string GenerateReceiptNumber()
            {
                string prefix = "EXP";
                string year = DateTime.Now.Year.ToString().Substring(2);
                string month = DateTime.Now.Month.ToString("D2");
                string day = DateTime.Now.Day.ToString("D2");

                // يمكن جلب آخر رقم من قاعدة البيانات وزيادته
                return $"{prefix}{year}{month}{day}001";
            }

            // ============================================
            // 27. تحديث حالة المصروف
            // ============================================
            private void UpdateStatus()
            {
                this.Status = this.ApprovedBy.HasValue ? "معتمد" : "غير معتمد";
            }

            // ============================================
            // 28. تحميل معلومات المعتمد
            // ============================================
            private void LoadApproverInfo()
            {
                if (!this.ApprovedBy.HasValue || this.ApprovedBy.Value <= 0)
                    return;

                try
                {
                    ClsEmpoyeesBussnuss approver = new ClsEmpoyeesBussnuss(this.ApprovedBy.Value);
                    this.ApprovedByName = approver.FullName;
                }
                catch
                {
                    this.ApprovedByName = "غير معروف";
                }
            }

            // ============================================
            // 29. تحميل معلومات الرحلة
            // ============================================
            private void LoadTripInfo()
            {
                if (!this.TripID.HasValue || this.TripID.Value <= 0)
                    return;

                try
                {
                    // يمكن إضافة دالة لجلب معلومات الرحلة
                    // ClsTrips trip = new ClsTrips(this.TripID.Value);
                    // this.TripName = trip.TripName;
                    this.TripName = $"الرحلة #{this.TripID.Value}";
                }
                catch
                {
                    this.TripName = "غير معروف";
                }
            }

            // ============================================
            // 30. جلب فئات المصروفات
            // ============================================
            public static DataTable GetExpenseCategories()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("CatID", typeof(string));
                dt.Columns.Add("CatName", typeof(string));
                dt.Columns.Add("Description", typeof(string));

                dt.Rows.Add("عام", "مصروفات عامة", "مصروفات إدارية وعامة");
                dt.Rows.Add("رواتب", "رواتب الموظفين", "رواتب ومكافآت الموظفين");
                dt.Rows.Add("صيانة", "صيانة وإصلاحات", "مصاريف صيانة المباني والمعدات");
                dt.Rows.Add("كهرباء", "كهرباء وطاقة", "فواتير الكهرباء والطاقة");
                dt.Rows.Add("ماء", "مياه وصرف صحي", "فواتير المياه والصرف الصحي");
                dt.Rows.Add("اتصالات", "اتصالات وإنترنت", "فواتير الهاتف والإنترنت");
                dt.Rows.Add("نقل", "نقل ومواصلات", "مصاريف النقل والوقود");
                dt.Rows.Add("تسويق", "تسويق وإعلان", "مصاريف التسويق والدعاية");
                dt.Rows.Add("مشتريات", "مشتريات ومخزون", "مشتريات المواد والمستلزمات");
                dt.Rows.Add("سفر", "سفر وانتقالات", "مصاريف السفر والرحلات");

                dt.Rows.Add("تدريب", "تدريب وتطوير", "مصاريف الدورات والتدريب");
                dt.Rows.Add("تأمين", "تأمينات وضرائب", "مصاريف التأمينات والضرائب");
                dt.Rows.Add("ترفيه", "ترفيه وضيافة", "مصاريف الترفيه والضيافة");
                dt.Rows.Add("أخرى", "مصروفات أخرى", "مصروفات متنوعة أخرى");

                return dt;
            }

            // ============================================
            // 31. جلب طرق الدفع
            // ============================================
            public static DataTable GetPaymentMethods()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("MethodID", typeof(string));
                dt.Columns.Add("MethodName", typeof(string));

                dt.Rows.Add("نقدي", "نقدي");
                dt.Rows.Add("شيك", "شيك");
                dt.Rows.Add("حوالة", "حوالة بنكية");
                dt.Rows.Add("بطاقة", "بطاقة ائتمان");
                dt.Rows.Add("دفع إلكتروني", "دفع إلكتروني");
                dt.Rows.Add("تحويل بنكي", "تحويل بنكي");

                return dt;
            }

            // ============================================
            // 32. حساب متوسط المصروفات اليومي
            // ============================================
            public static decimal CalculateDailyAverage(int days = 30)
            {
                DateTime fromDate = DateTime.Now.AddDays(-days);
                DataTable dt = GetExpensesByDateRange(fromDate, DateTime.Now);

                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    total += Convert.ToDecimal(row["amount"]);
                }

                return days > 0 ? total / days : 0;
            }

            // ============================================
            // 33. حساب نسبة المصروفات حسب الفئة
            // ============================================
            public static DataTable CalculateCategoryPercentages()
            {
                DataTable dt = GetTotalExpensesByCategory();
                decimal total = GetTotalExpenses();

                if (total <= 0) return dt;

                DataTable result = dt.Clone();
                result.Columns.Add("percentage", typeof(decimal));

                foreach (DataRow row in dt.Rows)
                {
                    DataRow newRow = result.NewRow();
                    newRow["category"] = row["category"];
                    newRow["count"] = row["count"];
                    newRow["total_amount"] = row["total_amount"];
                    newRow["percentage"] = Math.Round((Convert.ToDecimal(row["total_amount"]) / total) * 100, 2);
                    result.Rows.Add(newRow);
                }

                return result;
            }

            // ============================================
            // 34. جلب معلومات المصروف كسلسلة نصية
            // ============================================
            public override string ToString()
            {
                return $"المصروف #{this.ExpenseID} - {this.Description} - {this.Amount:C} - {this.Status}";
            }

            // ============================================
            // 35. جلب ملخص المصروف
            // ============================================
            public string GetExpenseSummary()
            {
                return $"رقم المصروف: {this.ExpenseID}\n" +
                       $"التاريخ: {this.ExpenseDate:yyyy/MM/dd}\n" +
                       $"الفئة: {this.Category}\n" +
                       $"الوصف: {this.Description}\n" +
                       $"المبلغ: {this.Amount:C}\n" +
                       $"طريقة الدفع: {this.PaymentMethod}\n" +
                       $"رقم الإيصال: {this.ReceiptNumber}\n" +
                       $"الحالة: {this.Status}\n" +
                       $"المعتمد بواسطة: {this.ApprovedByName}";
            }

            // ============================================
            // 36. إنشاء إيصال المصروف
            // ============================================

            public string GenerateReceipt()
            {
                return $"========================================\n" +
                       $"           إيصال مصروف\n" +
                       $"========================================\n" +
                       $"رقم الإيصال: {this.ReceiptNumber}\n" +
                       $"تاريخ المصروف: {this.ExpenseDate:yyyy/MM/dd}\n" +
                       $"الفئة: {this.Category}\n" +
                       $"الوصف: {this.Description}\n" +
                       $"المبلغ: {this.Amount:C}\n" +
                       $"طريقة الدفع: {this.PaymentMethod}\n" +
                       $"ملاحظات: {this.Notes}\n" +
                       $"الحالة: {this.Status}\n" +
                       $"المعتمد: {this.ApprovedByName}\n" +
                       $"تاريخ الإنشاء: {this.CreatedDate:yyyy/MM/dd}\n" +
                       $"========================================";
            }

            // ============================================
            // 37. نسخ بيانات المصروف
            // ============================================
            public ClsExpensesBussnuss Clone()
            {
                return new ClsExpensesBussnuss(
                    this.ExpenseID,
                    this.ExpenseDate,
                    this.Category,
                    this.Description,
                    this.Amount,
                    this.PaymentMethod,
                    this.ReceiptNumber,
                    this.TripID,
                    this.ApprovedBy,
                    this.Notes,
                    this.CreatedDate);
            }

            // ============================================
            // 38. تصدير بيانات المصروف
            // ============================================
            public string ExportToCSV()
            {
                return $"{this.ExpenseID},{this.ExpenseDate:yyyy-MM-dd},{this.Category}," +
                       $"{this.Description},{this.Amount},{this.PaymentMethod}," +
                       $"{this.ReceiptNumber},{this.TripID},{this.ApprovedBy}," +
                       $"{this.Notes},{this.CreatedDate:yyyy-MM-dd}";
            }

            // ============================================
            // 39. التحقق مما إذا كان المصروف ضمن الميزانية
            // ============================================
            public bool IsWithinBudget(decimal budgetLimit)
            {
                return this.Amount <= budgetLimit;
            }

            // ============================================
            // 40. الحصول على معلومات التحليل
            // ============================================
            public string GetAnalysisInfo()
            {
                decimal dailyAvg = CalculateDailyAverage();
                decimal percentageOfTotal = GetTotalExpenses() > 0 ?
                    (this.Amount / GetTotalExpenses()) * 100 : 0;

                return $"المبلغ: {this.Amount:C}\n" +
                       $"نسبة من إجمالي المصروفات: {Math.Round(percentageOfTotal, 2)}%\n" +
                       $"متوسط المصروفات اليومي: {dailyAvg:C}\n" +
                       $"مقارنة بالمتوسط: {(this.Amount > dailyAvg ? "أعلى" : "أقل أو يساوي")}";
            }
        }
    }


