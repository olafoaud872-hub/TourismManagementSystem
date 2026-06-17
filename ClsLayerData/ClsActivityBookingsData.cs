using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsActivityBookingsData
    {
 
            public static int AddNewActivityBooking(
                int bookingID,
                int activityID,
                DateTime activityDate,
                int numberOfParticipants,
                decimal totalCost,
                string status,
                string paymentStatus,
                string notes,
                int bookedByUserID)
            {
                int activityBookingID = -1;

                string query = @"
                INSERT INTO activity_bookings 
                (booking_id, activity_id, activity_date, number_of_participants,
                 total_cost, status, payment_status, notes, booked_by_user_id, created_date)
                VALUES
                (@booking_id, @activity_id, @activity_date, @number_of_participants,
                 @total_cost, @status, @payment_status, @notes, @booked_by_user_id, @created_date);
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@booking_id", bookingID);
                    command.Parameters.AddWithValue("@activity_id", activityID);
                    command.Parameters.AddWithValue("@activity_date", activityDate);
                    command.Parameters.AddWithValue("@number_of_participants", numberOfParticipants);
                    command.Parameters.AddWithValue("@total_cost", totalCost);
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@payment_status", paymentStatus);
                    command.Parameters.AddWithValue("@notes", (object)notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@booked_by_user_id", bookedByUserID);
                    command.Parameters.AddWithValue("@created_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            activityBookingID = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        // Log error
                        Console.WriteLine($"SQL Error adding activity booking: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error adding activity booking: {ex.Message}");
                    }
                }

                return activityBookingID;
            }

            // ============================================
            // 2. جلب معلومات حجز النشاط بواسطة ID
            // ============================================
            public static bool GetActivityBookingInfoByID(
                int activityBookingID,
                ref int bookingID,
                ref int activityID,
                ref DateTime activityDate,
                ref int numberOfParticipants,
                ref decimal totalCost,
                ref string status,
                ref string paymentStatus,
                ref string notes,
                ref DateTime createdDate)
            {
                bool isFound = false;

                SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);
                string query = "SELECT * FROM activity_bookings WHERE activity_booking_id = @activity_booking_id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@activity_booking_id", activityBookingID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;

                        bookingID = (int)reader["booking_id"];
                        activityID = (int)reader["activity_id"];
                        activityDate = (DateTime)reader["activity_date"];
                        numberOfParticipants = (int)reader["number_of_participants"];
                        totalCost = (decimal)reader["total_cost"];
                        status = (string)reader["status"];
                        paymentStatus = (string)reader["payment_status"];
                        createdDate = (DateTime)reader["created_date"];

                        // Handle nullable notes
                        if (reader["notes"] != DBNull.Value)
                            notes = (string)reader["notes"];
                        else
                            notes = string.Empty;
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error getting activity booking info: {ex.Message}");
                    isFound = false;
                }
                finally
                {
                    connection.Close();
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث حجز النشاط
            // ============================================
            public static bool UpdateActivityBooking(
                int activityBookingID,
                int bookingID,
                int activityID,
                DateTime activityDate,
                int numberOfParticipants,
                decimal totalCost,
                string status,
                string paymentStatus,
                string notes,
                int bookedByUserID)
            {
                int rowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = @"
                    UPDATE activity_bookings  
                    SET booking_id = @booking_id,
                        activity_id = @activity_id,
                        activity_date = @activity_date,
                        number_of_participants = @number_of_participants,
                        total_cost = @total_cost,
                        status = @status,
                        payment_status = @payment_status,
                        notes = @notes,
                        booked_by_user_id = @booked_by_user_id,
                        modified_date = @modified_date
                    WHERE activity_booking_id = @activity_booking_id";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@activity_booking_id", activityBookingID);
                    command.Parameters.AddWithValue("@booking_id", bookingID);
                    command.Parameters.AddWithValue("@activity_id", activityID);
                    command.Parameters.AddWithValue("@activity_date", activityDate);
                    command.Parameters.AddWithValue("@number_of_participants", numberOfParticipants);
                    command.Parameters.AddWithValue("@total_cost", totalCost);
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@payment_status", paymentStatus);
                    command.Parameters.AddWithValue("@notes", (object)notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@booked_by_user_id", bookedByUserID);
                    command.Parameters.AddWithValue("@modified_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating activity booking: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

          
            public static bool DeleteActivityBooking(int activityBookingID)
            {
                int rowsAffected = 0;

                SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);
                string query = @"DELETE FROM activity_bookings WHERE activity_booking_id = @activity_booking_id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@activity_booking_id", activityBookingID);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting activity booking: {ex.Message}");
                }
                finally
                {
                    connection.Close();
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. جلب جميع حجوزات الأنشطة
            // ============================================
            public static DataTable GetAllActivityBookings()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    ab.activity_booking_id,
                    ab.booking_id,
                    ab.activity_id,
                    ab.activity_date,
                    ab.number_of_participants,
                    ab.total_cost,
                    ab.status,
                    ab.payment_status,
                    ab.notes,
                    ab.booked_by_user_id,
                    ab.created_date,
                    a.activity_name,
                    b.customer_name,
                    u.full_name AS booked_by_name
                FROM activity_bookings ab
                LEFT JOIN activities a ON ab.activity_id = a.activity_id
                LEFT JOIN bookings b ON ab.booking_id = b.booking_id
                LEFT JOIN users u ON ab.booked_by_user_id = u.user_id
                ORDER BY ab.activity_date DESC, ab.created_date DESC";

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
                        Console.WriteLine($"Error getting all activity bookings: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 6. البحث عن حجوزات الأنشطة
            // ============================================
            public static DataTable SearchActivityBookings(
                int? bookingID = null,
                int? activityID = null,
                DateTime? fromDate = null,
                DateTime? toDate = null,
                string status = null,
                string paymentStatus = null)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    ab.*,
                    a.activity_name,
                    b.customer_name
                FROM activity_bookings ab
                LEFT JOIN activities a ON ab.activity_id = a.activity_id
                LEFT JOIN bookings b ON ab.booking_id = b.booking_id
                WHERE 1=1";

    // بناء الاستعلام ديناميكياً
            if (bookingID.HasValue)
                    query += " AND ab.booking_id = @booking_id";

                if (activityID.HasValue)
                    query += " AND ab.activity_id = @activity_id";

                if (fromDate.HasValue)
                    query += " AND ab.activity_date >= @from_date";

                if (toDate.HasValue)
                    query += " AND ab.activity_date <= @to_date";

                if (!string.IsNullOrEmpty(status))
                    query += " AND ab.status = @status";

                if (!string.IsNullOrEmpty(paymentStatus))
                    query += " AND ab.payment_status = @payment_status";

                query += " ORDER BY ab.activity_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (bookingID.HasValue)
                        command.Parameters.AddWithValue("@booking_id", bookingID.Value);

                    if (activityID.HasValue)
                        command.Parameters.AddWithValue("@activity_id", activityID.Value);

                    if (fromDate.HasValue)
                        command.Parameters.AddWithValue("@from_date", fromDate.Value);

                    if (toDate.HasValue)
                        command.Parameters.AddWithValue("@to_date", toDate.Value);

                    if (!string.IsNullOrEmpty(status))
                        command.Parameters.AddWithValue("@status", status);

                    if (!string.IsNullOrEmpty(paymentStatus))
                        command.Parameters.AddWithValue("@payment_status", paymentStatus);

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
                        Console.WriteLine($"Error searching activity bookings: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 7. جلب حجوزات نشاط محدد
            // ============================================
            public static DataTable GetActivityBookingsByActivity(int activityID, DateTime? date = null)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT ab.*, b.customer_name
                FROM activity_bookings ab
                LEFT JOIN bookings b ON ab.booking_id = b.booking_id
                WHERE ab.activity_id = @activity_id";

                if (date.HasValue)
                    query += " AND CAST(ab.activity_date AS DATE) = @activity_date";

                query += " ORDER BY ab.activity_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@activity_id", activityID);

                    if (date.HasValue)
                        command.Parameters.AddWithValue("@activity_date", date.Value.Date);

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
                        Console.WriteLine($"Error getting activity bookings by activity: {ex.Message}");
                    }
                }

                 return dt;
            }

            // ============================================
            // 8. جلب حجوزات حجز محدد
            // ============================================
            public static DataTable GetActivityBookingsByBooking(int bookingID)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT ab.*, a.activity_name, a.price_per_person
                FROM activity_bookings ab
                LEFT JOIN activities a ON ab.activity_id = a.activity_id
                WHERE ab.booking_id = @booking_id
                ORDER BY ab.activity_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@booking_id", bookingID);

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
                        Console.WriteLine($"Error getting activity bookings by booking: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 9. جلب حجوزات تاريخ محدد
            // ============================================
            public static DataTable GetActivityBookingsByDate(DateTime date)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    ab.*,
                    a.activity_name,
                    b.customer_name,
                    u.full_name AS booked_by_name
                FROM activity_bookings ab
                LEFT JOIN activities a ON ab.activity_id = a.activity_id
                LEFT JOIN bookings b ON ab.booking_id = b.booking_id
                LEFT JOIN users u ON ab.booked_by_user_id = u.user_id
                WHERE CAST(ab.activity_date AS DATE) = @activity_date
                ORDER BY ab.activity_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@activity_date", date.Date);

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
                        Console.WriteLine($"Error getting activity bookings by date: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 10. جلب حجوزات في نطاق تاريخ
            // ============================================
            public static DataTable GetActivityBookingsByDateRange(DateTime fromDate, DateTime toDate)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    ab.*,
                    a.activity_name,
                    b.customer_name
                FROM activity_bookings ab
                LEFT JOIN activities a ON ab.activity_id = a.activity_id
                LEFT JOIN bookings b ON ab.booking_id = b.booking_id
                WHERE ab.activity_date BETWEEN @from_date AND @to_date
                ORDER BY ab.activity_date";

    using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@from_date", fromDate);
                    command.Parameters.AddWithValue("@to_date", toDate);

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
                        Console.WriteLine($"Error getting activity bookings by date range: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 11. تحديث حالة حجز النشاط
            // ============================================
            public static bool UpdateActivityBookingStatus(int activityBookingID, string status)
            {
                int rowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = @"
                    UPDATE activity_bookings  
                    SET status = @status,
                        modified_date = @modified_date
                    WHERE activity_booking_id = @activity_booking_id";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@activity_booking_id", activityBookingID);
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@modified_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating activity booking status: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 12. تحديث حالة الدفع
            // ============================================
            public static bool UpdateActivityBookingPayment(int activityBookingID, string paymentStatus, decimal paidAmount)
            {
                int rowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = @"
                    UPDATE activity_bookings  
                    SET payment_status = @payment_status,
                        paid_amount = @paid_amount,
                        modified_date = @modified_date
                    WHERE activity_booking_id = @activity_booking_id";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@activity_booking_id", activityBookingID);
                    command.Parameters.AddWithValue("@payment_status", paymentStatus);
                    command.Parameters.AddWithValue("@paid_amount", paidAmount);
                    command.Parameters.AddWithValue("@modified_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating activity booking payment: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

           
            // ============================================
            // 13. جلب عدد حجوزات النشاط
            // ============================================
            public static int GetActivityBookingsCount(int? activityID = null, DateTime? date = null)
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM activity_bookings WHERE 1=1";

                if (activityID.HasValue)
                    query += " AND activity_id = @activity_id";

                if (date.HasValue)
                    query += " AND CAST(activity_date AS DATE) = @activity_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (activityID.HasValue)
                        command.Parameters.AddWithValue("@activity_id", activityID.Value);

                    if (date.HasValue)
                        command.Parameters.AddWithValue("@activity_date", date.Value.Date);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                            count = Convert.ToInt32(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting activity bookings count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 14. جلب إجمالي الإيرادات
            // ============================================
            public static decimal GetTotalRevenue(DateTime? fromDate = null, DateTime? toDate = null)
            {
                decimal totalRevenue = 0;

                string query = @"
                SELECT ISNULL(SUM(total_cost), 0) 
                FROM activity_bookings 
                WHERE status != 'cancelled'";

                if (fromDate.HasValue)
                    query += " AND activity_date >= @from_date";

                if (toDate.HasValue)
                    query += " AND activity_date <= @to_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (fromDate.HasValue)
                        command.Parameters.AddWithValue("@from_date", fromDate.Value);

                    if (toDate.HasValue)
                        command.Parameters.AddWithValue("@to_date", toDate.Value);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                            totalRevenue = Convert.ToDecimal(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting total revenue: {ex.Message}");
                    }
                }

                return totalRevenue;
            }

            // ============================================
            // 15. تحديث تفاصيل حجز النشاط
            // ============================================
            public static bool UpdateActivityBookingDetails(
                int activityBookingID,
                DateTime activityDate,
                int numberOfParticipants,
                decimal totalCost,
                string notes = null)
            {
                int rowsAffected = 0;

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = @"
                    UPDATE activity_bookings  
                    SET activity_date = @activity_date,

Me, [1/13/2026 11:34 AM]
number_of_participants = @number_of_participants,
                        total_cost = @total_cost,
                        notes = @notes,
                        modified_date = @modified_date
                    WHERE activity_booking_id = @activity_booking_id";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@activity_booking_id", activityBookingID);
                    command.Parameters.AddWithValue("@activity_date", activityDate);
                    command.Parameters.AddWithValue("@number_of_participants", numberOfParticipants);
                    command.Parameters.AddWithValue("@total_cost", totalCost);
                    command.Parameters.AddWithValue("@notes", (object)notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@modified_date", DateTime.Now);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating activity booking details: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 16. جلب أكثر الأنشطة شعبية
            // ============================================
            public static DataTable GetPopularActivities(int topCount = 10, DateTime? fromDate = null, DateTime? toDate = null)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP (@top_count) 
                    a.activity_id,
                    a.activity_name,
                    COUNT(ab.activity_booking_id) AS booking_count,
                    SUM(ab.number_of_participants) AS total_participants,
                    SUM(ab.total_cost) AS total_revenue
                FROM activities a
                LEFT JOIN activity_bookings ab ON a.activity_id = ab.activity_id
                WHERE 1=1";

                if (fromDate.HasValue)
                    query += " AND ab.activity_date >= @from_date";

                if (toDate.HasValue)
                    query += " AND ab.activity_date <= @to_date";

                query += @"
                GROUP BY a.activity_id, a.activity_name
                ORDER BY booking_count DESC, total_revenue DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@top_count", topCount);

                    if (fromDate.HasValue)
                        command.Parameters.AddWithValue("@from_date", fromDate.Value);

                    if (toDate.HasValue)
                        command.Parameters.AddWithValue("@to_date", toDate.Value);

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
                        Console.WriteLine($"Error getting popular activities: {ex.Message}");
                    }
                }

                return dt;
            }
        }
    }


