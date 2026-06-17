using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace ClsLayerData
{
    public class ClsTripsData
    {


        public class clsTripData
        {
            // دالة لتحديث حالة الرحلة إلى "مؤكدة" في قاعدة البيانات
            public static bool ConfirmTripBooking(int BookingID)
            {
                int rowsAffected = 0;
                // هنا بنستخدم الـ Connection String الخاص بمشروعك
                SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

                string query = "UPDATE Bookings SET IsConfirmed = 1, Status = 'Confirmed' WHERE BookingID = @BookingID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@BookingID", BookingID);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // سجل الخطأ هنا لو حبيت
                    return false;
                }
                finally
                {
                    connection.Close();
                }

                return (rowsAffected > 0);
            }
        }
        // ============================================
        // 1. إضافة رحلة جديدة
        // ============================================
        public static int AddNewTrip(
                string Tripcode,
                string TripName,
                string Destination,
                DateTime StartDate,
                DateTime EndDate,
                int CurrentBookings,
                decimal Baseprice,
                string status,
                int? TripManagerID,
                string notes )
            {
                int TripID = -1;

                string query = @"
                INSERT INTO Trips 
                (Tripcode, TripName, Destination, StartDate, EndDate, 
                  CurrentBookings, Baseprice, status, 
                 TripManagerID,  notes)
                VALUES
                (@Tripcode, @TripName, @Destination, @StartDate, @EndDate, 
                 @CurrentBookings, @Baseprice, @status, 
                 @TripManagerID, @notes, GETDATE());
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Tripcode", Tripcode);
                    command.Parameters.AddWithValue("@TripName", TripName);
                    command.Parameters.AddWithValue("@Destination", Destination);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);
                  
                    
                    command.Parameters.AddWithValue("@CurrentBookings", CurrentBookings);
                    command.Parameters.AddWithValue("@Baseprice", Baseprice);
                    command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@TripManagerID", TripManagerID);
                command.Parameters.AddWithValue("@notes", notes);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        TripID = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"Error adding trip: {ex.Message}");
                        throw;
                    }
                }

                return TripID;
            }

            // ============================================
            // 2. جلب معلومات الرحلة بواسطة ID
            // ============================================
            public static bool GetTripInfoByID(
                int TripID,
                ref string Tripcode,
                ref string TripName,
                ref string Destination,
                ref DateTime StartDate,
                ref DateTime EndDate,
                ref int CurrentBookings,
              
                ref decimal Baseprice,
                ref string status,
                ref int TripManagerID,
                ref string notes
                )
            {
           
                bool isFound = false;

                string query = @"
                SELECT Tripcode, TripName, Destination, StartDate, EndDate, 
                       CurrentBookings, Baseprice, status, TripManagerID, 
                       notes
                FROM trips 
                WHERE TripID = @TripID";

    using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TripID", TripID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                                Tripcode = (string)reader["trip_code"];
                                TripName = (string)reader["trip_name"];
                                Destination = (string)reader["destination"];
                                StartDate = (DateTime)reader["start_date"];
                                EndDate = (DateTime)reader["end_date"];

                            CurrentBookings = (int)reader["CurrentBookings"];
                            Baseprice = (decimal)reader["Baseprice"];
                                status = (string)reader["status"];
                                TripManagerID = (int)reader["trip_manager_id"];
                                notes = (string)reader["notes"];
                                
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trip info: {ex.Message}");
                        isFound = false;
                    }
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث بيانات الرحلة
            // ============================================
            public static bool UpdateTrip(
                int TripID,
                string Tripcode,
                string TripName,
                string Destination,
                DateTime StartDate,
                DateTime EndDate,
                int CurrentBookings,
                decimal Baseprice,
                string status,
                int? TripManagerID,
                string notes)
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE Trips  
                SET Tripcode = @Tripcode,
                    TripName = @TripName,
                    Destination = @Destination,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    CurrentBookings = @CurrentBookings,
                    Baseprice = @Baseprice,
                    status = @status,
                    TripManagerID = @TripManagerID,
                    notes = @notes
                    
                WHERE TripID = @TripID";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TripID", TripID);
                    command.Parameters.AddWithValue("@Tripcode", Tripcode);
                    command.Parameters.AddWithValue("@TripName", TripName);
                    command.Parameters.AddWithValue("@Destination", Destination);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);
                    command.Parameters.AddWithValue("@CurrentBookings", CurrentBookings);
                    command.Parameters.AddWithValue("@Baseprice", Baseprice);
                    command.Parameters.AddWithValue("@status", status);

                    command.Parameters.AddWithValue("@TripManagerID", TripManagerID);
                   
                    command.Parameters.AddWithValue("@notes", notes);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating trip: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 4. تحديث حالة الرحلة فقط
            // ============================================
            public static bool UpdateTripStatus(int tripID, string status)
            {
                int rowsAffected = 0;

                string query = @"UPDATE trips SET status = @status WHERE trip_id = @trip_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@trip_id", tripID);
                    command.Parameters.AddWithValue("@status", status);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating trip status: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. حذف رحلة
            // ============================================
            public static bool DeleteTrip(int tripID)
            {
                int rowsAffected = 0;

                string query = @"DELETE FROM trips WHERE trip_id = @trip_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@trip_id", tripID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting trip: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 6. التحقق من وجود رحلة
            // ============================================
            public static bool IsTripExist(int tripID)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM trips 
                WHERE trip_id = @trip_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@trip_id", tripID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking trip: {ex.Message}");
                    }
                }

                return exists;
            }

       
            // ============================================
            // 7. التحقق من وجود كود الرحلة
            // ============================================
            public static bool IsTripCodeExist(string tripCode, int excludeTripID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM trips 
                WHERE trip_code = @trip_code";

                if (excludeTripID > 0)
                    query += " AND trip_id != @trip_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@trip_code", tripCode);

                    if (excludeTripID > 0)
                        command.Parameters.AddWithValue("@trip_id", excludeTripID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking trip code: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 8. البحث عن رحلة بالكود
            // ============================================
            public static DataTable FindTripByCode(string tripCode)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status, t.created_date,
                       e.full_name as trip_manager_name, e.phone as manager_phone
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.trip_code LIKE @trip_code + '%'
                ORDER BY t.start_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@trip_code", tripCode);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding trip by code: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 9. البحث عن رحلة بالاسم
            // ============================================
            public static DataTable FindTripByName(string tripName)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status, t.created_date,
                       e.full_name as trip_manager_name
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.trip_name LIKE '%' + @trip_name + '%'
                ORDER BY t.start_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@trip_name", tripName);

                    
    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding trip by name: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 10. البحث عن رحلة بالوجهة
            // ============================================
            public static DataTable FindTripByDestination(string destination)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status, t.created_date,
                       e.full_name as trip_manager_name
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.destination LIKE '%' + @destination + '%'
                ORDER BY t.start_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@destination", destination);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding trip by destination: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 11. جلب جميع الرحلات
            // ============================================
            public static DataTable GetAllTrips()
            {
                DataTable dt = new DataTable();

                string query = @"SP_GettAllTrips";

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
                        Console.WriteLine($"Error getting all trips: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 12. جلب الرحلات النشطة
            // ============================================
            public static DataTable GetActiveTrips()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.created_date,
                       e.full_name as trip_manager_name
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.status = 'نشط'
                ORDER BY t.start_date";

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
                        Console.WriteLine($"Error getting active trips: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 13. جلب الرحلات حسب التاريخ
            // ============================================
            public static DataTable GetTripsByDateRange(DateTime fromDate, DateTime toDate)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status,
                       e.full_name as trip_manager_name
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.start_date BETWEEN @from_date AND @to_date
                ORDER BY t.start_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@from_date", fromDate);
                    command.Parameters.AddWithValue("@to_date", toDate);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trips by date range: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 14. جلب الرحلات حسب الحالة
            // ============================================
            public static DataTable GetTripsByStatus(string status)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.created_date,
                       e.full_name as trip_manager_name
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.status = @status
                ORDER BY t.start_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@status", status);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trips by status: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 15. جلب عدد الرحلات
            // ============================================
            public static int GetTripsCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM trips";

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
                        Console.WriteLine($"Error getting trips count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 16. جلب عدد الرحلات النشطة
            // ============================================
            public static int GetActiveTripsCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM trips WHERE status = 'نشط'";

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
                        Console.WriteLine($"Error getting active trips count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 17. جلب عدد الرحلات حسب الحالة
            // ============================================
            public static DataTable GetTripsCountByStatus()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT status, COUNT(*) as count
                FROM trips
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
                        Console.WriteLine($"Error getting trips count by status: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 18. جلب عدد الحجوزات للرحلة
            // ============================================
            public static int GetTripBookingsCount(int tripID)
            {
                int count = 0;

                string query = @"
                SELECT COUNT(*) 
                FROM bookings 
                WHERE trip_id = @trip_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@trip_id", tripID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            count = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trip bookings count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 19. جلب عدد المقاعد المتاحة للرحلة
            // ============================================
            public static int GetTripAvailableSeats(int tripID)
            {
                int maxCapacity = 0;
                int bookedSeats = 0;

               
    // جلب السعة القصوى
            string capacityQuery = @"
                SELECT max_capacity 
                FROM trips 
                WHERE trip_id = @trip_id";

                // جلب عدد الحجوزات
                string bookingsQuery = @"
                SELECT SUM(number_of_guests) 
                FROM bookings 
                WHERE trip_id = @trip_id AND status IN ('مؤكد', 'مدفوع')";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    try
                    {
                        connection.Open();

                        // جلب السعة القصوى
                        using (SqlCommand capacityCommand = new SqlCommand(capacityQuery, connection))
                        {
                            capacityCommand.Parameters.AddWithValue("@trip_id", tripID);
                            object capacityResult = capacityCommand.ExecuteScalar();
                            if (capacityResult != null && capacityResult != DBNull.Value)
                                maxCapacity = Convert.ToInt32(capacityResult);
                        }

                        // جلب عدد الحجوزات
                        using (SqlCommand bookingsCommand = new SqlCommand(bookingsQuery, connection))
                        {
                            bookingsCommand.Parameters.AddWithValue("@trip_id", tripID);
                            object bookingsResult = bookingsCommand.ExecuteScalar();
                            if (bookingsResult != null && bookingsResult != DBNull.Value)
                                bookedSeats = Convert.ToInt32(bookingsResult);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trip available seats: {ex.Message}");
                        return 0;
                    }
                }

                return Math.Max(0, maxCapacity - bookedSeats);
            }

            // ============================================
            // 20. جلب إجمالي الإيرادات للرحلة
            // ============================================
            public static decimal GetTripTotalRevenue(int tripID)
            {
                decimal revenue = 0;

                string query = @"
                SELECT ISNULL(SUM(total_cost), 0)
                FROM bookings 
                WHERE trip_id = @trip_id AND status IN ('مؤكد', 'مدفوع')";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@trip_id", tripID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            revenue = Convert.ToDecimal(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trip total revenue: {ex.Message}");
                    }
                }

                return revenue;
            }

            // ============================================
            // 21. جلب آخر 10 رحلات
            // ============================================
            public static DataTable GetLastTrips(int count = 10)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP(@count) 
                    t.trip_id, t.trip_code, t.trip_name, t.destination, 
                    t.start_date, t.end_date, t.duration_days, t.status,
                    t.base_price, t.created_date,
                    e.full_name as trip_manager_name
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                ORDER BY t.created_date DESC";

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
                        Console.WriteLine($"Error getting last trips: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 22. البحث المتقدم في الرحلات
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
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status, t.created_date,
                       e.full_name as trip_manager_name, e.position as manager_position
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE 1 = 1";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(tripCode))
                    {
                        command.CommandText += " AND t.trip_code LIKE @trip_code + '%'";
                        command.Parameters.AddWithValue("@trip_code", tripCode);
                    }

                    if (!string.IsNullOrEmpty(tripName))
                    {
                        command.CommandText += " AND t.trip_name LIKE '%' + @trip_name + '%'";
                        command.Parameters.AddWithValue("@trip_name", tripName);
                    }

                    if (!string.IsNullOrEmpty(destination))
                    {
                        command.CommandText += " AND t.destination LIKE '%' + @destination + '%'";
                        command.Parameters.AddWithValue("@destination", destination);
                    }

                    if (!string.IsNullOrEmpty(status))
                    {
                        command.CommandText += " AND t.status = @status";
                        command.Parameters.AddWithValue("@status", status);
                    }

                    if (tripManagerID.HasValue)
                    {
                        command.CommandText += " AND t.trip_manager_id = @trip_manager_id";
                        command.Parameters.AddWithValue("@trip_manager_id", tripManagerID.Value);
                    }

                    if (fromStartDate.HasValue)
                    {
                        command.CommandText += " AND t.start_date >= @from_start_date";
                        command.Parameters.AddWithValue("@from_start_date", fromStartDate.Value);
                    }

                    if (toStartDate.HasValue)
                    {
                        command.CommandText += " AND t.start_date <= @to_start_date";
                        command.Parameters.AddWithValue("@to_start_date", toStartDate.Value);
                    }

                    if (minPrice.HasValue)
                    {
                        command.CommandText += " AND t.base_price >= @min_price";
                        command.Parameters.AddWithValue("@min_price", minPrice.Value);
                    }

                    if (maxPrice.HasValue)
                    {
                        command.CommandText += " AND t.base_price <= @max_price";
                        command.Parameters.AddWithValue("@max_price", maxPrice.Value);
                    }

                    command.CommandText += " ORDER BY t.start_date DESC";

                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in advanced trip search: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 23. جلب إحصائيات الرحلات
            // ============================================
            public static DataTable GetTripStatistics()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    'إجمالي الرحلات' as item, COUNT(*) as value FROM trips
                UNION ALL
                SELECT 
                    'رحلات نشطة' as item, COUNT(*) as value FROM trips WHERE status = 'نشط'
                UNION ALL
                SELECT 
                    'رحلات مكتملة' as item, COUNT(*) as value FROM trips WHERE status = 'مكتمل'
                UNION ALL
                SELECT 
                    'رحلات ملغاة' as item, COUNT(*) as value FROM trips WHERE status = 'ملغي'
                UNION ALL
                SELECT 
                    'متوسط عدد الأيام' as item, AVG(duration_days) as value FROM trips
                UNION ALL
                SELECT 
                    'متوسط السعر' as item, AVG(base_price) as value FROM trips
                UNION ALL
                SELECT 
                    'أعلى سعر' as item, MAX(base_price) as value FROM trips
                UNION ALL
                SELECT 
                    'أقل سعر' as item, MIN(base_price) as value FROM trips";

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
                        Console.WriteLine($"Error getting trip statistics: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 24. جلب الرحلات حسب المدير
            // ============================================
            public static DataTable GetTripsByManager(int tripManagerID)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status, t.created_date,
                       e.full_name as trip_manager_name, e.phone as manager_phone
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.trip_manager_id = @trip_manager_id
                ORDER BY t.start_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@trip_manager_id", tripManagerID);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting trips by manager: {ex.Message}");
                    }
                }

                
             return dt;
            }

            // ============================================
            // 25. جلب الرحلات القادمة (خلال شهر)
            // ============================================
            public static DataTable GetUpcomingTrips()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price, t.status,
                       e.full_name as trip_manager_name,
                       DATEDIFF(day, GETDATE(), t.start_date) as days_until_start
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE t.start_date BETWEEN GETDATE() AND DATEADD(month, 1, GETDATE())
                ORDER BY t.start_date";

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
                        Console.WriteLine($"Error getting upcoming trips: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 26. جلب الرحلات الجارية حالياً
            // ============================================
            public static DataTable GetOngoingTrips()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT t.trip_id, t.trip_code, t.trip_name, t.destination, 
                       t.start_date, t.end_date, t.duration_days, t.max_capacity,
                       t.base_price,
                       e.full_name as trip_manager_name, e.phone as manager_phone,
                       DATEDIFF(day, t.start_date, GETDATE()) as days_passed,
                       DATEDIFF(day, GETDATE(), t.end_date) as days_remaining
                FROM trips t
                LEFT JOIN employees e ON t.trip_manager_id = e.employee_id
                WHERE GETDATE() BETWEEN t.start_date AND t.end_date
                ORDER BY t.start_date";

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
                        Console.WriteLine($"Error getting ongoing trips: {ex.Message}");
                    }
                }

                return dt;
            }
        }
    }

