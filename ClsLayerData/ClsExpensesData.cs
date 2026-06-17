using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsExpensesData
    {

      
            // ============================================
            // 1. إضافة مصروف جديد
            // ============================================
            public static int AddNewExpense(
                DateTime expenseDate,
                string category,
                string description,
                decimal amount,
                string paymentMethod,
                string receiptNumber,
                int? tripID,
                int? approvedBy,
                string notes = "")
            {
                int expenseID = -1;

                string query = @"
                INSERT INTO expenses 
                (expense_date, category, description, amount, payment_method, 
                 receipt_number, trip_id, approved_by, notes, created_date)
                VALUES
                (@expense_date, @category, @description, @amount, @payment_method, 
                 @receipt_number, @trip_id, @approved_by, @notes, GETDATE());
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@expense_date", expenseDate);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@payment_method", paymentMethod);
                    command.Parameters.AddWithValue("@receipt_number", string.IsNullOrEmpty(receiptNumber) ? (object)DBNull.Value : receiptNumber);
                    command.Parameters.AddWithValue("@trip_id", tripID.HasValue ? (object)tripID.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@approved_by", approvedBy.HasValue ? (object)approvedBy.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            expenseID = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        // Log error
                        Console.WriteLine($"Error adding expense: {ex.Message}");
                        throw;
                    }
                }

                return expenseID;
            }

            // ============================================
            // 2. جلب معلومات المصروف بواسطة ID
            // ============================================
            public static bool GetExpenseInfoByID(
                int expenseID,
                ref DateTime expenseDate,
                ref string category,
                ref string description,
                ref decimal amount,
                ref string paymentMethod,
                ref string receiptNumber,
                ref int? tripID,
                ref int? approvedBy,
                ref string notes,
                ref DateTime createdDate)
            {
                bool isFound = false;

                string query = @"
                SELECT expense_date, category, description, amount, payment_method, 
                       receipt_number, trip_id, approved_by, notes, created_date
                FROM expenses 
                WHERE expense_id = @expense_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@expense_id", expenseID);
                            
                try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                                expenseDate = (DateTime)reader["expense_date"];
                                category = (string)reader["category"];
                                description = (string)reader["description"];
                                amount = (decimal)reader["amount"];
                                paymentMethod = (string)reader["payment_method"];
                                receiptNumber = reader["receipt_number"] == DBNull.Value ? "" : (string)reader["receipt_number"];
                                tripID = reader["trip_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["trip_id"]);
                                approvedBy = reader["approved_by"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["approved_by"]);
                                notes = reader["notes"] == DBNull.Value ? "" : (string)reader["notes"];
                                createdDate = (DateTime)reader["created_date"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting expense info: {ex.Message}");
                        isFound = false;
                    }
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث بيانات المصروف
            // ============================================
            public static bool UpdateExpense(
                int expenseID,
                DateTime expenseDate,
                string category,
                string description,
                decimal amount,
                string paymentMethod,
                string receiptNumber,
                int? tripID,
                int? approvedBy,
                string notes = "")
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE expenses  
                SET expense_date = @expense_date,
                    category = @category,
                    description = @description,
                    amount = @amount,
                    payment_method = @payment_method,
                    receipt_number = @receipt_number,
                    trip_id = @trip_id,
                    approved_by = @approved_by,
                    notes = @notes
                WHERE expense_id = @expense_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@expense_id", expenseID);
                    command.Parameters.AddWithValue("@expense_date", expenseDate);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@payment_method", paymentMethod);
                    command.Parameters.AddWithValue("@receipt_number", string.IsNullOrEmpty(receiptNumber) ? (object)DBNull.Value : receiptNumber);
                    command.Parameters.AddWithValue("@trip_id", tripID.HasValue ? (object)tripID.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@approved_by", approvedBy.HasValue ? (object)approvedBy.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating expense: {ex.Message}");
                        return false;
                    }
                }

              return (rowsAffected > 0);
            }

            // ============================================
            // 4. حذف مصروف
            // ============================================
            public static bool DeleteExpense(int expenseID)
            {
                int rowsAffected = 0;

                string query = @"DELETE FROM expenses WHERE expense_id = @expense_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@expense_id", expenseID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting expense: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. التحقق من وجود مصروف
            // ============================================
            public static bool IsExpenseExist(int expenseID)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM expenses 
                WHERE expense_id = @expense_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@expense_id", expenseID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking expense: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 6. التحقق من وجود رقم الإيصال
            // ============================================
            public static bool IsReceiptNumberExist(string receiptNumber, int excludeExpenseID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM expenses 
                WHERE receipt_number = @receipt_number";

                if (excludeExpenseID > 0)
                    query += " AND expense_id != @expense_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@receipt_number", receiptNumber);

                    if (excludeExpenseID > 0)
                        command.Parameters.AddWithValue("@expense_id", excludeExpenseID);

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
            // 7. البحث عن مصروف برقم الإيصال
            // ============================================
            public static DataTable FindExpenseByReceiptNumber(string receiptNumber)
            {
                DataTable dt = new DataTable();

               
            string query = @"
                SELECT e.expense_id, e.expense_date, e.category, e.description, 
                       e.amount, e.payment_method, e.receipt_number, e.trip_id,
                       e.approved_by, e.notes, e.created_date,
                       t.trip_name, t.destination,
                       a.full_name as approved_by_name
                FROM expenses e
                LEFT JOIN trips t ON e.trip_id = t.trip_id
                LEFT JOIN employees a ON e.approved_by = a.employee_id
                WHERE e.receipt_number LIKE @receipt_number + '%'";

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
                        Console.WriteLine($"Error finding expense by receipt number: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 8. البحث عن مصروف بالوصف
            // ============================================
            public static DataTable FindExpenseByDescription(string description)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT expense_id, expense_date, category, description, amount, 
                       payment_method, receipt_number, created_date
                FROM expenses 
                WHERE description LIKE '%' + @description + '%'
                ORDER BY expense_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@description", description);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding expense by description: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 9. جلب جميع المصروفات
            // ============================================
            public static DataTable GetAllExpenses()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT e.expense_id, e.expense_date, e.category, e.description, 
                       e.amount, e.payment_method, e.receipt_number, e.trip_id,
                       e.approved_by, e.notes, e.created_date,
                       t.trip_name, t.destination,
                       a.full_name as approved_by_name
                FROM expenses e
                LEFT JOIN trips t ON e.trip_id = t.trip_id
                LEFT JOIN employees a ON e.approved_by = a.employee_id
                ORDER BY e.expense_date DESC";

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
                        Console.WriteLine($"Error getting all expenses: {ex.Message}");
                    }
                }

                return dt;
            }

           
            // ============================================
            // 10. جلب المصروفات حسب الفئة
            // ============================================
            public static DataTable GetExpensesByCategory(string category)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT expense_id, expense_date, description, amount, 
                       payment_method, receipt_number, created_date
                FROM expenses 
                WHERE category = @category
                ORDER BY expense_date DESC";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@category", category);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting expenses by category: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 11. جلب المصروفات حسب التاريخ
            // ============================================
            public static DataTable GetExpensesByDateRange(DateTime fromDate, DateTime toDate)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT e.expense_id, e.expense_date, e.category, e.description, 
                       e.amount, e.payment_method, e.receipt_number,
                       a.full_name as approved_by_name
                FROM expenses e
                LEFT JOIN employees a ON e.approved_by = a.employee_id
                WHERE e.expense_date BETWEEN @from_date AND @to_date
                ORDER BY e.expense_date";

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
                        Console.WriteLine($"Error getting expenses by date range: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 12. جلب المصروفات حسب الرحلة
            // ============================================
            public static DataTable GetExpensesByTrip(int tripID)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT e.expense_id, e.expense_date, e.category, e.description, 
                       e.amount, e.payment_method, e.receipt_number,
                       a.full_name as approved_by_name
                FROM expenses e
                LEFT JOIN employees a ON e.approved_by = a.employee_id
                WHERE e.trip_id = @trip_id
                ORDER BY e.expense_date";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@trip_id", tripID);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting expenses by trip: {ex.Message}");
                    }
                }

                return dt;
            }

          
            // ============================================
            // 13. جلب عدد المصروفات
            // ============================================
            public static int GetExpensesCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM expenses";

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
                        Console.WriteLine($"Error getting expenses count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 14. جلب إجمالي المصروفات
            // ============================================
            public static decimal GetTotalExpenses()
            {
                decimal total = 0;

                string query = "SELECT SUM(amount) FROM expenses";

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
                        Console.WriteLine($"Error getting total expenses: {ex.Message}");
                    }
                }

                return total;
            }

            // ============================================
            // 15. جلب إجمالي المصروفات حسب الفئة
            // ============================================
            public static DataTable GetTotalExpensesByCategory()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT category, COUNT(*) as count, SUM(amount) as total_amount
                FROM expenses
                GROUP BY category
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
                        Console.WriteLine($"Error getting total expenses by category: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 16. جلب إجمالي المصروفات حسب الشهر
            // ============================================
            public static DataTable GetMonthlyExpenses(int year)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT MONTH(expense_date) as month, 
                       SUM(amount) as total_amount,
                       COUNT(*) as count
                FROM expenses
                WHERE YEAR(expense_date) = @year
                GROUP BY MONTH(expense_date)
                ORDER BY month";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@year", year);

                    
    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting monthly expenses: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 17. جلب المصروفات المعتمدة
            // ============================================
            public static DataTable GetApprovedExpenses()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT e.expense_id, e.expense_date, e.category, e.description, 
                       e.amount, e.payment_method, e.receipt_number,
                       a.full_name as approved_by_name, a.position
                FROM expenses e
                INNER JOIN employees a ON e.approved_by = a.employee_id
                ORDER BY e.expense_date DESC";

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
                        Console.WriteLine($"Error getting approved expenses: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 18. جلب المصروفات غير المعتمدة
            // ============================================
            public static DataTable GetUnapprovedExpenses()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT expense_id, expense_date, category, description, 
                       amount, payment_method, receipt_number, created_date
                FROM expenses 
                WHERE approved_by IS NULL
                ORDER BY expense_date DESC";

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
                        Console.WriteLine($"Error getting unapproved expenses: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 19. تحديث اعتماد المصروف
            // ============================================
            public static bool ApproveExpense(int expenseID, int approvedByEmployeeID)
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE expenses  
                SET approved_by = @approved_by
                WHERE expense_id = @expense_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@expense_id", expenseID);
                    command.Parameters.AddWithValue("@approved_by", approvedByEmployeeID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error approving expense: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

           
            // ============================================
            // 20. جلب آخر 10 مصروفات
            // ============================================
            public static DataTable GetLastExpenses(int count = 10)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP(@count) 
                    expense_id, expense_date, category, description, 
                    amount, payment_method, receipt_number,
                    CASE WHEN approved_by IS NOT NULL THEN 'معتمد' ELSE 'غير معتمد' END as status
                FROM expenses 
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
                        Console.WriteLine($"Error getting last expenses: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 21. البحث المتقدم في المصروفات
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
                DataTable dt = new DataTable();

                string query = @"
                SELECT e.expense_id, e.expense_date, e.category, e.description, 
                       e.amount, e.payment_method, e.receipt_number, e.trip_id,
                       e.approved_by, e.created_date,
                       t.trip_name,
                       a.full_name as approved_by_name
                FROM expenses e
                LEFT JOIN trips t ON e.trip_id = t.trip_id
                LEFT JOIN employees a ON e.approved_by = a.employee_id
                WHERE 1 = 1";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(category))
                    {
                        command.CommandText += " AND e.category = @category";
                        command.Parameters.AddWithValue("@category", category);
                    }

                    if (!string.IsNullOrEmpty(description))
                    {
                        command.CommandText += " AND e.description LIKE '%' + @description + '%'";
                        command.Parameters.AddWithValue("@description", description);
                    }

                    if (!string.IsNullOrEmpty(receiptNumber))
                    {
                        command.CommandText += " AND e.receipt_number LIKE '%' + @receipt_number + '%'";
                        command.Parameters.AddWithValue("@receipt_number", receiptNumber);
                    }

                    if (tripID.HasValue)
                    {
                        command.CommandText += " AND e.trip_id = @trip_id";
                        command.Parameters.AddWithValue("@trip_id", tripID.Value);
                    }

                    if (approvedBy.HasValue)
                    {
                        command.CommandText += " AND e.approved_by = @approved_by";
                        command.Parameters.AddWithValue("@approved_by", approvedBy.Value);
                    }

                    if (fromDate.HasValue)
                    {
                        command.CommandText += " AND e.expense_date >= @from_date";
                        command.Parameters.AddWithValue("@from_date", fromDate.Value);
                    }

                 
                    if (toDate.HasValue)
                    {
                        command.CommandText += " AND e.expense_date <= @to_date";
                        command.Parameters.AddWithValue("@to_date", toDate.Value);
                    }

                    if (minAmount.HasValue)
                    {
                        command.CommandText += " AND e.amount >= @min_amount";
                        command.Parameters.AddWithValue("@min_amount", minAmount.Value);
                    }

                    if (maxAmount.HasValue)
                    {
                        command.CommandText += " AND e.amount <= @max_amount";
                        command.Parameters.AddWithValue("@max_amount", maxAmount.Value);
                    }

                    command.CommandText += " ORDER BY e.expense_date DESC";

                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in advanced expense search: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 22. جلب إحصائيات المصروفات
            // ============================================
            public static DataTable GetExpenseStatistics()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    'إجمالي المصروفات' as item, SUM(amount) as value FROM expenses
                UNION ALL
                SELECT 
                    'متوسط المصروفات' as item, AVG(amount) as value FROM expenses
                UNION ALL
                SELECT 
                    'عدد المصروفات' as item, COUNT(*) as value FROM expenses
                UNION ALL
                SELECT 
                    'أعلى مصروف' as item, MAX(amount) as value FROM expenses
                UNION ALL
                SELECT 
                    'أقل مصروف' as item, MIN(amount) as value FROM expenses";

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
                        Console.WriteLine($"Error getting expense statistics: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 23. جلب المصروفات حسب طريقة الدفع
            // ============================================
            public static DataTable GetExpensesByPaymentMethod()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT payment_method, COUNT(*) as count, SUM(amount) as total_amount
                FROM expenses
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
                        Console.WriteLine($"Error getting expenses by payment method: {ex.Message}");
                    }
                }

                return dt;
            }
        }
    }

