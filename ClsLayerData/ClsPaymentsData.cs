using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsPaymentsData
    {


        
          // ============================================
            // 1. إضافة دفع جديد
            // ============================================
            public static int AddNewPayment(
                int bookingID,
                DateTime paymentDate,
                decimal amount,
                string paymentMethod,
                string receiptNumber,
                int? collectedBy,
                string notes = "")
            {
                int paymentID = -1;

                string query = @"
                INSERT INTO payments 
                (booking_id, payment_date, amount, payment_method, 
                 receipt_number, collected_by, notes, created_date)
                VALUES
                (@booking_id, @payment_date, @amount, @payment_method, 
                 @receipt_number, @collected_by, @notes, GETDATE());
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@booking_id", bookingID);
                    command.Parameters.AddWithValue("@payment_date", paymentDate);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@payment_method", paymentMethod);
                    command.Parameters.AddWithValue("@receipt_number", string.IsNullOrEmpty(receiptNumber) ? (object)DBNull.Value : receiptNumber);
                    command.Parameters.AddWithValue("@collected_by", collectedBy.HasValue ? (object)collectedBy.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            paymentID = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        // Log error
                        Console.WriteLine($"Error adding payment: {ex.Message}");
                        throw;
                    }
                }

                return paymentID;
            }

        public static int GetYearlyRevenue()
        {

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {

                SqlCommand command = new SqlCommand("select dbo.GetYearlyRevenue()", connection);
                connection.Open();
                return command.ExecuteNonQuery();

            }

        }

            // ============================================
            // 2. جلب معلومات الدفع بواسطة ID
            // ============================================
            public static bool GetPaymentInfoByID(
                int paymentID,
                ref int bookingID,
                ref DateTime paymentDate,
                ref decimal amount,
                ref string paymentMethod,
                ref string receiptNumber,
                ref int? collectedBy,
                ref string notes,
                ref DateTime createdDate)
            {
                bool isFound = false;

                string query = @"
                SELECT booking_id, payment_date, amount, payment_method, 
                       receipt_number, collected_by, notes, created_date
                FROM payments 
                WHERE payment_id = @payment_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@payment_id", paymentID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                                bookingID = (int)reader["booking_id"];

                                
                               paymentDate = (DateTime)reader["payment_date"];
                                amount = (decimal)reader["amount"];
                                paymentMethod = (string)reader["payment_method"];
                                receiptNumber = reader["receipt_number"] == DBNull.Value ? "" : (string)reader["receipt_number"];
                                collectedBy = reader["collected_by"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["collected_by"]);
                                notes = reader["notes"] == DBNull.Value ? "" : (string)reader["notes"];
                                createdDate = (DateTime)reader["created_date"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting payment info: {ex.Message}");
                        isFound = false;
                    }
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث بيانات الدفع
            // ============================================
            public static bool UpdatePayment(
                int paymentID,
                int bookingID,
                DateTime paymentDate,
                decimal amount,
                string paymentMethod,
                string receiptNumber,
                int? collectedBy,
                string notes = "")
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE payments  
                SET booking_id = @booking_id,
                    payment_date = @payment_date,
                    amount = @amount,
                    payment_method = @payment_method,
                    receipt_number = @receipt_number,
                    collected_by = @collected_by,
                    notes = @notes
                WHERE payment_id = @payment_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@payment_id", paymentID);
                    command.Parameters.AddWithValue("@booking_id", bookingID);
                    command.Parameters.AddWithValue("@payment_date", paymentDate);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@payment_method", paymentMethod);
                    command.Parameters.AddWithValue("@receipt_number", string.IsNullOrEmpty(receiptNumber) ? (object)DBNull.Value : receiptNumber);
                    command.Parameters.AddWithValue("@collected_by", collectedBy.HasValue ? (object)collectedBy.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating payment: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 4. حذف دفع
            // ============================================
            public static bool DeletePayment(int paymentID)
            {
                int rowsAffected = 0;

                string query = @"DELETE FROM payments WHERE payment_id = @payment_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@payment_id", paymentID);

                 
    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting payment: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. التحقق من وجود دفع
            // ============================================
            public static bool IsPaymentExist(int paymentID)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM payments 
                WHERE payment_id = @payment_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@payment_id", paymentID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking payment: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 6. التحقق من وجود رقم الإيصال
            // ============================================
            public static bool IsReceiptNumberExist(string receiptNumber, int excludePaymentID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM payments 
                WHERE receipt_number = @receipt_number";

                if (excludePaymentID > 0)
                    query += " AND payment_id != @payment_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@receipt_number", receiptNumber);

                    if (excludePaymentID > 0)
                        command.Parameters.AddWithValue("@payment_id", excludePaymentID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking receipt number: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 7. جلب جميع المدفوعات للحجز
            // ============================================
            public static DataTable GetPaymentsByBooking(int bookingID)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.payment_date, p.amount, p.payment_method, 
                       p.receipt_number, p.collected_by, p.notes, p.created_date,
                       e.full_name as collected_by_name, e.position
                FROM payments p
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                WHERE p.booking_id = @booking_id
                ORDER BY p.payment_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@booking_id", bookingID);

                    
    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting payments by booking: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 8. جلب إجمالي المدفوعات للحجز
            // ============================================
            public static decimal GetTotalPaymentsForBooking(int bookingID)
            {
                decimal total = 0;

                string query = @"
                SELECT ISNULL(SUM(amount), 0) 
                FROM payments 
                WHERE booking_id = @booking_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@booking_id", bookingID);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            total = Convert.ToDecimal(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting total payments for booking: {ex.Message}");
                    }
                }

                return total;
            }

            // ============================================
            // 9. البحث عن دفع برقم الإيصال
            // ============================================
            public static DataTable FindPaymentByReceiptNumber(string receiptNumber)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.booking_id, p.payment_date, p.amount, 
                       p.payment_method, p.receipt_number, p.collected_by,
                       p.created_date, p.notes,
                       b.total_cost, b.paid_amount, b.remaining_amount,
                       c.full_name as customer_name, c.phone as customer_phone,
                       e.full_name as collected_by_name
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                WHERE p.receipt_number LIKE @receipt_number + '%'
                ORDER BY p.payment_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@receipt_number", receiptNumber);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding payment by receipt number: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 10. جلب جميع المدفوعات
            // ============================================
            public static DataTable GetAllPayments()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.booking_id, p.payment_date, p.amount, 
                       p.payment_method, p.receipt_number, p.collected_by,
                       p.created_date,
                       c.full_name as customer_name, c.phone as customer_phone,


