using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static ClsTourismDatabussnis.ClsBookingBusines;

namespace ClsTourismDatabussnis
{
    public class ClsVehiclesBussnuss
    {
        public enum EnMode { AddNew = 0, Update = 1 };
        public EnMode Mode = EnMode.AddNew;

        // ============================================
        // خصائص الفئة
        // ============================================
        public int VehicleID { get; set; }
        
            public string PlateNumber { get; set; }
            public string VehicleType { get; set; }
            public int Capacity { get; set; }
            public string DriverName { get; set; }
            public string DriverPhone { get; set; }
            public int StatusID { get; set; }
         public int ModelID { get; set; }
        public DateTime CreatedDate { get; set; }
            public bool IsActive { get; set; }
        public string brandName { get; set; }

            // ============================================
            // المنشئات
            // ============================================
            public ClsVehiclesBussnuss()
            {
                VehicleID = -1;
        
                PlateNumber = "";
                VehicleType = "سيارة";
                Capacity = 4;
                DriverName = "";
                DriverPhone = "";
                StatusID =1;
                ModelID = 1;

                 CreatedDate = DateTime.Now;
                IsActive = true;
                brandName = "";
            
                Mode = EnMode.AddNew;
        }

            public ClsVehiclesBussnuss(int vehicleID)
            {
                this.VehicleID = vehicleID;
                LoadVehicleInfo();
            }

        public ClsVehiclesBussnuss(int vehicleID, string plateNumber, string vehicleType, int capacity,
                             string driverName, string driverPhone, int statusID, DateTime createdDate,
                             bool isActive, string brandName, int modelID)
        {
            this.VehicleID = vehicleID;
            this.PlateNumber = plateNumber;
            this.VehicleType = vehicleType;
            this.Capacity = capacity;
            this.DriverName = driverName;
            this.DriverPhone = driverPhone;
            this.StatusID = statusID;
            this.CreatedDate = createdDate;
            this.IsActive = isActive;
            this.brandName = brandName;
            this.ModelID = modelID;
        }


        // ============================================
        // 1. إضافة مركبة جديدة
        // ============================================
        public bool AddNewVehicle()
            {
           

            //call DataAccess Layer 

            this.VehicleID = ClsVehiclesData.AddNewVehicle(
                this.PlateNumber, this.VehicleType, this.Capacity,
                this.DriverName, this.DriverPhone,
                this.StatusID, this.ModelID, this.CreatedDate, this.IsActive);

            return (this.VehicleID != -1);
        }



        public static ClsVehiclesBussnuss Find(int VehicleID)
        {
            // 1. تعريف المتغيرات المحلية بقيم افتراضية (مثل الصورة التي أرفقتها)
            string plateNumber = "", vehicleType = "", driverName = "", driverPhone = "", brandName = "";
            int capacity = 0, statusID = -1, modelID = -1;
            DateTime createdDate = DateTime.Now;
            bool isActive = false;

            // 2. استدعاء طبقة البيانات (DataAccess) باستخدام ref للمتغيرات المحلية
            bool isFound = ClsVehiclesData.GetVehicleInfoByID(
                VehicleID,
                ref plateNumber,
                ref vehicleType,
                ref capacity,
                ref driverName,
                ref driverPhone,
                ref statusID,
                ref modelID,
                ref createdDate,
                ref isActive,
                ref brandName
            );

            if (isFound)
            {
                // 3. إرجاع كائن جديد من الكلاس محملاً بالبيانات التي تم العثور عليها
                return new ClsVehiclesBussnuss(
                    VehicleID,
                    plateNumber,
                    vehicleType,
                    capacity,
                    driverName,
                    driverPhone,
                    statusID,
                    createdDate,
                    isActive,
                    brandName,
                    modelID
                );
            }
            else
            {
                // إذا لم يتم العثور على المركبة
                return null;
            }
        }
        // ============================================
        // 2. جلب معلومات المركبة
        // ============================================

