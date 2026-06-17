using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsTripsBussnss
    {

 
            // ============================================
            // خصائص الفئة
            // ============================================
            public int TripID { get; set; }
            public string TripCode { get; set; }
            public string TripName { get; set; }
            public string Destination { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
          
            public decimal BasePrice { get; set; }
            public string Status { get; set; }
            public int? TripManagerID { get; set; }
            public string Notes { get; set; }
       public int CurrentBookings { get; set; }

            // معلومات إضافية للعرض
            public string TripManagerName { get; set; }
            public int BookingsCount { get; set; }
            
            public int AvailableSeats { get; set; }
        // الايرادات 
            public decimal TotalRevenue { get; set; }

            // ============================================
            // المنشئات
            // ============================================
            public ClsTripsBussnss()
            {
                TripID = -1;
                TripCode = GenerateTripCode();
                TripName = "";
                Destination = "";
                StartDate = DateTime.Now.AddDays(7);
                EndDate = DateTime.Now.AddDays(10);
                BasePrice = 1000;
                Status = "مخطط";
                TripManagerID = null;
                Notes = "";
                TripManagerName = "";
                BookingsCount = 0;
               CurrentBookings = 0;
                TotalRevenue = 0;
            }

            public ClsTripsBussnss(int tripID)
            {
                this.TripID = tripID;
                LoadTripInfo();
            }

            public ClsTripsBussnss(
                int tripID,
                string tripCode,
                string tripName,
                string destination,
                DateTime startDate,
                DateTime endDate,
               int CurrentBookings,
              
                decimal basePrice,
                string status,
                int? tripManagerID,
                string notes
                )
            {
                TripID = tripID;
                TripCode = tripCode;
                TripName = tripName;
                Destination = destination;
                StartDate = startDate;
                EndDate = endDate;
                CurrentBookings = CurrentBookings;
                BasePrice = BasePrice;
                Status = status;
                TripManagerID = tripManagerID;
                Notes = notes;
               
                LoadAdditionalInfo();
            }

            // ============================================
            // 1. إضافة رحلة جديدة
            // ============================================
            public bool AddNewTrip()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateTripData();

                    // التأكد من عدم تكرار كود الرحلة
                    if (IsTripCodeExist(this.TripCode))
                    {
                        throw new Exception("كود الرحلة مسجل بالفعل");
                    }

                    // حساب عدد الأيام تلقائياً
                 
             
                    // استدعاء دالة البيانات
                    int newTripID = ClsTripsData.AddNewTrip(
                        this.TripCode,
                        this.TripName,
                        this.Destination,
                        this.StartDate,
                        this.EndDate,
                        this.CurrentBookings,
                        this.BasePrice,
                        this.Status,
                        this.TripManagerID,
                        this.Notes);

                
                if (newTripID > 0)
                    {

                        this.TripID = newTripID;
                        LoadAdditionalInfo();
                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في إضافة الرحلة: {ex.Message}");
                }
            }

            // ============================================
            // 2. جلب معلومات الرحلة
            // ============================================
            public bool GetTripInfoByID(int tripID)
            {
                try
                {
                    return LoadTripInfo(tripID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في جلب معلومات الرحلة: {ex.Message}");
                }
            }

        public static string GetNameTripbyID(string tripID)
        {
            DataTable dt = ClsTripsData.FindTripByName(tripID);
            if(dt !=null &&dt.Rows.Count>0)
            {
                return dt.Rows[0]["TripName"].ToString();

            }else
            {
                return string.Empty;
            }

        }

            // ============================================
            // 3. تحديث بيانات الرحلة
            // ============================================
            public bool UpdateTrip()
            {
                try
                {
                    // التحقق من صحة البيانات
                    ValidateTripData();

                    // التأكد من وجود الرحلة
                    if (!ClsTripsData.IsTripExist(this.TripID))
                    {
                        throw new Exception("الرحلة غير موجودة");
                    }

                    // التحقق من عدم تكرار كود الرحلة مع رحلة أخرى
                    if (IsTripCodeExist(this.TripCode, this.TripID))
                    {
                        throw new Exception("كود الرحلة مسجل لرحلة أخرى");
                    }

                   
                  
             
                    bool result = ClsTripsData.UpdateTrip(
                        this.TripID,
                        this.TripCode,
                        this.TripName,
                        this.Destination,
                        this.StartDate,
                        this.EndDate,
                        this.CurrentBookings,
                        this.BasePrice,
                        this.Status,
                        this.TripManagerID,
                        this.Notes);

                    if (result)
                    {
                        LoadAdditionalInfo();
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث بيانات الرحلة: {ex.Message}");
                }
            }

            // ============================================
            // 4. تحديث حالة الرحلة فقط
            // ============================================
            public bool UpdateTripStatus(string status)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(status))
                        throw new Exception("حالة الرحلة مطلوبة");

                    this.Status = status;
                    return ClsTripsData.UpdateTripStatus(this.TripID, status);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث حالة الرحلة: {ex.Message}");
                }
            }

            // ============================================
            // 5. حذف رحلة
            // ============================================
            public static bool DeleteTrip(int tripID)
            {
                try
                {
                    return ClsTripsData.DeleteTrip(tripID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في حذف الرحلة: {ex.Message}");
                }
            }

            // ============================================
            // 6. التحقق من وجود رحلة
            // ============================================
            public static bool IsTripExist(int tripID)
            {
                return ClsTripsData.IsTripExist(tripID);
            }

        public static ClsTripsBussnss Find(int tripID)
        {

            string Tripcode = "", TripName = "", Destination = "", status="", notes="";
            DateTime EndDate =DateTime.Now;
            DateTime StartDate=DateTime.Now;
            decimal Baseprice = 1;
            int CurrentBookings = 1;
            int TripManagerID=1;

            bool IsFound = ClsTripsData.GetTripInfoByID
                                (
                                      tripID,
                                 ref  Tripcode,
                                 ref  TripName,
                                 ref  Destination,
                                 ref  StartDate,
                                 ref  EndDate,
                                 ref  CurrentBookings,
                                 ref  Baseprice,
                                 ref  status,
                                 ref  TripManagerID,
                                 ref  notes
                                );

            if (IsFound)
                //we return new object of that person with the right data
                return new ClsTripsBussnss(
                tripID,
                Tripcode,
              TripName,
               Destination,
                StartDate,
                 EndDate,
               CurrentBookings,
                Baseprice,
                status,
                TripManagerID,
                notes);
            else
                return null;
        }

        // ============================================
        // 7. البحث عن رحلة بالكود
        // ============================================
        public static DataTable FindTripByCode(string tripCode)
            {
                return ClsTripsData.FindTripByCode(tripCode);
            }

            // ============================================
            // 8. البحث عن رحلة بالاسم
            // ============================================
            public static DataTable FindTripByName(string tripName)
            {
                return ClsTripsData.FindTripByName(tripName);
            }

            // ============================================
            // 9. البحث عن رحلة بالوجهة
            // ============================================
            public static DataTable FindTripByDestination(string destination)
            {
                return ClsTripsData.FindTripByDestination(destination);
            }

            // ============================================
            // 10. جلب جميع الرحلات
            // ============================================
            public static DataTable GetAllTrips()
            {
                return ClsTripsData.GetAllTrips();
            }

            // ============================================
            // 11. جلب الرحلات النشطة
            // ============================================
            public static DataTable GetActiveTrips()
            {
                return ClsTripsData.GetActiveTrips();
            }

            // ============================================
            // 12. جلب الرحلات حسب التاريخ
            // ============================================
            public static DataTable GetTripsByDateRange(DateTime fromDate, DateTime toDate)
            {
                return ClsTripsData.GetTripsByDateRange(fromDate, toDate);
            }

            // ============================================
            // 13. جلب الرحلات حسب الحالة
            // ============================================
            public static DataTable GetTripsByStatus(string status)
            {
                return ClsTripsData.GetTripsByStatus(status);
            }

            // ============================================
            // 14. جلب عدد الرحلات
            // ============================================
            public static int GetTripsCount()
            {
                return ClsTripsData.GetTripsCount();
            }


        // هذه الدالة تأخذ DataTable الحجوزات وتضيف عمود TripName
        public static void AddTripNamesToBookings(DataTable bookings)
        {
            // إذا العمود مش موجود، ضيفيه
            if (!bookings.Columns.Contains("TripName"))
                bookings.Columns.Add("TripName");

            // عدلي كل صف وأجيبي اسم الرحلة
            foreach (DataRow row in bookings.Rows)
            {
                int tripID = Convert.ToInt32(row["trip_id"]);
                ClsTripsBussnss trip = new ClsTripsBussnss(tripID); // استدعاء الكلاس
                row["TripName"] = trip.TripName;
            }
        }
        // ============================================
        // 15. جلب عدد الرحلات النشطة
        // ============================================
        public static int GetActiveTripsCount()
            {
                return ClsTripsData.GetActiveTripsCount();
            }

            // ============================================
            // 16. جلب عدد الرحلات حسب الحالة
            // ============================================
            public static DataTable GetTripsCountByStatus()
            {
                return ClsTripsData.GetTripsCountByStatus();
            }

            // ============================================
            // 17. جلب عدد الحجوزات للرحلة
            // ============================================
            public int GetTripBookingsCount()
            {
                if (this.TripID <= 0)
                    return 0;

                return ClsTripsData.GetTripBookingsCount(this.TripID);
            }

            // ============================================
            // 18. جلب عدد المقاعد المتاحة للرحلة
            // ============================================
            //public int GetTripAvailableSeats()
            //{
            //    if (this.TripID <= 0)
            //        return this.MaxCapacity;

            //    return ClsTripsData.GetTripAvailableSeats(this.TripID);
            //}

            // ============================================


            // 19. جلب إجمالي الإيرادات للرحلة
            // ============================================
            public decimal GetTripTotalRevenue()
            {
                if (this.TripID <= 0)
                    return 0;

                return ClsTripsData.GetTripTotalRevenue(this.TripID);
            }

            // ============================================
            // 20. جلب آخر 10 رحلات
            // ============================================
            public static DataTable GetLastTrips(int count = 10)
            {
                return ClsTripsData.GetLastTrips(count);
            }

            // ============================================
            // 21. البحث المتقدم في الرحلات
            // ============================================
            public static DataTable AdvancedTripSearch(
                string tripCode = "",
                string tripName = "",
                string destination = "",
                string status = "",
                int? tripManagerID = null,
                DateTime? fromStartDate = null,
                DateTime? toStartDate = null,
                decimal? minPrice = null,
                decimal? maxPrice = null)
            {
                return ClsTripsData.AdvancedTripSearch(
                    tripCode, tripName, destination, status, tripManagerID,
                    fromStartDate, toStartDate, minPrice, maxPrice);
            }

            // ============================================
            // 22. جلب إحصائيات الرحلات
            // ============================================
            public static DataTable GetTripStatistics()
            {
                return ClsTripsData.GetTripStatistics();
            }

            // ============================================
            // 23. جلب الرحلات حسب المدير
            // ============================================
            public static DataTable GetTripsByManager(int tripManagerID)
            {
                return ClsTripsData.GetTripsByManager(tripManagerID);
            }

            // ============================================
            // 24. جلب الرحلات القادمة (خلال شهر)
            // ============================================
            public static DataTable GetUpcomingTrips()
            {
                return ClsTripsData.GetUpcomingTrips();
            }

            // ============================================
            // 25. جلب الرحلات الجارية حالياً
            // ============================================
            public static DataTable GetOngoingTrips()
            {
                return ClsTripsData.GetOngoingTrips();
            }

            // ============================================
            // 26. تحميل معلومات الرحلة
            // ============================================
            private bool LoadTripInfo(int tripID = -1)
            {
                if (tripID == -1 && this.TripID == -1)
                    return false;

                int idToLoad = tripID != -1 ? tripID : this.TripID;
            int CurrentBookings = 1;
                string tripCode = "", tripName = "", Destination = "", status = "", notes = "";
            DateTime startDate = DateTime.Now, endDate = DateTime.Now;
              
                decimal Baseprice = 0;
                int TripManagerID = 1;

          
                bool isFound = ClsTripsData.GetTripInfoByID(
                    idToLoad,
                    ref tripCode,
                    ref tripName,
                    ref Destination,
                    ref startDate,
                    ref endDate,
                    ref CurrentBookings,
                    ref Baseprice,
                    ref status,
                    ref TripManagerID,
                    ref notes
                    );

                if (isFound)
                {
                    this.TripID = idToLoad;

                  
                    this.TripCode = tripCode;
                    this.TripName = tripName;
                    this.Destination = Destination;
                    this.StartDate = startDate;
                    this.EndDate = endDate;
                    
                    this.BasePrice = BasePrice;
                    this.Status = status;
                    this.TripManagerID = TripManagerID;
                    this.Notes = notes;
                  

                    // تحميل معلومات إضافية
                    LoadAdditionalInfo();
                }

                return isFound;
            }

            // ============================================
            // 27. تحميل معلومات إضافية
            // ============================================
            private void LoadAdditionalInfo()
            {
                // جلب معلومات المدير
                if (this.TripManagerID.HasValue)
                    LoadManagerInfo();

                // جلب الإحصائيات
                LoadStatistics();
            }

            // ============================================
            // 28. تحميل معلومات مدير الرحلة
            // ============================================
            private void LoadManagerInfo()
            {
                try
                {
                    if (this.TripManagerID.HasValue && this.TripManagerID.Value > 0)
                    {
                        // هنا يمكن استخدام ClsEmployees لجلب معلومات الموظف
                        // مثال:
                        // ClsEmployees manager = new ClsEmployees(this.TripManagerID.Value);
                        // this.TripManagerName = manager.FullName;
                        this.TripManagerName = "مدير #" + this.TripManagerID.Value;
                    }
                    else
                    {
                        this.TripManagerName = "غير محدد";
                    }
                }
                catch
                {
                    this.TripManagerName = "غير معروف";
                }
            }

            // ============================================
            // 29. تحميل الإحصائيات
            // ============================================
            private void LoadStatistics()
            {
                try
                {
                    this.BookingsCount = GetTripBookingsCount();
                   // this.AvailableSeats = GetTripAvailableSeats();
                    this.TotalRevenue = GetTripTotalRevenue();
                }
                catch
                {
                    this.BookingsCount = 0;
//this.AvailableSeats = this.MaxCapacity;
                    this.TotalRevenue = 0;
                }
            }

            // ============================================
            // 30. التحقق من صحة بيانات الرحلة
            // ============================================
            private void ValidateTripData()
            {
                if (string.IsNullOrWhiteSpace(this.TripCode))
                    throw new Exception("كود الرحلة مطلوب");

                if (string.IsNullOrWhiteSpace(this.TripName))
                    throw new Exception("اسم الرحلة مطلوب");

                if (string.IsNullOrWhiteSpace(this.Destination))
                    throw new Exception("الوجهة مطلوبة");

                if (this.StartDate < DateTime.Today)
                    throw new Exception("تاريخ البدء لا يمكن أن يكون في الماضي");

                if (this.EndDate <= this.StartDate)
                    throw new Exception("تاريخ الانتهاء يجب أن يكون بعد تاريخ البدء");

                //if (this.MaxCapacity <= 0)
                //    throw new Exception("السعة القصوى يجب أن تكون أكبر من صفر");

                if (this.BasePrice <= 0)
                    throw new Exception("السعر الأساسي يجب أن يكون أكبر من صفر");

                if (string.IsNullOrWhiteSpace(this.Status))
                    throw new Exception("حالة الرحلة مطلوبة");
            }

            // ============================================

           
            // 31. التحقق من وجود كود الرحلة
            // ============================================
            private bool IsTripCodeExist(string tripCode, int excludeTripID = -1)
            {
                return ClsTripsData.IsTripCodeExist(tripCode, excludeTripID);
            }

            // ============================================
            // 32. حساب عدد الأيام تلقائياً
            // ============================================
          
            // ============================================
            // 33. توليد كود رحلة تلقائي
            // ============================================
            private string GenerateTripCode()
            {
                string prefix = "TRP";
                string year = DateTime.Now.Year.ToString().Substring(2);
                string month = DateTime.Now.Month.ToString("D2");

                return $"{prefix}{year}{month}001";
            }

            // ============================================
            // 34. جلب حالات الرحلة
            // ============================================
            public static DataTable GetTripStatuses()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("StatusID", typeof(string));
                dt.Columns.Add("StatusName", typeof(string));
                dt.Columns.Add("Description", typeof(string));

                dt.Rows.Add("مخطط", "مخطط", "الرحلة في مرحلة التخطيط");
                dt.Rows.Add("نشط", "نشط", "الرحلة نشطة ومفتوحة للحجز");
                dt.Rows.Add("مكتمل", "مكتمل", "الرحلة مكتملة العدد");
                dt.Rows.Add("جاري", "جاري", "الرحلة قيد التنفيذ حالياً");
                dt.Rows.Add("منتهي", "منتهي", "الرحلة انتهت");
                dt.Rows.Add("ملغي", "ملغي", "الرحلة ملغاة");
                dt.Rows.Add("مؤجل", "مؤجل", "الرحلة مؤجلة");

                return dt;
            }

            // ============================================
            // 35. جلب الوجهات الشائعة
            // ============================================
            public static DataTable GetPopularDestinations()
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("DestID", typeof(string));
                dt.Columns.Add("DestName", typeof(string));
                dt.Columns.Add("Country", typeof(string));

                dt.Rows.Add("شرم الشيخ", "شرم الشيخ", "مصر");
                dt.Rows.Add("الغردقة", "الغردقة", "مصر");
                dt.Rows.Add("مرسى علم", "مرسى علم", "مصر");
                dt.Rows.Add("العين السخنة", "العين السخنة", "مصر");
                dt.Rows.Add("الأسكندرية", "الأسكندرية", "مصر");
                dt.Rows.Add("دبي", "دبي", "الإمارات");
                dt.Rows.Add("أبوظبي", "أبوظبي", "الإمارات");
                dt.Rows.Add("الرياض", "الرياض", "السعودية");
                dt.Rows.Add("جدة", "جدة", "السعودية");
                dt.Rows.Add("المنامة", "المنامة", "البحرين");
                dt.Rows.Add("الدوحة", "الدوحة", "قطر");
                dt.Rows.Add("الكويت", "الكويت", "الكويت");
                dt.Rows.Add("عمّان", "عمّان", "الأردن");
                dt.Rows.Add("بيروت", "بيروت", "لبنان");
                dt.Rows.Add("اسطنبول", "اسطنبول", "تركيا");
                dt.Rows.Add("أنطاليا", "أنطاليا", "تركيا");

                return dt;
            }

            // ============================================
            // 36. جلب معلومات الرحلة كسلسلة نصية
            // ============================================
            public override string ToString()
            {
                return $"{this.TripName} ({this.TripCode}) - {this.Destination} - {this.Status}";
            }

            // ============================================
            // 37. جلب ملخص الرحلة
            // ============================================
            public string GetTripSummary()
    