e.full_name as collected_by_name,
                       b.total_cost, b.paid_amount, b.remaining_amount
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                ORDER BY p.payment_date DESC";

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
                        Console.WriteLine($"Error getting all payments: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 11. جلب المدفوعات حسب التاريخ
            // ============================================
            public static DataTable GetPaymentsByDateRange(DateTime fromDate, DateTime toDate)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.booking_id, p.payment_date, p.amount, 
                       p.payment_method, p.receipt_number,
                       c.full_name as customer_name,
                       e.full_name as collected_by_name
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                WHERE p.payment_date BETWEEN @from_date AND @to_date
                ORDER BY p.payment_date";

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
                        Console.WriteLine($"Error getting payments by date range: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 12. جلب المدفوعات حسب طريقة الدفع
            // ============================================
            public static DataTable GetPaymentsByPaymentMethod(string paymentMethod)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.booking_id, p.payment_date, p.amount, 
                       p.receipt_number, p.collected_by,
                       c.full_name as customer_name,
                       e.full_name as collected_by_name
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                WHERE p.payment_method = @payment_method
                ORDER BY p.payment_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@payment_method", paymentMethod);

               
    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting payments by payment method: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 13. جلب المدفوعات حسب الموظف المحصل
            // ============================================
            public static DataTable GetPaymentsByCollector(int collectedBy)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.booking_id, p.payment_date, p.amount, 
                       p.payment_method, p.receipt_number,
                       c.full_name as customer_name, c.phone as customer_phone,
                       b.total_cost, b.paid_amount, b.remaining_amount
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                WHERE p.collected_by = @collected_by
                ORDER BY p.payment_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@collected_by", collectedBy);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting payments by collector: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 14. جلب عدد المدفوعات
            // ============================================
            public static int GetPaymentsCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM payments";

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
                        Console.WriteLine($"Error getting payments count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 15. جلب إجمالي المدفوعات
            // ============================================
            public static decimal GetTotalPayments()
            {
                decimal total = 0;

                string query = "SELECT ISNULL(SUM(amount), 0) FROM payments";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            total = Convert.ToDecimal(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting total payments: {ex.Message}");
                    }
                }

                return total;
            }

            // ============================================
            // 16. جلب إجمالي المدفوعات حسب اليوم
            // ============================================
            public static DataTable GetDailyPaymentsSummary(DateTime date)
            {
                DataTable dt = new DataTable();

               
            string query = @"
                SELECT 
                    payment_method,
                    COUNT(*) as count,
                    SUM(amount) as total_amount
                FROM payments
                WHERE CAST(payment_date AS DATE) = @payment_date
                GROUP BY payment_method
                ORDER BY total_amount DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@payment_date", date.Date);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting daily payments summary: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 17. جلب إجمالي المدفوعات حسب الشهر
            // ============================================
            public static DataTable GetMonthlyPaymentsSummary(int year, int month)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    DAY(payment_date) as day,
                    COUNT(*) as count,
                    SUM(amount) as total_amount
                FROM payments
                WHERE YEAR(payment_date) = @year AND MONTH(payment_date) = @month
                GROUP BY DAY(payment_date)
                ORDER BY day";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@year", year);
                    command.Parameters.AddWithValue("@month", month);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting monthly payments summary: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 18. جلب إحصائيات المدفوعات
            // ============================================
            public static DataTable GetPaymentStatistics()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    'إجمالي المدفوعات' as item, ISNULL(SUM(amount), 0) as value FROM payments
                UNION ALL
                SELECT 
                    'متوسط المدفوعات' as item, ISNULL(AVG(amount), 0) as value FROM payments
                UNION ALL
                SELECT 
                    'عدد المدفوعات' as item, COUNT(*) as value FROM payments
                UNION ALL
                SELECT 
                    'أعلى دفعة' as item, ISNULL(MAX(amount), 0) as value FROM payments
                UNION ALL
                SELECT 
                    'أقل دفعة' as item, ISNULL(MIN(amount), 0) as value FROM payments
                UNION ALL
                SELECT 
                    'عدد الحجوزات المدفوعة' as item, COUNT(DISTINCT booking_id) as value FROM payments";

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
                        Console.WriteLine($"Error getting payment statistics: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 19. جلب المدفوعات حسب طريقة الدفع (إحصائية)
            // ============================================
            public static DataTable GetPaymentMethodStatistics()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    payment_method,
                    COUNT(*) as count,
                    SUM(amount) as total_amount,
                    ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM payments), 2) as percentage
                FROM payments
                GROUP BY payment_method
                ORDER BY total_amount DESC";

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
                        Console.WriteLine($"Error getting payment method statistics: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 20. جلب آخر 10 مدفوعات
            // ============================================
            public static DataTable GetLastPayments(int count = 10)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP(@count) 
                    p.payment_id, p.booking_id, p.payment_date, p.amount, 
                    p.payment_method, p.receipt_number,
                    c.full_name as customer_name,
                    e.full_name as collected_by_name
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                ORDER BY p.created_date DESC";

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
                        Console.WriteLine($"Error getting last payments: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 21. البحث المتقدم في المدفوعات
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
                DataTable dt = new DataTable();

                string query = @"
                SELECT p.payment_id, p.booking_id, p.payment_date, p.amount, 
                       p.payment_method, p.receipt_number, p.collected_by,
                       p.created_date,
                       c.full_name as customer_name, c.phone as customer_phone,
                       e.full_name as collected_by_name,
                       b.total_cost, b.paid_amount, b.remaining_amount
                FROM payments p
                INNER JOIN bookings b ON p.booking_id = b.booking_id
                INNER JOIN customers c ON b.customer_id = c.customer_id
                LEFT JOIN employees e ON p.collected_by = e.employee_id
                WHERE 1 = 1";

    using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (bookingID.HasValue)
                    {
                        command.CommandText += " AND p.booking_id = @booking_id";
                        command.Parameters.AddWithValue("@booking_id", bookingID.Value);
                    }

                    if (!string.IsNullOrEmpty(receiptNumber))
                    {
                        command.CommandText += " AND p.receipt_number LIKE '%' + @receipt_number + '%'";
                        command.Parameters.AddWithValue("@receipt_number", receiptNumber);
                    }

                    if (!string.IsNullOrEmpty(customerName))
                    {
                        command.CommandText += " AND c.full_name LIKE '%' + @customer_name + '%'";
                        command.Parameters.AddWithValue("@customer_name", customerName);
                    }

                    if (!string.IsNullOrEmpty(paymentMethod))
                    {
                        command.CommandText += " AND p.payment_method = @payment_method";
                        command.Parameters.AddWithValue("@payment_method", paymentMethod);
                    }

                    if (collectedBy.HasValue)
                    {
                        command.CommandText += " AND p.collected_by = @collected_by";
                        command.Parameters.AddWithValue("@collected_by", collectedBy.Value);
                    }

                    if (fromDate.HasValue)
                    {
                        command.CommandText += " AND p.payment_date >= @from_date";
                        command.Parameters.AddWithValue("@from_date", fromDate.Value);
                    }

                    if (toDate.HasValue)
                    {
                        command.CommandText += " AND p.payment_date <= @to_date";
                        command.Parameters.AddWithValue("@to_date", toDate.Value);
                    }

                    if (minAmount.HasValue)
                    {
                        command.CommandText += " AND p.amount >= @min_amount";
                        command.Parameters.AddWithValue("@min_amount", minAmount.Value);
                    }

                    if (maxAmount.HasValue)
                    {
                        command.CommandText += " AND p.amount <= @max_amount";
                        command.Parameters.AddWithValue("@max_amount", maxAmount.Value);
                    }

                    command.CommandText += " ORDER BY p.payment_date DESC";

                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in advanced payment search: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 22. تحديث المبلغ المدفوع في الحجز
            // ============================================
            public static bool UpdateBookingPaymentAmount(int bookingID)
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE bookings
                SET paid_amount = (
                    SELECT ISNULL(SUM(amount), 0)
                    FROM payments
                    WHERE booking_id = @booking_id
                ),
                remaining_amount = total_cost - (
                    SELECT ISNULL(SUM(amount), 0)
                    FROM payments
                    WHERE booking_id = @booking_id
                )
                WHERE booking_id = @booking_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@booking_id", bookingID);

                  
    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating booking payment amount: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 23. جلب إجمالي المدفوعات اليوم
            // ============================================
            public static decimal GetTodayTotalPayments()
            {
                decimal total = 0;

                string query = @"
                SELECT ISNULL(SUM(amount), 0)
                FROM payments
                WHERE CAST(payment_date AS DATE) = CAST(GETDATE() AS DATE)";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            total = Convert.ToDecimal(result);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting today's total payments: {ex.Message}");
                    }
                }

                return total;
            }

            // ============================================
            // 24. جلب عدد المدفوعات اليوم
            // ============================================
            public static int GetTodayPaymentsCount()
            {
                int count = 0;

                string query = @"
                SELECT COUNT(*)
                FROM payments
                WHERE CAST(payment_date AS DATE) = CAST(GETDATE() AS DATE)";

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
                        Console.WriteLine($"Error getting today's payments count: {ex.Message}");
                    }
                }

                return count;
            }
        }
    }


