using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClsLayerData;
namespace ClsTourismDatabussnis
{
    public class ClsActiviteBussniss
    {

        //        public enum EnMode { AddNew = 0, Update = 1 };

        //        public enum enActivityCategory
        //        {
        //            WaterSports = 1,
        //            Desert = 2,
        //            Cultural = 3,
        //            Entertainment = 4,
        //            Adventure = 5,
        //            Relaxation = 6
        //        };

        //        public enum enActivityStatus { Active = 1, Inactive = 2 };

        //        public EnMode Mode = EnMode.AddNew;

        //        public int ActivityID { get; set; }
        //        public string ActivityName { get; set; }
        //        public string Description { get; set; }
        //        public decimal DurationHours { get; set; }
        //        public decimal PricePerPerson { get; set; }
        //        public int CategoryID { get; set; }
        //        public ClsActivityCategory CategoryInfo { get; set; }
        //        public int? SupplierID { get; set; }
        //        public ClsSuppliers SupplierInfo { get; set; }
        //        public enActivityStatus ActivityStatus { get; set; }
        //        public DateTime CreatedDate { get; set; }
        //        public DateTime? ModifiedDate { get; set; }
        //        public int CreatedByUserID { get; set; }
        //        public ClsUsers CreatedByUserInfo { get; set; }

        //        // Computed Properties
        //        public string StatusText
        //        {
        //            get
        //            {
        //                switch (ActivityStatus)
        //                {
        //                    case enActivityStatus.Active:
        //                        return "نشط";
        //                    case enActivityStatus.Inactive:
        //                        return "غير نشط";
        //                    default:
        //                        return "غير معروف";
        //                }
        //            }
        //        }

        //        public string CategoryName
        //        {
        //            get
        //            {
        //                return CategoryInfo?.CategoryName ?? GetCategoryName(CategoryID);
        //            }
        //        }

        //        public decimal PriceWithVAT => PricePerPerson * 1.14m; // 14% VAT
        //        public decimal TotalForGroup(int numberOfPeople) => PricePerPerson * numberOfPeople;

        //        public bool IsActive => ActivityStatus == enActivityStatus.Active;
        //        public bool IsLongActivity => DurationHours > 3;
        //        public bool IsExpensive => PricePerPerson > 1000;
        //        public bool HasSupplier => SupplierID.HasValue;

        //        // Constructor for Add New Mode
        //        public ClsActiviteBussniss()
        //        {
        //            this.ActivityID = -1;
        //            this.ActivityName = "";
        //            this.Description = "";
        //            this.DurationHours = 1;
        //            this.PricePerPerson = 0;
        //            this.CategoryID = -1;
        //            this.SupplierID = null;
        //            this.ActivityStatus = enActivityStatus.Active;
        //            this.CreatedDate = DateTime.Now;
        //            this.ModifiedDate = null;
        //            this.CreatedByUserID = -1;

        //            Mode = EnMode.AddNew;
        //        }

        //        // Constructor for Update Mode
        //        public ClsActiviteBussniss(int activityID, string activityName, string description,
        //                            decimal durationHours, decimal pricePerPerson, int categoryID,
        //                            int? supplierID, enActivityStatus activityStatus,
        //                            DateTime createdDate, DateTime? modifiedDate, int createdByUserID)
        //        {
        //            this.ActivityID = activityID;
        //            this.ActivityName = activityName;
        //            this.Description = description;
        //            this.DurationHours = durationHours;
        //            this.PricePerPerson = pricePerPerson;
        //            this.CategoryID = categoryID;
        //            this.SupplierID = supplierID;
        //            this.ActivityStatus = activityStatus;
        //            this.CreatedDate = createdDate;
        //            this.ModifiedDate = modifiedDate;
        //            this.CreatedByUserID = createdByUserID;