{
            return $"الرحلة: {this.TripName}\n" +
                   $"الكود: {this.TripCode}\n" +
                   $"الوجهة: {this.Destination}\n" +
                   $"الفترة: {this.StartDate:yyyy/MM/dd} إلى {this.EndDate:yyyy/MM/dd}\n" +
                  
                   $"المقاعد المتاحة: {this.AvailableSeats}\n" +
                   $"السعر الأساسي: {this.BasePrice:C}\n" +
                   $"الحالة: {this.Status}\n" +
                   $"مدير الرحلة: {this.TripManagerName}";
        }

        // ============================================
        // 38. إنشاء بطاقة الرحلة
        // ============================================
        public string GenerateTripCard()
            {
                return $"========================================\n" +
                       $"           بطاقة الرحلة\n" +
                       $"========================================\n" +
                       $"رقم الرحلة: {this.TripID}\n" +
                       $"الكود: {this.TripCode}\n" +
                       $"الاسم: {this.TripName}\n" +
                       $"الوجهة: {this.Destination}\n" +
                       $"تاريخ البدء: {this.StartDate:yyyy/MM/dd}\n" +
                       $"تاريخ الانتهاء: {this.EndDate:yyyy/MM/dd}\n" +
                     
                       $"المقاعد المتاحة: {this.AvailableSeats}\n" +
                       $"السعر الأساسي: {this.BasePrice:C}\n" +
                       $"الحالة: {this.Status}\n" +
                       $"مدير الرحلة: {this.TripManagerName}\n" +
                       $"عدد الحجوزات: {this.BookingsCount}\n" +
                       $"الإيرادات: {this.TotalRevenue:C}\n" +
                       $"========================================";
            }

            // ============================================
            // 39. نسخ بيانات الرحلة
            // ============================================
            public ClsTripsBussnss Clone()
            {
                return new ClsTripsBussnss(
                    this.TripID,
                    this.TripCode,
                    this.TripName,
                    this.Destination,
                    this.StartDate,
                    this.EndDate,
                    this.CurrentBookings,
                    this.BasePrice,
                    this.Status,
                    this.TripManagerID,
                    this.Notes
                    );
            }

            // ============================================
            // 40. تصدير بيانات الرحلة
            // ============================================
            public string ExportToCSV()
            {
                return $"{this.TripID},{this.TripCode},{this.TripName},{this.Destination}," +
                       $"{this.StartDate:yyyy-MM-dd},{this.EndDate:yyyy-MM-dd}," +
                       $"{this.BasePrice},{this.Status},{this.TripManagerID}," +
                       $"{this.Notes}";
            }

            // ============================================
            // 41. حساب أيام حتى بدء الرحلة
            // ============================================
            public int GetDaysUntilStart()
            {
                TimeSpan duration = this.StartDate - DateTime.Now;
                return (int)Math.Max(0, duration.TotalDays);
            }

            // ============================================
            // 42. حساب نسبة الامتلاء
            // ============================================
          

        // ============================================
        // 43. التحقق مما إذا كانت الرحلة متاحة للحجز
        // ============================================
        public bool IsAvailableForBooking()
        {
            return this.Status == "نشط" &&
                   this.AvailableSeats > 0 &&
                   this.StartDate > DateTime.Now;
        }

        // ============================================
        // 44. حساب متوسط الإيراد لكل حجز
        // ============================================
        public decimal GetAverageRevenuePerBooking()
        {
            if (this.BookingsCount <= 0)
                return 0;

            return Math.Round(this.TotalRevenue / this.BookingsCount, 2);
        }

        // ============================================
        // 45. جلب حالة الرحلة المفصلة
        // ============================================
        public string GetDetailedStatus()
        {
            if (this.Status == "ملغي")
                return "ملغاة";

            if (this.Status == "منتهي")
                return "منتهية";

            if (this.Status == "جاري")
                return "جارية حالياً";

            int daysUntilStart = GetDaysUntilStart();

            if (daysUntilStart <= 0)
                return "بدأت بالفعل";
            else if (daysUntilStart <= 7)
                return $"تبدأ خلال {daysUntilStart} أيام";
            else if (daysUntilStart <= 30)
                return $"مخطط لها (تبدأ خلال {daysUntilStart} أيام)";
            else
                return $"مستقبلية (تبدأ خلال {daysUntilStart} أيام)";
        }

        // ============================================
        // 46. إنشاء تقرير الرحلة
        // ============================================
        public string GenerateTripReport()
        {
            return $"تقرير الرحلة #{this.TripCode}\n" +
                   $"=============================\n" +
                   $"الاسم: {this.TripName}\n" +
                   $"الوجهة: {this.Destination}\n" +
                   $"الفترة: {this.StartDate:yyyy/MM/dd} إلى {this.EndDate:yyyy/MM/dd}\n" +
                   
                   $"عدد الحجوزات: {this.BookingsCount}\n" +
                   $"المقاعد المتاحة: {this.AvailableSeats}\n" +
                  
                   $"الإيرادات الإجمالية: {this.TotalRevenue:C}\n" +
                   $"متوسط الإيراد للحجز: {GetAverageRevenuePerBooking():C}\n\n" +
                   $"الحالة: {this.Status}\n" +
                   $"الحالة التفصيلية: {GetDetailedStatus()}\n" +
                   $"مدير الرحلة: {this.TripManagerName}";
        }

        // ============================================
        // 47. حساب التكلفة الإجمالية المتوقعة
        // ============================================
        //public decimal CalculateExpectedTotalRevenue()
        //{
        //    return this.MaxCapacity * this.BasePrice;
        //}

        // ============================================
        // 48. حساب الإيرادات المحتملة المتبقية
        // ============================================
        public decimal CalculatePotentialRemainingRevenue()
        {
            return this.AvailableSeats * this.BasePrice;
        }

        // ============================================
        // 49. التحقق من إمكانية إضافة حجز
        // ============================================
        public bool CanAddBooking(int numberOfGuests)
        {
            return IsAvailableForBooking() &&
                   numberOfGuests <= this.AvailableSeats;
        }

        // ============================================

       
        // 50. تحديث المقاعد المتاحة بعد الحجز
        // ============================================
        public void UpdateAvailableSeatsAfterBooking(int numberOfGuests)
        {
            if (numberOfGuests > 0 && numberOfGuests <= this.AvailableSeats)
            {
                this.AvailableSeats -= numberOfGuests;
                this.BookingsCount++;

                // إذا امتلأت الرحلة، تغيير الحالة إلى مكتمل
                if (this.AvailableSeats <= 0)
                {
                    this.Status = "مكتمل";
                }
            }
        }
    }
}
    

