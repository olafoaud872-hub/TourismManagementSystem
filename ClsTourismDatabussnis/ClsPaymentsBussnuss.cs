using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsPaymentsBussnuss
    {
            // ============================================
            // خصائص الفئة
            // ============================================
            public int PaymentID { get; set; }
            public int BookingID { get; set; }
            public DateTime PaymentDate { get; set; }
            public decimal Amount { get; set; }
            public string PaymentMethod { get; set; }
            public string ReceiptNumber { get; set; }
            public int? CollectedBy { get; set; }
            public string Notes { get; set; }
            public DateTime CreatedDate { get; set; }

            // معلومات إضافية للعرض
            public string CustomerName { get; set; }
            public string CustomerPhone { get; set; }
            public string CollectedByName { get; set; }
            public decimal BookingTotalCost { get; set; }
            public decimal BookingPaidAmount { get; set; }
            public decimal BookingRemainingAmount { get; set; }

            // ============================================
            // المنشئات
            // ============================================
            public ClsPaymentsBussnuss()
            {
                PaymentID = -1;
                BookingID = -1;
                PaymentDate = DateTime.Now;
                Amount = 0;
                PaymentMethod = "نقدي";
                ReceiptNumber = GenerateReceiptNumber();
                CollectedBy = null;
                Notes = "";
                CreatedDate = DateTime.Now;
                CustomerName = "";
                CustomerPhone = "";
                CollectedByName = "";
                BookingTotalCost = 0;
                BookingPaidAmount = 0;
                BookingRemainingAmount = 0;
            }

            public ClsPaymentsBussnuss(int paymentID)
            {
                this.PaymentID = paymentID;
                LoadPaymentInfo();
            }

            public ClsPaymentsBussnuss(
                int paymentID,
                int bookingID,
                DateTime paymentDate,
                decimal amount,
                string paymentMethod,
                string receiptNumber,
                int? collectedBy,
                string notes,
                DateTime createdDate)
            {
                PaymentID = paymentID;
                BookingID = bookingID;
                PaymentDate = paymentDate;
                Amount = amount;
                PaymentMethod = paymentMethod;
                ReceiptNumber = receiptNumber;
                CollectedBy = collectedBy;
                Notes = notes;
                CreatedDate = createdDate;
                LoadAdditionalInfo();
            }

            // ============================================
            // 1. إضافة دفعة جديدة
            // ============================================
            public bool AddNewPayment()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidatePaymentData();

                    // التأكد من عدم تكرار رقم الإيصال
                    if (!string.IsNullOrEmpty(this.ReceiptNumber) &&
                        IsReceiptNumberExist(this.ReceiptNumber))
                    {
                        throw new Exception("رقم الإيصال مسجل بالفعل");
                    }

                    // التحقق من عدم تجاوز المبلغ المتبقي
                    if (!ValidatePaymentAmount())
                    {
                        throw new Exception("المبلغ يتجاوز المبلغ المتبقي للحجز");
                    }

                    // استدعاء دالة البيانات
                    int newPaymentID = ClsPaymentsData.AddNewPayment(
                        this.BookingID,
                        this.PaymentDate,
                        this.Amount,
                        this.PaymentMethod,
                        this.ReceiptNumber,
                        this.CollectedBy,
                        this.Notes);

                    if (newPaymentID > 0)
                    {
                        this.PaymentID = newPaymentID;

                       
    // تحديث المبلغ المدفوع في الحجز
                    UpdateBookingPaymentAmount();

                        // تحميل معلومات إضافية
                        LoadAdditionalInfo();

                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في إضافة الدفعة: {ex.Message}");
                }
            }

            // ============================================
            // 2. جلب معلومات الدفعة
            // ============================================
            public bool GetPaymentInfoByID(int paymentID)
            {
                try
                {
                    return LoadPaymentInfo(paymentID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في جلب معلومات الدفعة: {ex.Message}");
                }
            }

        public int GetYearlyRevenue()
        {
            return ClsPaymentsData.GetYearlyRevenue();
        }

        public int GetDailyRevenue()
        {
            return ClsPaymentsData.GetTodayPaymentsCount();
        }
        // ============================================
        // 3. تحديث بيانات الدفعة
        // ============================================
        public bool UpdatePayment()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidatePaymentData();

                    // التأكد من وجود الدفعة
                    if (!ClsPaymentsData.IsPaymentExist(this.PaymentID))
                    {
                        throw new Exception("الدفعة غير موجودة");
                    }

                    // التحقق من عدم تكرار رقم الإيصال مع دفعة أخرى
                    if (!string.IsNullOrEmpty(this.ReceiptNumber) &&
                        IsReceiptNumberExist(this.ReceiptNumber, this.PaymentID))
                    {
                        throw new Exception("رقم الإيصال مسجل لدفعة أخرى");
                    }

                    // التحقق من عدم تجاوز المبلغ المتبقي (إذا تغير المبلغ)
                    if (!ValidatePaymentAmountForUpdate())
                    {
                        throw new Exception("المبلغ الجديد يتجاوز المبلغ المتبقي للحجز");
                    }

                    bool result = ClsPaymentsData.UpdatePayment(
                        this.PaymentID,
                        this.BookingID,
                        this.PaymentDate,
                        this.Amount,
                        this.PaymentMethod,
                        this.ReceiptNumber,
                        this.CollectedBy,
                        this.Notes);

                    if (result)
                    {
                        // تحديث المبلغ المدفوع في الحجز
                        UpdateBookingPaymentAmount();
                        LoadAdditionalInfo();
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث بيانات الدفعة: {ex.Message}");
                }
            }
       //public static int GetDailyRevenue()
       // {
       //     return ClsCustomers.GetDailyRevenue();
       // }
            // ============================================
            // 4. حذف دفعة
            // ============================================
            public static bool DeletePayment(int paymentID)
            {
                try
                {
                    // جلب معلومات الدفعة للحصول على booking_id
                    int bookingID = GetPaymentBookingID(paymentID);

                    bool result = ClsPaymentsData.DeletePayment(paymentID);

                    if (result && bookingID > 0)
                    {
                    // تحديث المبلغ المدفوع في الحجز بعد الحذف
                    ClsPaymentsData.UpdateBookingPaymentAmount(bookingID);
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في حذف الدفعة: {ex.Message}");
                }
            }

            // ============================================
            // 5. التحقق من وجود دفعة
            // ============================================
            public static bool IsPaymentExist(int paymentID)
            {
                return ClsPaymentsData.IsPaymentExist(paymentID);
            }

            
            // ============================================
            // 6. جلب جميع المدفوعات للحجز
            // ============================================
            public static DataTable GetPaymentsByBooking(int bookingID)
            {
                return ClsPaymentsData.GetPaymentsByBooking(bookingID);
            }

            // ============================================
            // 7. جلب إجمالي المدفوعات للحجز
            // ============================================
            public static decimal GetTotalPaymentsForBooking(int bookingID)
            {
                return ClsPaymentsData.GetTotalPaymentsForBooking(bookingID);
            }

            // ============================================
            // 8. البحث عن دفعة برقم الإيصال
            // ============================================
            public static DataTable FindPaymentByReceiptNumber(string receiptNumber)
            {
                return ClsPaymentsData.FindPaymentByReceiptNumber(receiptNumber);
            }

            // ============================================
            // 9. جلب جميع المدفوعات
            // ============================================
            public static DataTable GetAllPayments()
            {
                return ClsPaymentsData.GetAllPayments();
            }

            // ============================================
            // 10. جلب المدفوعات حسب التاريخ
            // ============================================
            public static DataTable GetPaymentsByDateRange(DateTime fromDate, DateTime toDate)
            {
                return ClsPaymentsData.GetPaymentsByDateRange(fromDate, toDate);
            }

            // ============================================
            // 11. جلب المدفوعات حسب طريقة الدفع
            // ============================================
            public static DataTable GetPaymentsByPaymentMethod(string paymentMethod)
            {
                return ClsPaymentsData.GetPaymentsByPaymentMethod(paymentMethod);
            }

            // ============================================
            // 12. جلب المدفوعات حسب الموظف المحصل
            // ============================================
            public static DataTable GetPaymentsByCollector(int collectedBy)
            {
                return ClsPaymentsData.GetPaymentsByCollector(collectedBy);
            }

            // ============================================
            // 13. جلب عدد المدفوعات
            // ============================================
            public static int GetPaymentsCount()
            {
                return ClsPaymentsData.GetPaymentsCount();
            }

            // ============================================
            // 14. جلب إجمالي المدفوعات
            // ============================================
            public static decimal GetTotalPayments()
            {
                return ClsPaymentsData.GetTotalPayments();
            }

            // ============================================
            // 15. جلب إحصائيات المدفوعات
            // ============================================
            public static DataTable GetPaymentStatistics()
            {
                return ClsPaymentsData.GetPaymentStatistics();
            }

            // ============================================
            // 16. جلب المدفوعات حسب طريقة الدفع (إحصائية)
            // ============================================
            public static DataTable GetPaymentMethodStatistics()
            {
                return ClsPaymentsData.GetPaymentMethodStatistics();
            }

            // ============================================
            // 17. جلب آخر 10 مدفوعات
            // ============================================
            public static DataTable GetLastPayments(int count = 10)
            {
                return ClsPaymentsData.GetLastPayments(count);
            }

        
            // ============================================
            // 18. البحث المتقدم في المدفوعات
            // ============================================
            public static DataTable AdvancedPaymentSearch(
                int? bookingID = null,
                string receiptNumber = "",
                string customerName = "",
                string paymentMethod = "",
                int? collectedBy = null,
                DateTime? fromDate = null,
                DateTime? toDate = null,
                decimal? minAmount = null,
                decimal? maxAmount = null)
            {
                return ClsPaymentsData.AdvancedPaymentSearch(
                    bookingID, receiptNumber, customerName, paymentMethod,
                    collectedBy, fromDate, toDate, minAmount, maxAmount);
            }

            // ============================================
            // 19. جلب إجمالي المدفوعات اليوم
            // ============================================
            public static decimal GetTodayTotalPayments()
            {
                return ClsPaymentsData.GetTodayTotalPayments();
            }

            // ============================================
            // 20. جلب عدد المدفوعات اليوم
            // ============================================
            public static decimal GetTodayPaymentsCount()
            {
                return ClsPaymentsData.GetTodayTotalPayments();
            }

            // ============================================
            // 21. جلب إجمالي المدفوعات حسب اليوم
            // ============================================
            public static DataTable GetDailyPaymentsSummary(DateTime date)
            {
                return ClsPaymentsData.GetDailyPaymentsSummary(date);
            }

            // ============================================
            // 22. جلب إجمالي المدفوعات حسب الشهر
            // ============================================
            public static DataTable GetMonthlyPaymentsSummary(int year, int month)
            {
                return ClsPaymentsData.GetMonthlyPaymentsSummary(year, month);
            }

            // ============================================
            // 23. جلب رقم الحجز للدفعة
            // ============================================
            private static int GetPaymentBookingID(int paymentID)
            {
                try
                {
                    // طريقة مبسطة لجلب booking_id
                    DataTable dt = ClsPaymentsData.FindPaymentByReceiptNumber("");
                    foreach (DataRow row in dt.Rows)
                    {
                        if (Convert.ToInt32(row["payment_id"]) == paymentID)
                            return Convert.ToInt32(row["booking_id"]);
                    }
                    return -1;
                }
                catch
                {
                    return -1;
                }
            }

            // ============================================
            // 24. تحميل معلومات الدفعة
            // ============================================
            private bool LoadPaymentInfo(int paymentID = -1)
            {
                if (paymentID == -1 && this.PaymentID == -1)
                    return false;

                int idToLoad = paymentID != -1 ? paymentID : this.PaymentID;

                int bookingID = 0;
                DateTime paymentDate = DateTime.Now, createdDate = DateTime.Now;
                decimal amount = 0;
                string paymentMethod = "", receiptNumber = "", notes = "";
                int? collectedBy = null;

                bool isFound = ClsPaymentsData.GetPaymentInfoByID(
                    idToLoad,
                    ref bookingID,
                    ref paymentDate,
                    ref amount,
                    ref paymentMethod,
                    ref receiptNumber,
                    ref collectedBy,
                    ref notes,
                    ref createdDate);

              
                 if (isFound)
                {
                    this.PaymentID = idToLoad;
                    this.BookingID = bookingID;
                    this.PaymentDate = paymentDate;
                    this.Amount = amount;
                    this.PaymentMethod = paymentMethod;
                    this.ReceiptNumber = receiptNumber;
                    this.CollectedBy = collectedBy;
                    this.Notes = notes;
                    this.CreatedDate = createdDate;

                    // تحميل معلومات إضافية
                    LoadAdditionalInfo();
                }

                return isFound;
            }

            // ============================================
            // 25. تحميل معلومات إضافية
            // ============================================
            private void LoadAdditionalInfo()
            {
                // جلب معلومات الحجز والعميل
                LoadBookingInfo();

                // جلب معلومات الموظف المحصل
                if (this.CollectedBy.HasValue)
                    LoadCollectorInfo();
            }

            // ============================================
            // 26. تحميل معلومات الحجز
            // ============================================
            private void LoadBookingInfo()
            {
                try
                {
                    // هنا يمكن استخدام ClsBookings لجلب معلومات الحجز
                    // مثال:
                    // ClsBookings booking = new ClsBookings(this.BookingID);
                    // this.BookingTotalCost = booking.TotalCost;
                    // this.BookingPaidAmount = booking.PaidAmount;
                    // this.BookingRemainingAmount = booking.RemainingAmount;
                    // this.CustomerName = booking.CustomerName;
                    // this.CustomerPhone = booking.CustomerPhone;

                    // طريقة مؤقتة لعرض البيانات
                    this.BookingTotalCost = GetTotalPaymentsForBooking(this.BookingID) * 2; // مثال
                    this.BookingPaidAmount = GetTotalPaymentsForBooking(this.BookingID);
                    this.BookingRemainingAmount = this.BookingTotalCost - this.BookingPaidAmount;
                    this.CustomerName = "عميل #" + this.BookingID;
                    this.CustomerPhone = "01XXXXXXXXX";
                }
                catch
                {
                    this.BookingTotalCost = 0;
                    this.BookingPaidAmount = 0;
                    this.BookingRemainingAmount = 0;
                    this.CustomerName = "غير معروف";
                    this.CustomerPhone = "";
                }
            }

            // ============================================
            // 27. تحميل معلومات الموظف المحصل
            // ============================================
            private void LoadCollectorInfo()
            {
                try
                {
                    if (this.CollectedBy.HasValue)
                    {
                        // هنا يمكن استخدام ClsEmployees لجلب معلومات الموظف
                        // مثال:
                        // ClsEmployees employee = new ClsEmployees(this.CollectedBy.Value);
                        // this.CollectedByName = employee.FullName;
                        this.CollectedByName = "موظف #" + this.CollectedBy.Value;
                    }
                    else
                    {
                        this.CollectedByName = "غير محدد";
                    }
                }
                catch
                {
                    this.CollectedByName = "غير معروف";
                }
            }

            // ============================================
            // 28. التحقق من صحة بيانات الدفعة
            // ============================================
            private void ValidatePaymentData()
            {
                if (this.BookingID <= 0)
                    throw new Exception("رقم الحجز مطلوب");

                if (this.PaymentDate > DateTime.Now)
                    throw new Exception("تاريخ الدفع لا يمكن أن يكون في المستقبل");

                if (this.Amount <= 0)
                    throw new Exception("مبلغ الدفع يجب أن يكون أكبر من صفر");

                if (string.IsNullOrWhiteSpace(this.PaymentMethod))
                    throw new Exception("طريقة الدفع مطلوبة");

             
               if (!string.IsNullOrEmpty(this.ReceiptNumber) && this.ReceiptNumber.Length < 3)
                    throw new Exception("رقم الإيصال يجب أن يكون 3 أحرف على الأقل");
            }

            // ============================================
            // 29. التحقق من وجود رقم الإيصال
            // ============================================
            private bool IsReceiptNumberExist(string receiptNumber, int excludePaymentID = -1)
            {
                return ClsPaymentsData.IsReceiptNumberExist(receiptNumber, excludePaymentID);
            }

            // ============================================
            // 30. التحقق من مبلغ الدفع
            // ============================================
            private bool ValidatePaymentAmount()
            {
                decimal remainingAmount = GetRemainingAmountForBooking(this.BookingID);
                return this.Amount <= remainingAmount;
            }

            // ============================================
            // 31. التحقق من مبلغ الدفع للتحديث
            // ============================================
            private bool ValidatePaymentAmountForUpdate()
            {
                // جلب المبلغ القديم للدفعة
                decimal oldAmount = GetOldPaymentAmount();

                // حساب المبلغ المتبقي مع إضافة المبلغ القديم
                decimal remainingAmount = GetRemainingAmountForBooking(this.BookingID) + oldAmount;

                return this.Amount <= remainingAmount;
            }

            // ============================================
            // 32. جلب المبلغ القديم للدفعة
            // ============================================
            private decimal GetOldPaymentAmount()
            {
                try
                {
                    // جلب معلومات الدفعة القديمة
                    int oldBookingID = 0;
                    DateTime oldPaymentDate = DateTime.Now, oldCreatedDate = DateTime.Now;
                    decimal oldAmount = 0;
                    string oldPaymentMethod = "", oldReceiptNumber = "", oldNotes = "";
                    int? oldCollectedBy = null;

                    bool found = ClsPaymentsData.GetPaymentInfoByID(
                        this.PaymentID,
                        ref oldBookingID,
                        ref oldPaymentDate,
                        ref oldAmount,
                        ref oldPaymentMethod,
                        ref oldReceiptNumber,
                        ref oldCollectedBy,
                        ref oldNotes,
                        ref oldCreatedDate);

                    return found ? oldAmount : 0;
                }
                catch
                {
                    return 0;
                }
            }

            // ============================================
            // 33. جلب المبلغ المتبقي للحجز
            // ============================================
            private decimal GetRemainingAmountForBooking(int bookingID)
            {
                try
                {
                    // هنا يمكن جلب المبلغ المتبقي من جدول الحجوزات
                    // مثال:
                    // ClsBookings booking = new ClsBookings(bookingID);
                    // return booking.RemainingAmount;

                    // طريقة مؤقتة
                    return this.BookingTotalCost - GetTotalPaymentsForBooking(bookingID);
                }
                catch
                {
                    return 0;
                }
            }

            // ============================================
            // 34. تحديث المبلغ المدفوع في الحجز
            // ============================================
            private void UpdateBookingPaymentAmount()
            {
            ClsPaymentsData.UpdateBookingPaymentAmount(this.BookingID);
            }

            // ============================================
            // 35. توليد رقم إيصال تلقائي
            // ============================================
            private string GenerateReceiptNumber()
    

{
            string prefix = "PAY";
            string year = DateTime.Now.Year.ToString().Substring(2);
            string month = DateTime.Now.Month.ToString("D2");
            string day = DateTime.Now.Day.ToString("D2");
            
            return $"{prefix}{year}{month}{day}001";
        }

        // ============================================
        // 36. جلب طرق الدفع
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
            // 37. جلب معلومات الدفعة كسلسلة نصية
            // ============================================
            public override string ToString()
            {
                return $"الدفعة #{this.PaymentID} - {this.Amount:C} - {this.PaymentDate:yyyy/MM/dd}";
            }

            // ============================================
            // 38. جلب ملخص الدفعة
            // ============================================
            public string GetPaymentSummary()
            {
                return $"رقم الدفعة: {this.PaymentID}\n" +
                       $"رقم الحجز: {this.BookingID}\n" +
                       $"التاريخ: {this.PaymentDate:yyyy/MM/dd}\n" +
                       $"المبلغ: {this.Amount:C}\n" +
                       $"طريقة الدفع: {this.PaymentMethod}\n" +
                       $"رقم الإيصال: {this.ReceiptNumber}\n" +
                       $"المحصل بواسطة: {this.CollectedByName}\n" +
                       $"العميل: {this.CustomerName}";
            }

            // ============================================
            // 39. إنشاء إيصال الدفع
            // ============================================
            public string GenerateReceipt()
            {
                return $"========================================\n" +
                       $"           إيصال دفع\n" +
                       $"========================================\n" +
                       $"رقم الإيصال: {this.ReceiptNumber}\n" +
                       $"رقم الدفعة: {this.PaymentID}\n" +
                       $"رقم الحجز: {this.BookingID}\n" +
                       $"تاريخ الدفع: {this.PaymentDate:yyyy/MM/dd}\n" +
                       $"المبلغ: {this.Amount:C}\n" +
                       $"طريقة الدفع: {this.PaymentMethod}\n" +
                       $"العميل: {this.CustomerName}\n" +
                       $"الهاتف: {this.CustomerPhone}\n" +
                       $"المحصل: {this.CollectedByName}\n" +
                       $"ملاحظات: {this.Notes}\n" +
                       $"تاريخ الإنشاء: {this.CreatedDate:yyyy/MM/dd}\n" +
                       $"========================================";
            }

            // ============================================
            // 40. نسخ بيانات الدفعة
            // ============================================
            public ClsPaymentsBussnuss Clone()
            {
                return new ClsPaymentsBussnuss(
                    this.PaymentID,
                    this.BookingID,
                    this.PaymentDate,
                    this.Amount,
                    this.PaymentMethod,
                    this.ReceiptNumber,
                    this.CollectedBy,
                    this.Notes,
                    this.CreatedDate);
            }

            // ============================================
            // 41. تصدير بيانات الدفعة
            // ============================================
            public string ExportToCSV()
            {
                return $"{this.PaymentID},{this.BookingID},{this.PaymentDate:yyyy-MM-dd}," +
                       $"{this.Amount},{this.PaymentMethod},{this.ReceiptNumber}," +
                       $"{this.CollectedBy},{this.Notes},{this.CreatedDate:yyyy-MM-dd}";
            }


        // ============================================
        // 42. حساب نسبة الدفع
        // ============================================
        public decimal CalculatePaymentPercentage()
        {
            if (this.BookingTotalCost <= 0)
                return 0;

            return Math.Round((this.Amount / this.BookingTotalCost) * 100, 2);
        }

        // ============================================
        // 43. التحقق مما إذا كانت الدفعة كاملة
        // ============================================
        public bool IsFullPayment()
        {
            return this.Amount >= this.BookingRemainingAmount;
        }

        // ============================================
        // 44. جلب حالة الدفعة
        // ============================================
        public string GetPaymentStatus()
        {
            if (this.Amount <= 0)
                return "غير مدفوع";
            else if (IsFullPayment())
                return "مدفوع بالكامل";
            else
                return "مدفوع جزئياً";
        }
    }
}

 