        //// Load related objects
        //        this.CategoryInfo = ClsActivityCategory.Find(categoryID);
        //            if (supplierID.HasValue)
        //                this.SupplierInfo = ClsSuppliers.Find(supplierID.Value);
        //            this.CreatedByUserInfo = ClsUsers.Find(createdByUserID);

        //            Mode = EnMode.Update;
        //        }

        //        // Business Methods
        //        public bool Activate()
        //        {
        //            return ClsActivityData.UpdateActivityStatus(ActivityID, true);
        //        }

        //        public bool Deactivate()
        //        {
        //            return ClsActivityData.UpdateActivityStatus(ActivityID, false);
        //        }

        //        public bool UpdatePrice(decimal newPrice)
        //        {
        //            this.PricePerPerson = newPrice;
        //            return Save();
        //        }

        //        public bool UpdateDuration(decimal newDuration)
        //        {
        //            this.DurationHours = newDuration;
        //            return Save();
        //        }

        //        // Private Data Access Methods
        //        private bool _AddNewActivity()
        //        {
        //            this.ActivityID = ClsActivityData.AddNewActivity(
        //              this.ActivityName,
        //              this.Description,
        //              this.DurationHours,
        //              this.PricePerPerson,
        //              GetCategoryString(this.CategoryID),
        //               this.SupplierID,
        //               this.ActivityStatus == enActivityStatus.Active
        //            );

        //            return (this.ActivityID != -1);
        //        }

        //        private bool _UpdateActivity()
        //        {
        //            return ClsActivityData.UpdateActivity(
        //                 this.ActivityID,
        //                 this.ActivityName,
        //                this.Description,
        //                 this.DurationHours,
        //                this.PricePerPerson,
        //                 GetCategoryString(this.CategoryID),
        //                this.SupplierID,
        //                this.ActivityStatus == enActivityStatus.Active
        //            );
        //        }

        //        // Static Methods
        //        public static ClsActiviteBussniss Find(int activityID)
        //        {
        //            string activityName = "", description = "", category = "";
        //            decimal durationHours = 0, pricePerPerson = 0;
        //            int? supplierID = null;
        //            bool isActive = false;
        //            DateTime createdDate;

        //            bool isFound = ClsActivityData.GetActivityInfoByID(
        //                activityID,
        //                ref activityName, ref description, ref durationHours,
        //                ref pricePerPerson, ref category, ref supplierID,
        //                ref isActive, ref createdDate
        //            );

        //            if (isFound)
        //            {
        //                enActivityStatus status = isActive ? enActivityStatus.Active : enActivityStatus.Inactive;
        //                int categoryID = GetCategoryID(category);

        //                return new ClsActiviteBussniss(
        //                    activityID,
        //                    activityName,
        //                    description,
        //                     durationHours,
        //                    pricePerPerson,
        //                     categoryID,
        //                   supplierID,
        //                    status,
        //                     createdDate,
        //                    modifiedDate: null,
        //                    createdByUserID: 1 // يجب استبدالها بـ UserID الحقيقي
        //                );
        //            }
        //            else
        //                return null;
        //        }

        //        public bool Save()
        //        {
        //            switch (Mode)
        //            {
        //                case EnMode.AddNew:
        //                    if (_AddNewActivity())
        //                    {
        //                        Mode = EnMode.Update;
        //                        return true;
        //                    }
        //                    else
        //                    {
        //                        return false;
        //                    }


        //        case EnMode.Update:
        //                    return _UpdateActivity();
        //            }

        //            return false;
        //        }

        //        public bool Delete()
        //        {
        //            return ClsActivityData.DeleteActivity(this.ActivityID);
        //        }

        //        public static bool IsActivityExists(int activityID)
        //        {
        //            return ClsActivityData.GetActivitiesCount() > 0;
        //        }

        //        public static bool IsActivityNameExists(string activityName, int excludeID = 0)
        //        {
        //            var activities = GetAllActivities();
        //            return activities.Any(a =>
        //                a.ActivityName.Equals(activityName, StringComparison.OrdinalIgnoreCase)
        //                && a.ActivityID != excludeID);
        //        }