        public bool GetVehicleInfoByID(int vehicleID)
            {
                try
                {
                    return LoadVehicleInfo(vehicleID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في جلب معلومات المركبة: {ex.Message}");
                }
            }

            // ============================================
            // 3. تحديث بيانات المركبة
            // ============================================
            public bool UpdateVehicle()
            {
                try
                {
                    // التحقق من صحة البيانات
                   // ValidateVehicleData();

                    // التأكد من وجود المركبة
                    if (!ClsVehiclesData.IsVehicleExist(this.VehicleID))
                    {
                        throw new Exception("المركبة غير موجودة");
                    }

                    // التحقق من عدم تكرار رقم اللوحة مع مركبة أخرى
                    if (IsPlateNumberExist(this.PlateNumber, this.VehicleID))
                    {
                        throw new Exception("رقم اللوحة مسجل لمركبة أخرى");
                    }

                   

                    return ClsVehiclesData.UpdateVehicle(
                        this.VehicleID,

                 this.PlateNumber,
                 this.VehicleType ,
                 this.Capacity ,
                 this.DriverName ,
                 this.DriverPhone ,
                 this.StatusID ,
                 this.ModelID ,
                 this.CreatedDate ,
                 this.IsActive ,
                 this.brandName 

                        );
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث بيانات المركبة: {ex.Message}");
                }
            }

            // ============================================
            // 4. تحديث حالة المركبة فقط
            // ============================================
            public bool UpdateVehicleStatus(string status)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(status))
                        throw new Exception("حالة المركبة مطلوبة");

