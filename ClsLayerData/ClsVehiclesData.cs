using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsVehiclesData
    {


        // ============================================
        // 1. إضافة مركبة جديدة
        // ============================================

            public static int AddNewVehicle(
                
                string plate_number,
                string vehicleType,
                int capacity,
                string driverName,
                string driverPhone,
                int statusID,
                int modelID,
                 DateTime createdDate,
                 bool isActive
               )
            {
                int id = -1;

                string query = "sp_InsertNewVehicle2";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                command.CommandType= CommandType.StoredProcedure;
                // داخل دالة AddNewVehicle
                command.Parameters.AddWithValue("@plate_number", plate_number);
                command.Parameters.AddWithValue("@vehicle_type", vehicleType);
                command.Parameters.AddWithValue("@capacity", capacity);
                command.Parameters.AddWithValue("@driver_name", string.IsNullOrEmpty(driverName) ? (object)DBNull.Value : driverName);
                command.Parameters.AddWithValue("@driver_phone", string.IsNullOrEmpty(driverPhone) ? (object)DBNull.Value : driverPhone);
                command.Parameters.AddWithValue("@statusID", statusID);
                command.Parameters.AddWithValue("@modelID", modelID); // تغيير الاسم من @Model لـ @modelID
                command.Parameters.AddWithValue("@createdDate", createdDate);
                command.Parameters.AddWithValue("@is_active", isActive);
                try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            id = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"Error adding vehicle: {ex.Message}");
                        throw;
                    }
                }

                return id;
            }

            // ============================================
            // 2. جلب معلومات المركبة بواسطة ID
            // ============================================
            public static bool GetVehicleInfoByID
            
           (
                int vehicleID,
              
                ref string plateNumber,
                ref string vehicleType,
                ref int capacity,
                ref string driverName,
                ref string driverPhone,
                ref int StatusID,
              ref int ModelID,
                ref DateTime createdDate,
                ref bool isActive,
                ref string brandName)
            {
                bool isFound = false;

                string query = @"
                SELECT  plate_number, vehicle_type, capacity, 
                       driver_name, driver_phone, StatusID, created_date, is_active,ModelID,brandName
                FROM vehicles 
                WHERE vehicle_id = @vehicle_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_id", vehicleID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                      
                                plateNumber = (string)reader["plate_number"];
                                vehicleType = (string)reader["vehicle_type"];
                                capacity = (int)reader["capacity"];
                                driverName = reader["driver_name"] == DBNull.Value ? "" : (string)reader["driver_name"];
                                driverPhone = reader["driver_phone"] == DBNull.Value ? "" : (string)reader["driver_phone"];
                            StatusID = (int)reader["StatusID"];

                                createdDate = (DateTime)reader["created_date"];
                                isActive = (bool)reader["is_active"];

                            ModelID = (int)reader["ModelID"];
                            brandName = (string)reader["brandName"];
                        }

                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicle info: {ex.Message}");
                        isFound = false;
                    }
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث بيانات المركبة
            // ============================================
            public static bool UpdateVehicle(
                 int vehicleID,

                 string plateNumber,
                 string vehicleType,
                 int capacity,
                 string driverName,
                 string driverPhone,
                 int StatusID,
               int ModelID,
                 DateTime createdDate,
                 bool isActive,
                 string brandName

               )
            {
                int rowsAffected = 0;

                string query = "sp_UpdateVehicle";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_id", vehicleID);
                    command.Parameters.AddWithValue("@createdDate", createdDate);
                    command.Parameters.AddWithValue("@plate_number", plateNumber);
                    command.Parameters.AddWithValue("@vehicle_type", vehicleType);
                    command.Parameters.AddWithValue("@capacity", capacity);
                    command.Parameters.AddWithValue("@driver_name", string.IsNullOrEmpty(driverName) ? (object)DBNull.Value : driverName);
                    command.Parameters.AddWithValue("@driver_phone", string.IsNullOrEmpty(driverPhone) ? (object)DBNull.Value : driverPhone);
                    command.Parameters.AddWithValue("@isActive", isActive);
                    command.Parameters.AddWithValue("@brandName", brandName);
                command.Parameters.AddWithValue("@StatusID", StatusID);
                command.Parameters.AddWithValue("@ModelID", ModelID);

                try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating vehicle: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 4. تحديث حالة المركبة فقط
            // ============================================
            public static bool UpdateVehicleStatus(int vehicleID, string status)
            {
                int rowsAffected = 0;

                string query = @"UPDATE vehicles SET status = @status WHERE vehicle_id = @vehicle_id";

              
                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_id", vehicleID);
                    command.Parameters.AddWithValue("@status", status);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating vehicle status: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. تحديث حالة نشاط المركبة
            // ============================================
            public static bool UpdateVehicleActivity(int vehicleID, bool isActive)
            {
                int rowsAffected = 0;

                string query = @"UPDATE vehicles SET is_active = @is_active WHERE vehicle_id = @vehicle_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_id", vehicleID);
                    command.Parameters.AddWithValue("@is_active", isActive);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating vehicle activity: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 6. حذف مركبة
            // ============================================
            public static bool DeleteVehicle(int vehicleID)
            {
                int rowsAffected = 0;

                string query = @"DELETE FROM vehicles WHERE vehicle_id = @vehicle_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_id", vehicleID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting vehicle: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 7. التحقق من وجود مركبة
            // ============================================
            public static bool IsVehicleExist(int vehicleID)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM vehicles 
                WHERE vehicle_id = @vehicle_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_id", vehicleID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking vehicle: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 8. التحقق من وجود رقم اللوحة
            // ============================================
            public static bool IsPlateNumberExist(string plateNumber, int excludeVehicleID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM vehicles 
                WHERE plate_number = @plate_number";

                if (excludeVehicleID > 0)
                    query += " AND vehicle_id != @vehicle_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@plate_number", plateNumber);

                    if (excludeVehicleID > 0)
                        command.Parameters.AddWithValue("@vehicle_id", excludeVehicleID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking plate number: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 9. التحقق من وجود رقم المركبة الفريد
            // ============================================
            public static bool IsVehicleUniqueIDExist(string vehicleUniqueID, int excludeVehicleID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM vehicles 
                WHERE vehicle_unique_id = @vehicle_unique_id";

                if (excludeVehicleID > 0)
                    query += " AND vehicle_id != @vehicle_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@vehicle_unique_id", vehicleUniqueID);

                    if (excludeVehicleID > 0)
                        command.Parameters.AddWithValue("@vehicle_id", excludeVehicleID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking vehicle unique ID: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 10. البحث عن مركبة برقم اللوحة
            // ============================================
            public static DataTable FindVehicleByPlateNumber(string plateNumber)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                       capacity, driver_name, driver_phone, status, is_active
                FROM vehicles 
                WHERE plate_number LIKE '%' + @plate_number + '%'
                ORDER BY plate_number";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@plate_number", plateNumber);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding vehicle by plate number: {ex.Message}");
                    }
                }

                return dt;
            }

            
            // ============================================
            // 11. البحث عن مركبة بنوع المركبة
            // ============================================
            public static DataTable FindVehicleByType(string vehicleType)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, 
                       capacity, driver_name, driver_phone, status, is_active
                FROM vehicles 
                WHERE vehicle_type = @vehicle_type
                ORDER BY plate_number";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@vehicle_type", vehicleType);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding vehicle by type: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 12. البحث عن مركبة بسائق
            // ============================================
            public static DataTable FindVehicleByDriverName(string driverName)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                       capacity, driver_phone, status, is_active
                FROM vehicles 
                WHERE driver_name LIKE '%' + @driver_name + '%'
                ORDER BY driver_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@driver_name", driverName);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding vehicle by driver name: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 13. جلب جميع المركبات
            // ============================================
            public static DataTable GetAllVehicles()
            {
                DataTable dt = new DataTable();

                string query = @" Sp_GetAllVehiclesDetails";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting all vehicles: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 14. جلب المركبات المتاحة فقط
            // ============================================
            public static DataTable GetAvailableVehicles()
            {
                DataTable dt = new DataTable();

               
             string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                       capacity, driver_name, driver_phone
                FROM vehicles 
                WHERE status = 'متاح' AND is_active = 1
                ORDER BY vehicle_type, capacity";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting available vehicles: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 15. جلب عدد المركبات
            // ============================================
            public static int GetVehiclesCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM vehicles";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            count = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicles count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 16. جلب عدد المركبات المتاحة
            // ============================================
            public static int GetAvailableVehiclesCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM vehicles WHERE status = 'متاح' AND is_active = 1";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            count = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting available vehicles count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 17. جلب عدد المركبات حسب النوع
            // ============================================
            public static DataTable GetVehiclesCountByType()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT vehicle_type, COUNT(*) as count
                FROM vehicles
                WHERE is_active = 1
                GROUP BY vehicle_type
                ORDER BY vehicle_type";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicles count by type: {ex.Message}");
                    }
                }

                return dt;
            }

        
            // ============================================
            // 18. جلب عدد المركبات حسب الحالة
            // ============================================
            public static DataTable GetVehiclesCountByStatus()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT status, COUNT(*) as count
                FROM vehicles
                WHERE is_active = 1
                GROUP BY status
                ORDER BY status";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicles count by status: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 19. البحث المتقدم في المركبات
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
                DataTable dt = new DataTable();

                string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                       capacity, driver_name, driver_phone, status, created_date, is_active
                FROM vehicles 
                WHERE 1 = 1";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(plateNumber))
                    {
                        command.CommandText += " AND plate_number LIKE '%' + @plate_number + '%'";
                        command.Parameters.AddWithValue("@plate_number", plateNumber);
                    }

                    if (!string.IsNullOrEmpty(vehicleType))
                    {
                        command.CommandText += " AND vehicle_type = @vehicle_type";
                        command.Parameters.AddWithValue("@vehicle_type", vehicleType);
                    }

                    if (!string.IsNullOrEmpty(driverName))
                    {
                        command.CommandText += " AND driver_name LIKE '%' + @driver_name + '%'";
                        command.Parameters.AddWithValue("@driver_name", driverName);
                    }

                    if (!string.IsNullOrEmpty(status))
                    {
                        command.CommandText += " AND status = @status";
                        command.Parameters.AddWithValue("@status", status);
                    }

                    if (isActive.HasValue)
                    {
                        command.CommandText += " AND is_active = @is_active";
                        command.Parameters.AddWithValue("@is_active", isActive.Value);
                    }

                    if (minCapacity.HasValue)
                    {
                        command.CommandText += " AND capacity >= @min_capacity";
                        command.Parameters.AddWithValue("@min_capacity", minCapacity.Value);
                    }

                    if (maxCapacity.HasValue)
                    {
                        command.CommandText += " AND capacity <= @max_capacity";
                        command.Parameters.AddWithValue("@max_capacity", maxCapacity.Value);
                    }

                    command.CommandText += " ORDER BY plate_number";

                 
    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in advanced vehicle search: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 20. جلب آخر 10 مركبات تم إضافتها
            // ============================================
            public static DataTable GetLastAddedVehicles(int count = 10)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP(@count) 
                    vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                    capacity, driver_name, status, created_date
                FROM vehicles 
                ORDER BY created_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@count", count);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting last added vehicles: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 21. جلب إحصائيات المركبات
            // ============================================
            public static DataTable GetVehicleStatistics()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    'إجمالي المركبات' as item, COUNT(*) as value FROM vehicles
                UNION ALL
                SELECT 
                    'مركبات نشطة' as item, COUNT(*) as value FROM vehicles WHERE is_active = 1
                UNION ALL
                SELECT 
                    'مركبات متاحة' as item, COUNT(*) as value FROM vehicles WHERE status = 'متاح' AND is_active = 1
                UNION ALL
                SELECT 
                    'مركبات مشغولة' as item, COUNT(*) as value FROM vehicles WHERE status = 'مشغول'
                UNION ALL
                SELECT 
                    'مركبات تحت الصيانة' as item, COUNT(*) as value FROM vehicles WHERE status = 'صيانة'
                UNION ALL
                SELECT 
                    'متوسط السعة' as item, AVG(capacity) as value FROM vehicles WHERE is_active = 1
                UNION ALL
                SELECT 
                    'أكبر سعة' as item, MAX(capacity) as value FROM vehicles WHERE is_active = 1
                UNION ALL
                SELECT 
                    'أقل سعة' as item, MIN(capacity) as value FROM vehicles WHERE is_active = 1";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicle statistics: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 22. جلب المركبات حسب السعة
            // ============================================
            public static DataTable GetVehiclesByCapacity(int minCapacity, int maxCapacity)
            {
                DataTable dt = new DataTable();

    string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                       driver_name, driver_phone, status
                FROM vehicles 
                WHERE capacity BETWEEN @min_capacity AND @max_capacity 
                  AND is_active = 1
                ORDER BY capacity";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@min_capacity", minCapacity);
                    command.Parameters.AddWithValue("@max_capacity", maxCapacity);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicles by capacity: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 23. جلب المركبات التي ليس لها سائق
            // ============================================
            public static DataTable GetVehiclesWithoutDriver()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT vehicle_id, vehicle_unique_id, plate_number, vehicle_type, 
                       capacity, status
                FROM vehicles 
                WHERE (driver_name IS NULL OR driver_name = '') 
                  AND is_active = 1
                ORDER BY plate_number";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting vehicles without driver: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 24. جلب أنواع المركبات المميزة
            // ============================================
            public static DataTable GetDistinctVehicleTypes()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT DISTINCT vehicle_type
                FROM vehicles
                WHERE vehicle_type IS NOT NULL AND vehicle_type != ''
                ORDER BY vehicle_type";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting distinct vehicle types: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 25. جلب حالات المركبات المميزة
            // ============================================
            public static DataTable GetDistinctVehicleStatuses()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT DISTINCT status
                FROM vehicles
                WHERE status IS NOT NULL AND status != ''
                ORDER BY status";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))

    using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting distinct vehicle statuses: {ex.Message}");
                    }
                }

                return dt;
            }
        }
    }