        //        public static List<ClsActiviteBussniss> GetAllActivities(bool activeOnly = true)
        //        {
        //            List<ClsActiviteBussniss> activitiesList = new List<ClsActiviteBussniss>();

        //            var dt = ClsActiviteBussniss.GetAllActivities();

        //            foreach (System.Data.DataRow row in dt)
        //            {
        //                int activityID = Convert.ToInt32(row["id"]);
        //                string activityName = row["activity_name"].ToString();
        //                string description = row["description"]?.ToString() ?? "";
        //                decimal durationHours = Convert.ToDecimal(row["duration_hours"]);
        //                decimal pricePerPerson = Convert.ToDecimal(row["price_per_person"]);
        //                string category = row["category"].ToString();
        //                bool isActive = Convert.ToBoolean(row["is_active"]);
        //                DateTime createdDate = Convert.ToDateTime(row["created_date"]);

        //                int? supplierID = null;
        //                if (row["supplier_id"] != DBNull.Value)
        //                    supplierID = Convert.ToInt32(row["supplier_id"]);

        //                DateTime? modifiedDate = null;
        //                if (row["modified_date"] != DBNull.Value)
        //                    modifiedDate = Convert.ToDateTime(row["modified_date"]);

        //                enActivityStatus status = isActive ? enActivityStatus.Active : enActivityStatus.Inactive;
        //                int categoryID = GetCategoryID(category);

        //                var activity = new ClsActivities(
        //                    activityID: activityID,
        //                    activityName: activityName,
        //                    description: description,
        //                    durationHours: durationHours,
        //                    pricePerPerson: pricePerPerson,
        //                    categoryID: categoryID,
        //                    supplierID: supplierID,
        //                    activityStatus: status,
        //                    createdDate: createdDate,
        //                    modifiedDate: modifiedDate,
        //                    createdByUserID: 1 // يجب استبدالها بـ UserID الحقيقي
        //                );

        //                if (!activeOnly || activity.IsActive)
        //                    activitiesList.Add(activity);
        //            }

        //            return activitiesList;
        //        }

        //        public static List<ClsActivities> SearchActivities(string searchTerm = null,
        //            string category = null, decimal? minPrice = null,
        //            decimal? maxPrice = null, bool? isActive = true)
        //        {
        //            List<ClsActivities> activitiesList = new List<ClsActivities>();

        //            var dt = DataAccessLayer.ClsActivitiesData.SearchActivities(
        //                searchTerm, category, minPrice, maxPrice, isActive);

        //            foreach (System.Data.DataRow row in dt.Rows)
        //            {
        //                int activityID = Convert.ToInt32(row["id"]);
        //                string activityName = row["activity_name"].ToString();
        //                string description = row["description"]?.ToString() ?? "";
        //                decimal durationHours = Convert.ToDecimal(row["duration_hours"]);

        //                decimal pricePerPerson = Convert.ToDecimal(row["price_per_person"]);
        //                string categoryStr = row["category"].ToString();
        //                bool isActiveBool = Convert.ToBoolean(row["is_active"]);
        //                DateTime createdDate = Convert.ToDateTime(row["created_date"]);

        //                int? supplierID = null;
        //                if (row["supplier_id"] != DBNull.Value)
        //                    supplierID = Convert.ToInt32(row["supplier_id"]);

        //                enActivityStatus status = isActiveBool ? enActivityStatus.Active : enActivityStatus.Inactive;
        //                int categoryID = GetCategoryID(categoryStr);

        //                var activity = new ClsActiviteBussniss(
        //                    activityID: activityID,
        //                    activityName: activityName,
        //                    description: description,
        //                    durationHours: durationHours,
        //                    pricePerPerson: pricePerPerson,
        //                    categoryID: categoryID,
        //                    supplierID: supplierID,
        //                    activityStatus: status,
        //                    createdDate: createdDate,
        //                    modifiedDate: null,
        //                    createdByUserID: 1
        //                );