                    this.StatusID = StatusID;
                    return ClsVehiclesData.UpdateVehicleStatus(this.VehicleID, status);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث حالة المركبة: {ex.Message}");
                }
            }

            // ============================================
            // 5. تحديث حالة نشاط المركبة
            // ============================================
            public bool UpdateVehicleActivity(bool isActive)
            {
                try
                {
                    this.IsActive = isActive;
                    return ClsVehiclesData.UpdateVehicleActivity(this.VehicleID, isActive);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في تحديث حالة نشاط المركبة: {ex.Message}");
                }
            }

            // ============================================
            // 6. حذف مركبة
            // ============================================
            public static bool DeleteVehicle(int vehicleID)
            {
                try
                {
                    return ClsVehiclesData.DeleteVehicle(vehicleID);
                }
                catch (Exception ex)
                {
                    throw new Exception($"فشل في حذف المركبة: {ex.Message}");
                }
            }

            // ============================================
            // 7. التحقق من وجود مركبة
            // ============================================
            public static bool IsVehicleExist(int vehicleID)
            {
                return ClsVehiclesData.IsVehicleExist(vehicleID);
            }

           
            // ============================================
            // 8. البحث عن مركبة برقم اللوحة
            // ============================================
            public static DataTable FindVehicleByPlateNumber(string plateNumber)
            {
                return ClsVehiclesData.FindVehicleByPlateNumber(plateNumber);
            }

            // ============================================
            // 9. البحث عن مركبة بنوع المركبة
            // ============================================
            public static DataTable FindVehicleByType(string vehicleType)
            {
                return ClsVehiclesData.FindVehicleByType(vehicleType);
            }

            // ============================================
            // 10. البحث عن مركبة بسائق
            // ============================================
            public static DataTable FindVehicleByDriverName(string driverName)
            {
                return ClsVehiclesData.FindVehicleByDriverName(driverName);
            }

            // ============================================
            // 11. جلب جميع المركبات
            // ============================================
            public static DataTable GetAllVehicles()
            {
                return ClsVehiclesData.GetAllVehicles();
            }

            // ============================================
            // 12. جلب المركبات المتاحة فقط
            // ============================================
            public static DataTable GetAvailableVehicles()
            {
                return ClsVehiclesData.GetAvailableVehicles();
            }

            // ============================================
            // 13. جلب عدد المركبات
            // ============================================
            public static int GetVehiclesCount()
            {
                return ClsVehiclesData.GetVehiclesCount();
            }

            // ============================================
            // 14. جلب عدد المركبات المتاحة
            // ============================================
            public static int GetAvailableVehiclesCount()
            {
                return ClsVehiclesData.GetAvailableVehiclesCount();
            }

            // ============================================
            // 15. جلب عدد المركبات حسب النوع
            // ============================================
            public static DataTable GetVehiclesCountByType()
            {
                return ClsVehiclesData.GetVehiclesCountByType();
            }

            // ============================================
            // 16. جلب عدد المركبات حسب الحالة
            // ============================================
            public static DataTable GetVehiclesCountByStatus()
            {
                return ClsVehiclesData.GetVehiclesCountByStatus();
            }

            // ============================================
            // 17. البحث المتقدم في المركبات
            // ============================================
            public static DataTable AdvancedVehicleSearch(
                string plateNumber = "",
                string vehicleType = "",
                string driverName = "",
                string status = "",
                bool? isActive = null,
                int? minCapacity = null,
                int? maxCapacity = null)
            {
                return ClsVehiclesData.AdvancedVehicleSearch(
                    plateNumber, vehicleType, driverName, status, isActive, minCapacity, maxCapacity);
            }

            // ============================================
            // 18. جلب آخر 10 مركبات تم إضافتها
            // ============================================
            public static DataTable GetLastAddedVehicles(int count = 10)
            {
                return ClsVehiclesData.GetLastAddedVehicles(count);
            }

            // ============================================
            // 19. جلب إحصائيات المركبات
            // ============================================
            public static DataTable GetVehicleStatistics()
            {
                return ClsVehiclesData.GetVehicleStatistics();
            }

           
            // ============================================
            // 20. جلب المركبات حسب السعة
            // ============================================
            public static DataTable GetVehiclesByCapacity(int minCapacity, int maxCapacity)
            {
                return ClsVehiclesData.GetVehiclesByCapacity(minCapacity, maxCapacity);
            }

            // ============================================
            // 21. جلب المركبات التي ليس لها سائق
            // ============================================
            public static DataTable GetVehiclesWithoutDriver()
            {
                return ClsVehiclesData.GetVehiclesWithoutDriver();
            }

            // ============================================
            // 22. جلب أنواع المركبات المميزة
            // ============================================
            public static DataTable GetDistinctVehicleTypes()
            {
                return ClsVehiclesData.GetDistinctVehicleTypes();
            }

            // ============================================
            // 23. جلب حالات المركبات المميزة
            // ============================================
            public static DataTable GetDistinctVehicleStatuses()
            {
                return ClsVehiclesData.GetDistinctVehicleStatuses();
            }

        // ============================================
        // 24. تحميل معلومات المركبة
        // ============================================
        private bool LoadVehicleInfo(int vehicleID = -1)
        {
            if (vehicleID == -1 && this.VehicleID == -1)
                return false;

            int idToLoad = vehicleID != -1 ? vehicleID : this.VehicleID;

            // 1. تعريف متغيرات محلية (Local Variables) لكل القيم التي ستعود بـ ref
            int statusID = -1;
            int modelID = -1; // قم بتعريف متغير محلي للموديل هنا
            string plateNumber = "", vehicleType = "", driverName = "", driverPhone = "", brandName = "";
            DateTime createdDate = DateTime.Now;
            int capacity = 0;
            bool isActive = true;

            // 2. تمرير المتغيرات المحلية للدالة (بدلاً من تمرير Properties الكلاس)
            bool isFound = ClsVehiclesData.GetVehicleInfoByID(
                idToLoad,
                ref plateNumber,
                ref vehicleType,
                ref capacity,
                ref driverName,
                ref driverPhone,
                ref statusID,
                ref modelID,      // نمرر المتغير المحلي الصغير modelID وليس الخاصية الكبيرة
                ref createdDate,
                ref isActive,
                ref brandName);

            if (isFound)
            {
                // 3. بعد نجاح العملية، ننقل القيم من المتغيرات المحلية إلى خصائص الكلاس (this)
                this.VehicleID = idToLoad;
                this.PlateNumber = plateNumber;
                this.VehicleType = vehicleType;
                this.Capacity = capacity;
                this.DriverName = driverName;
                this.DriverPhone = driverPhone;
                this.StatusID = statusID;
                this.ModelID = modelID;      // تخزين القيمة النهائية في خاصية الكلاس
                this.CreatedDate = createdDate;
                this.IsActive = isActive;
                this.brandName = brandName; // لا تنسى تحديث اسم البراند أيضاً
            }

            return isFound;
        }

        // ============================================
        // 26. التحقق من وجود رقم اللوحة
        // ============================================
        private bool IsPlateNumberExist(string plateNumber, int excludeVehicleID = -1)
        {
            return ClsVehiclesData.IsPlateNumberExist(plateNumber, excludeVehicleID);
        }

        // ============================================
        // 27. التحقق من وجود رقم المركبة الفريد
        // ============================================
        private bool IsVehicleUniqueIDExist(string vehicleUniqueID, int excludeVehicleID = -1)
        {
            return ClsVehiclesData.IsVehicleUniqueIDExist(vehicleUniqueID, excludeVehicleID);
        }

        // ============================================
        // 28. توليد رقم مركبة فريد تلقائي
        // ============================================
        private string GenerateVehicleID()
        {
            string prefix = "VHL";
            string year = DateTime.Now.Year.ToString().Substring(2);
            string month = DateTime.Now.Month.ToString("D2");

            return $"{prefix}{year}{month}001";
        }

        // ============================================
        // 29. جلب أنواع المركبات
        // ============================================
        public static DataTable GetVehicleTypes()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("TypeID", typeof(string));
            dt.Columns.Add("TypeName", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("DefaultCapacity", typeof(int));

            dt.Rows.Add("سيارة", "سيارة صغيرة", "سيارة ركاب صغيرة", 4);
            dt.Rows.Add("سيدان", "سيارة سيدان", "سيارة ركاب عائلية", 5);
            dt.Rows.Add("دفع رباعي", "سيارة دفع رباعي", "سيارة رباعية الدفع", 7);
            dt.Rows.Add("ميني باص", "ميني باص", "باص صغير", 12);
            dt.Rows.Add("باص", "باص كبير", "باص نقل ركاب", 30);
            dt.Rows.Add("ليموزين", "ليموزين", "سيارة فاخرة", 6);
            dt.Rows.Add("فان", "فان نقل", "سيارة نقل بضائع", 3);
            dt.Rows.Add("دراجة", "دراجة نارية", "دراجة نارية", 2);
            dt.Rows.Add("تكتك", "تكتك/توك توك", "مركبة ثلاثية العجلات", 3);
            dt.Rows.Add("أخرى", "أنواع أخرى", "مركبات متنوعة", 4);

            return dt;
        }

        // ============================================
        // 30. جلب حالات المركبات
        // ============================================
        public static DataTable GetVehicleStatuses()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("StatusID", typeof(string));
            dt.Columns.Add("StatusName", typeof(string));
            dt.Columns.Add("Description", typeof(string));

            dt.Rows.Add("متاح", "متاح", "المركبة متاحة للحجز");
            dt.Rows.Add("مشغول", "مشغول", "المركبة قيد الاستخدام");
            dt.Rows.Add("صيانة", "تحت الصيانة", "المركبة في الصيانة");
            dt.Rows.Add("غير نشط", "غير نشط", "المركبة غير نشطة مؤقتاً");
            dt.Rows.Add("محجوز", "محجوز", "المركبة محجوزة مسبقاً");
            dt.Rows.Add("تالف", "تالف/معطل", "المركبة معطلة أو تالفة");
            dt.Rows.Add("مباع", "مباع/مسحوب", "المركبة مباعة أو مسحوبة");

            return dt;
        }

        // ============================================
        // 31. جلب معلومات المركبة كسلسلة نصية
        // ============================================
        public override string ToString()
        {
            string activity = this.IsActive ? "نشطة" : "غير نشطة";
            return $"{this.PlateNumber} - {this.VehicleType} - {this.StatusID} - {activity}";
        }

        // ============================================


        // 32. جلب ملخص المركبة
        // ============================================
        public string GetVehicleSummary()
        {
            return 
                   $"رقم اللوحة: {this.PlateNumber}\n" +
                   $"النوع: {this.VehicleType}\n" +
                   $"السعة: {this.Capacity} شخص\n" +
                   $"السائق: {this.DriverName}\n" +
                   $"هاتف السائق: {this.DriverPhone}\n" +
                   $"الحالة: {this.StatusID}\n" +
                   $"النشاط: {(this.IsActive ? "نشطة" : "غير نشطة")}\n" +
                   $"تاريخ الإضافة: {this.CreatedDate:yyyy/MM/dd}";
        }

        // ============================================
        // 33. إنشاء بطاقة المركبة
        // ============================================
        public string GenerateVehicleCard()
        {
            return $"========================================\n" +
                   $"           بطاقة المركبة\n" +
                   $"========================================\n" +
                   $"رقم التسجيل: {this.VehicleID}\n" +
                 
                   $"رقم اللوحة: {this.PlateNumber}\n" +
                   $"النوع: {this.VehicleType}\n" +
                   $"السعة: {this.Capacity} شخص\n" +
                   $"السائق: {this.DriverName}\n" +
                   $"هاتف السائق: {this.DriverPhone}\n" +
                   $"الحالة: {this.StatusID}\n" +
                   $"النشاط: {(this.IsActive ? "نشطة" : "غير نشطة")}\n" +
                   $"تاريخ الإضافة: {this.CreatedDate:yyyy/MM/dd}\n" +
                   $"========================================";
        }

        // ============================================
        // 34. نسخ بيانات المركبة
      //  // ============================================
      //  public ClsVehiclesBussnuss Clone()
      //  {
      //      return new ClsVehiclesBussnuss(
      //   this.VehicleID,
   
      // this.PlateNumber,
      // this.VehicleType,
      // this.Capacity,
      // this.DriverName,
      // this.DriverPhone,
      //this.StatusID,
      // this.CreatedDate,
      // this.IsActive,
      //this.brandName );
      //  }


        // ============================================
        // 36. التحقق مما إذا كانت المركبة متاحة
        // ============================================
        public bool IsAvailable()
        {
            return this.StatusID.ToString() == "متاح" && this.IsActive;
        }

        // ============================================
        // 37. التحقق مما إذا كانت المركبة مشغولة
        // ============================================
        public bool IsBusy()
        {
            return this.StatusID.ToString() == "مشغول" || this.StatusID.ToString() == "محجوز";
        }

        // ============================================
        // 38. التحقق مما إذا كانت المركبة تحت الصيانة
        // ============================================
        public bool IsUnderMaintenance()
        {
            return this.StatusID.ToString() == "صيانة";
        }

        // ============================================
        // 39. جلب معلومات السائق
        // ============================================
        public string GetDriverInfo()
        {
            if (string.IsNullOrWhiteSpace(this.DriverName))
                return "لا يوجد سائق مخصص";

            return $"السائق: {this.DriverName}\n" +
                   $"هاتف السائق: {this.DriverPhone}";
        }


        // ============================================
        // 40. جلب حالة المركبة المفصلة
        // ============================================
        public string GetDetailedStatus()
        {
            if (!this.IsActive)
                return "غير نشطة";

            switch (this.StatusID.ToString())
            {
                case "متاح":
                    return "متاحة وجاهزة للاستخدام";
                case "مشغول":
                    return "قيد الاستخدام حالياً";
                case "صيانة":
                    return "تحت الصيانة";
                case "محجوز":
                    return "محجوزة مسبقاً";
                case "تالف":
                    return "معطلة أو تالفة";
                case "مباع":
                    return "مباعة/مسحوبة";
                default:
                    return this.StatusID.ToString();
            }
        }

        // ============================================
        // 41. إنشاء تقرير المركبة
        // ============================================
        public string GenerateVehicleReport()
        {
            return 
                   $"=============================\n" +
                   $"معلومات أساسية:\n" +
                   $"{GetVehicleSummary()}\n\n" +
                   $"معلومات السائق:\n" +
                   $"{GetDriverInfo()}\n\n" +
                   $"حالة المركبة:\n" +
                   $"الحالة التفصيلية: {GetDetailedStatus()}\n" +
                   $"متاحة للحجز: {(IsAvailable() ? "نعم" : "لا")}\n" +
                   $"تحت الصيانة: {(IsUnderMaintenance() ? "نعم" : "لا")}\n" +
                   $"مشغولة حالياً: {(IsBusy() ? "نعم" : "لا")}";
        }

        // ============================================
        // 42. حساب مناسبة المركبة لعدد معين من الأشخاص
        // ============================================
        public bool IsSuitableForGroup(int groupSize)
        {
            return this.IsAvailable() && groupSize <= this.Capacity;
        }

        // ============================================
        // 43. جلب تقييم كفاءة المركبة
        // ============================================
        public string GetEfficiencyRating()
        {
            if (!this.IsActive)
                return "غير نشطة";

            if (this.Capacity >= 20)
                return "عالية السعة - مناسبة للمجموعات الكبيرة";
            else if (this.Capacity >= 10)
                return "متوسطة السعة - مناسبة للمجموعات المتوسطة";
            else if (this.Capacity >= 5)
                return "صغيرة - مناسبة للعائلات الصغيرة";
            else
                return "صغيرة جداً - مناسبة للأفراد";
        }

        // ============================================
        // 44. تغيير سائق المركبة
        // ============================================
        public bool ChangeDriver(string newDriverName, string newDriverPhone)
        {
            try
            {
                this.DriverName = newDriverName;
                this.DriverPhone = newDriverPhone;

                return ClsVehiclesData.UpdateVehicle(


             
                    this.VehicleID,
                   
                    this.PlateNumber,
                    this.VehicleType,
                    this.Capacity,
                    this.DriverName,
                    this.DriverPhone,
                    this.StatusID,
                    this.ModelID,
                    this.CreatedDate,
                    this.IsActive,
                    this.brandName
                    );
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في تغيير سائق المركبة: {ex.Message}");
            }
        }

        // ============================================
        // 45. تحديث سعة المركبة
        // ============================================
        public bool UpdateCapacity(int newCapacity)


        {
            try
            {
                if (newCapacity <= 0)
                    throw new Exception("السعة يجب أن تكون أكبر من صفر");

                this.Capacity = newCapacity;

                return ClsVehiclesData.UpdateVehicle(
                    this.VehicleID,

                    this.PlateNumber,
                    this.VehicleType,
                    this.Capacity,
                    this.DriverName,
                    this.DriverPhone,
                    this.StatusID,
                    this.ModelID,
                    this.CreatedDate,
                    this.IsActive,
                    this.brandName
                   );
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في تحديث سعة المركبة: {ex.Message}");
            }
        }

        // ============================================
        // 46. حجز المركبة
        // ============================================
        public bool BookVehicle()
        {
            try
            {
                if (!this.IsAvailable())
                    throw new Exception("المركبة غير متاحة للحجز");

               // this.StatusID.ToString() = "محجوز";
                return ClsVehiclesData.UpdateVehicleStatus(this.VehicleID, "محجوز");
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في حجز المركبة: {ex.Message}");
            }
        }

     

        // ============================================
        // 48. وضع المركبة في الصيانة
        // ============================================
        public bool PutInMaintenance()
        {
            try
            {
                //this.StatusID.ToString() = "صيانة";
                return ClsVehiclesData.UpdateVehicleStatus(this.VehicleID, "صيانة");
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في وضع المركبة في الصيانة: {ex.Message}");
            }
        }

        // ============================================
        // 49. إخراج المركبة من الصيانة
        // ============================================
        public bool TakeOutOfMaintenance()
        {
            try
            {
                if (this.StatusID.ToString() != "صيانة")
                    throw new Exception("المركبة ليست في الصيانة");

              //  this.StatusID.ToString().t = "متاح";
                return ClsVehiclesData.UpdateVehicleStatus(this.VehicleID, "متاح");
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل في إخراج المركبة من الصيانة: {ex.Message}");
            }
        }

        // ============================================
        // 50. جمل جميع المعلومات في تقرير مفصل
        // ============================================
        public string GetComprehensiveReport()
    {
        return $"تقرير شامل للمركبة\n" +
               $"=====================\n" +
               $"البيانات الأساسية:\n" +
               $"-----------------\n" +
               $"{GetVehicleSummary()}\n\n" +


$"معلومات التشغيل:\n" +
               $"----------------\n" +
               $"الحالة التفصيلية: {GetDetailedStatus()}\n" +
               $"تقييم الكفاءة: {GetEfficiencyRating()}\n" +
               $"متاحة: {(IsAvailable() ? "نعم ✓" : "لا ✗")}\n" +
               $"مشغولة: {(IsBusy() ? "نعم ✗" : "لا ✓")}\n" +
               $"تحت الصيانة: {(IsUnderMaintenance() ? "نعم ⚠" : "لا ✓")}\n\n" +
               $"معلومات السائق:\n" +
               $"----------------\n" +
               $"{GetDriverInfo()}\n\n" +
               $"التحليلات:\n" +
               $"-----------\n" +
               $"مناسبة لمجموعة 5 أشخاص: {(IsSuitableForGroup(5) ? "نعم ✓" : "لا ✗")}\n" +
               $"مناسبة لمجموعة 10 أشخاص: {(IsSuitableForGroup(10) ? "نعم ✓" : "لا ✗")}\n" +
               $"مناسبة لمجموعة 15 أشخاص: {(IsSuitableForGroup(15) ? "نعم ✓" : "لا ✗")}";
    }


        public bool Save()
        {
            switch (Mode)
            {
                case EnMode.AddNew:
                    if (AddNewVehicle())
                    {
                        Mode = EnMode.Update;
                        return true;
                    }
                    return false;

                case EnMode.Update:
                    return UpdateVehicle();
            }
            return false;
        }
    }
}

