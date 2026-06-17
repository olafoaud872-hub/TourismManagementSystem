using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsActivityData
    {
        //    public int Id { get; set; }
            //    public string ActivityName { get; set; }
            //    public string Description { get; set; }
            //    public decimal DurationHours { get; set; }
            //    public decimal PricePerPerson { get; set; }
            //    public string Category { get; set; }
            //    public int? SupplierId { get; set; }
            //    public bool IsActive { get; set; }
            //    public DateTime CreatedDate { get; set; }
            //    public DateTime? ModifiedDate { get; set; }

            //    // الحقول المحسوبة
            //    public string Status => IsActive ? "نشط" : "غير نشط";
            //    public string DurationText => $"{DurationHours} ساعة";
            //    public decimal PriceWithVAT => PricePerPerson * 1.14m; // +14% ضريبة
            //}

            // ============================================
            // 2. جلب معلومات النشاط
            // ============================================
            public static bool GetActivityInfoByID(int activity_id,
                ref string activity_name, ref string description, ref decimal duration_hours,
                ref decimal price_per_person, ref string category, ref int? supplier_id,
                ref bool is_active, ref DateTime created_date)
            {
                bool isFound = false;

                SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

                string query = "SELECT * FROM Activities WHERE id = @id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@activity_id", activity_id);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;

                        activity_name = (string)reader["activity_name"];
                        description = reader["description"] as string ?? string.Empty;
                        duration_hours = (decimal)reader["duration_hours"];
                        price_per_person = (decimal)reader["price_per_person"];
                        category = (string)reader["category"];

                        // التعامل مع supplier_id إذا كان NULL
                        if (reader["supplier_id"] != DBNull.Value)
                            supplier_id = (int)reader["supplier_id"];
                        else
                            supplier_id = null;

                        is_active = (bool)reader["is_active"];
                        created_date = (DateTime)reader["created_date"];
                    }
                    else
                    {
                        isFound = false;
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    //Console.WriteLine("Error: " + ex.Message);
                    isFound = false;
                }
                finally
                {
                    connection.Close();
                }

                return isFound;
            }

            // ============================================
            // 3. إضافة نشاط جديد
            // ============================================
            public static int AddNewActivity(string activity_name, string description,
                decimal duration_hours, decimal price_per_person, string category,
                int? supplier_id, bool is_active)
            {
                int id = -1;

                string query = @"
                INSERT INTO activities
                (activity_name, description, duration_hours, price_per_person, 
                 category, supplier_id, is_active, created_date)
                VALUES
                (@activity_name, @description, @duration_hours, @price_per_person,
                 @category, @supplier_id, @is_active, @created_date);
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@activity_name", activity_name);
                    command.Parameters.AddWithValue("@description", (object)description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@duration_hours", duration_hours);
                    command.Parameters.AddWithValue("@price_per_person", price_per_person);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@supplier_id", (object)supplier_id ?? DBNull.Value);
                    command.Parameters.AddWithValue("@is_active", is_active);
                    command.Parameters.AddWithValue("@created_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                            id = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        // logging
                    }
                }

                return id;
            }

            // ============================================
            // 4. جلب جميع الأنشطة
            // ============================================
            public static DataTable GetAllActivities()
            {
                DataTable dt = new DataTable();

                string query = @"SELECT a.*, s.supplier_name 
                            FROM activities a 
                            LEFT JOIN suppliers s ON a.supplier_id = s.id 
                            ORDER BY a.activity_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }

                return dt;
            }

            // ============================================
            // 5. تحديث النشاط
            // ============================================
            public static bool UpdateActivity(int activity_id, string activity_name, string description,
                decimal duration_hours, decimal price_per_person, string category,
                int? supplier_id, bool is_active)
            {
                int rowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = @"
                    UPDATE activities  
                    SET activity_name = @activity_name,
                        description = @description,
                        duration_hours = @duration_hours,
                        price_per_person = @price_per_person,
                        category = @category,
                        supplier_id = @supplier_id,
                        is_active = @is_active,
                        modified_date = @modified_date
                    WHERE activity_id = @activity_id";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@activity_id", activity_id);
                    command.Parameters.AddWithValue("@activity_name", activity_name);
                    command.Parameters.AddWithValue("@description", (object)description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@duration_hours", duration_hours);
                    command.Parameters.AddWithValue("@price_per_person", price_per_person);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@supplier_id", (object)supplier_id ?? DBNull.Value);
                    command.Parameters.AddWithValue("@is_active", is_active);
                    command.Parameters.AddWithValue("@modified_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        //Console.WriteLine("Error: " + ex.Message);
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 6. حذف النشاط
            // ============================================
            public static bool DeleteActivity(int activity_id)
            {
                int rowsAffected = 0;

                SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

                string query = @"DELETE FROM activities WHERE activity_id = @activity_id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@activity_id", activity_id);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Console.WriteLine("Error: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 7. تغيير حالة النشاط (تفعيل/تعطيل)
            // ============================================
            public static bool UpdateActivityStatus(int activity_id, bool is_active)
            {
                int rowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = @"
                    UPDATE activities  
                    SET is_active = @is_active,
                        modified_date = @modified_date
                    WHERE activity_id = @activity_id";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@activity_id", activity_id);
                    command.Parameters.AddWithValue("@is_active", is_active);
                    command.Parameters.AddWithValue("@modified_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        //Console.WriteLine("Error: " + ex.Message);
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 8. البحث عن الأنشطة
            // ============================================
            public static DataTable SearchActivities(string searchTerm, string category,
                decimal? minPrice, decimal? maxPrice, bool? isActive)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT a.*, s.supplier_name 
                FROM activities a 
                LEFT JOIN suppliers s ON a.supplier_id = s.id 
                WHERE 1=1";


                // بناء الاستعلام ديناميكياً
                if (!string.IsNullOrEmpty(searchTerm))
                    query += " AND (a.activity_name LIKE @searchTerm OR a.description LIKE @searchTerm)";

                if (!string.IsNullOrEmpty(category))
                    query += " AND a.category = @category";

                if (minPrice.HasValue)
                    query += " AND a.price_per_person >= @minPrice";

                if (maxPrice.HasValue)
                    query += " AND a.price_per_person <= @maxPrice";

                if (isActive.HasValue)
                    query += " AND a.is_active = @isActive";

                query += " ORDER BY a.activity_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(searchTerm))
                        command.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");

                    if (!string.IsNullOrEmpty(category))
                        command.Parameters.AddWithValue("@category", category);

                    if (minPrice.HasValue)
                        command.Parameters.AddWithValue("@minPrice", minPrice.Value);

                    if (maxPrice.HasValue)
                        command.Parameters.AddWithValue("@maxPrice", maxPrice.Value);

                    if (isActive.HasValue)
                        command.Parameters.AddWithValue("@isActive", isActive.Value);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }

                return dt;
            }

            // ============================================
            // 9. جلب عدد الأنشطة
            // ============================================
            public static int GetActivitiesCount(bool? isActive = null)
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM activities";

                if (isActive.HasValue)
                    query += " WHERE is_active = @isActive";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (isActive.HasValue)
                        command.Parameters.AddWithValue("@isActive", isActive.Value);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                            count = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }

                return count;
            }

            // ============================================
            // 10. جلب الأنشطة حسب الفئة
            // ============================================
            public static DataTable GetActivitiesByCategory(string category)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT * FROM activities 
                WHERE category = @category AND is_active = 1
                ORDER BY price_per_person";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@category", category);


                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle exception
                    }
                }

                return dt;
            }
        }
    }