        //                activitiesList.Add(activity);
        //            }

        //            return activitiesList;
        //        }

        //        public static List<ClsActiviteBussniss> GetActivitiesByCategory(string category)
        //        {
        //            var dt = ClsActivityData.GetActivitiesByCategory(category);
        //            List<ClsActiviteBussniss> activitiesList = new List<ClsActiviteBussniss>();

        //            foreach (System.Data.DataRow row in dt.Rows)
        //            {
        //                int activityID = Convert.ToInt32(row["id"]);
        //                var activity = Find(activityID);
        //                if (activity != null)
        //                    activitiesList.Add(activity);
        //            }

        //            return activitiesList;
        //        }

        //        public static int GetActivitiesCount(bool? isActive = null)
        //        {
        //            return ClsActivityData.GetActivitiesCount(isActive);
        //        }

        //        // Helper Methods
        //        private static string GetCategoryString(int categoryID)
        //        {
        //            return ((enActivityCategory)categoryID).ToString();
        //        }

        //        private static int GetCategoryID(string categoryName)
        //        {
        //            enActivityCategory category;
        //            if (Enum.TryParse(categoryName, out category))
        //                return (int)category;
        //            return (int)enActivityCategory.WaterSports; // Default
        //        }

        //        private string GetCategoryName(int categoryID)
        //        {
        //            return ((enActivityCategory)categoryID).ToString();
        //        }

        //        // Statistics and Reports
        //        public static Dictionary<string, object> GetActivityStatistics()
        //        {
        //            var stats = new Dictionary<string, object>();
        //            var activities = GetAllActivities(false);

        //            stats["TotalActivities"] = activities.Count;
        //            stats["ActiveActivities"] = activities.Count(a => a.IsActive);
        //            stats["InactiveActivities"] = activities.Count(a => !a.IsActive);

        //            // By Category
        //            var categoryStats = new Dictionary<string, int>();
        //            foreach (var activity in activities)
        //            {
        //                string category = activity.CategoryName;
        //                if (categoryStats.ContainsKey(category))
        //                    categoryStats[category]++;
        //                else
        //                    categoryStats[category] = 1;
        //            }
        //            stats["ActivitiesByCategory"] = categoryStats;

        //            // Average Price
        //            decimal totalPrice = 0;
        //            int count = 0;
        //            foreach (var activity in activities.Where(a => a.IsActive))


        //{
        //                totalPrice += activity.PricePerPerson;
        //                count++;
        //            }
        //            stats["AveragePrice"] = count > 0 ? totalPrice / count : 0;

        //            // Most and Least Expensive
        //            var activeActivities = activities.Where(a => a.IsActive).ToList();
        //            if (activeActivities.Count > 0)
        //            {
        //                var mostExpensive = activeActivities.OrderByDescending(a => a.PricePerPerson).First();
        //                var leastExpensive = activeActivities.OrderBy(a => a.PricePerPerson).First();

        //                stats["MostExpensiveActivity"] = mostExpensive.ActivityName;
        //                stats["MostExpensivePrice"] = mostExpensive.PricePerPerson;
        //                stats["LeastExpensiveActivity"] = leastExpensive.ActivityName;
        //                stats["LeastExpensivePrice"] = leastExpensive.PricePerPerson;
        //            }

        //            return stats;
        //        }

        //        public decimal CalculateTotalForGroup(int numberOfPeople, decimal discountPercentage = 0)
        //        {
        //            decimal baseCost = this.PricePerPerson * numberOfPeople;
        //            decimal discountAmount = baseCost * (discountPercentage / 100);
        //            return baseCost - discountAmount;
        //        }
        //    }



    }

}
    
    


