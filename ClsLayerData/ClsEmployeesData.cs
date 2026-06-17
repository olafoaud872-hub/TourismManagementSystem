using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsEmployeesData
    {
            // ============================================
            // 1. إضافة موظف جديد
            // ============================================
            public static int AddNewEmployee(
                string employeeCode,
                string fullName,
                string position,
                string department,
                DateTime hireDate,
                decimal salary,
                string phone,
                string email,
                bool isActive)
            {
                int employeeID = -1;

                string query = @"
                INSERT INTO employees 
                (employee_code, full_name, position, department, hire_date, 
                 salary, phone, email, is_active)
                VALUES
                (@employee_code, @full_name, @position, @department, @hire_date, 
                 @salary, @phone, @email, @is_active);
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_code", employeeCode);
                    command.Parameters.AddWithValue("@full_name", fullName);
                    command.Parameters.AddWithValue("@position", position);
                    command.Parameters.AddWithValue("@department", department);
                    command.Parameters.AddWithValue("@hire_date", hireDate);
                    command.Parameters.AddWithValue("@salary", salary);
                    command.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                    command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    command.Parameters.AddWithValue("@is_active", isActive);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            employeeID = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        // Log error
                        Console.WriteLine($"Error adding employee: {ex.Message}");
                        throw;
                    }
                }

                return employeeID;
            }

            // ============================================
            // 2. جلب معلومات الموظف بواسطة ID
            // ============================================
            public static bool GetEmployeeInfoByID(
                int employeeID,
                ref string employeeCode,
                ref string fullName,
                ref string position,
                ref string department,
                ref DateTime hireDate,
                ref decimal salary,
                ref string phone,
                ref string email,
                ref bool isActive)
            {
                bool isFound = false;

                string query = @"
                SELECT employee_code, full_name, position, department, hire_date, 
                       salary, phone, email, is_active
                FROM employees 
                WHERE employee_id = @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_id", employeeID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                              
                                employeeCode = (string)reader["employee_code"];
                                fullName = (string)reader["full_name"];
                                position = (string)reader["position"];
                                department = (string)reader["department"];
                                hireDate = (DateTime)reader["hire_date"];
                                salary = (decimal)reader["salary"];
                                phone = reader["phone"] == DBNull.Value ? "" : (string)reader["phone"];
                                email = reader["email"] == DBNull.Value ? "" : (string)reader["email"];
                                isActive = (bool)reader["is_active"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting employee info: {ex.Message}");
                        isFound = false;
                    }
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث بيانات الموظف
            // ============================================
            public static bool UpdateEmployee(
                int employeeID,
                string employeeCode,
                string fullName,
                string position,
                string department,
                DateTime hireDate,
                decimal salary,
                string phone,
                string email,
                bool isActive)
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE employees  
                SET employee_code = @employee_code,
                    full_name = @full_name,
                    position = @position,
                    department = @department,
                    hire_date = @hire_date,
                    salary = @salary,
                    phone = @phone,
                    email = @email,
                    is_active = @is_active
                WHERE employee_id = @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_id", employeeID);
                    command.Parameters.AddWithValue("@employee_code", employeeCode);
                    command.Parameters.AddWithValue("@full_name", fullName);
                    command.Parameters.AddWithValue("@position", position);
                    command.Parameters.AddWithValue("@department", department);
                    command.Parameters.AddWithValue("@hire_date", hireDate);
                    command.Parameters.AddWithValue("@salary", salary);
                    command.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                    command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    command.Parameters.AddWithValue("@is_active", isActive);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 4. حذف موظف
            // ============================================
            public static bool DeleteEmployee(int employeeID)
            {
                int rowsAffected = 0;

                string query = @"DELETE FROM employees WHERE employee_id = @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_id", employeeID);

                  
    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting employee: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. التحقق من وجود موظف
            // ============================================
            public static bool IsEmployeeExist(int employeeID)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM employees 
                WHERE employee_id = @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_id", employeeID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking employee: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 6. التحقق من وجود كود الموظف
            // ============================================
            public static bool IsEmployeeCodeExist(string employeeCode, int excludeEmployeeID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM employees 
                WHERE employee_code = @employee_code";

                if (excludeEmployeeID > 0)
                    query += " AND employee_id != @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_code", employeeCode);

                    if (excludeEmployeeID > 0)
                        command.Parameters.AddWithValue("@employee_id", excludeEmployeeID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking employee code: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 7. البحث عن موظف بالكود
            // ============================================
            public static DataTable FindEmployeeByCode(string employeeCode)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT employee_id, employee_code, full_name, position, department, 
                       hire_date, salary, phone, email, is_active
                FROM employees 
                WHERE employee_code LIKE @employee_code + '%'";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@employee_code", employeeCode);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding employee by code: {ex.Message}");
                    }
                }

                return dt;
            }

          
            // ============================================
            // 8. البحث عن موظف بالاسم
            // ============================================
            public static DataTable FindEmployeeByName(string name)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT employee_id, employee_code, full_name, position, department, 
                       hire_date, salary, phone, email, is_active
                FROM employees 
                WHERE full_name LIKE '%' + @name + '%'";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@name", name);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding employee by name: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 9. البحث عن موظف بالقسم
            // ============================================
            public static DataTable FindEmployeeByDepartment(string department)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT employee_id, employee_code, full_name, position, hire_date, 
                       salary, phone, email, is_active
                FROM employees 
                WHERE department = @department
                ORDER BY full_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@department", department);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding employee by department: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 10. جلب جميع الموظفين
            // ============================================
            public static DataTable GetAllEmployees()
            {
                DataTable dt = new DataTable();

                string query = @"SP_GetAllEmployees";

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
                        Console.WriteLine($"Error getting all employees: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 11. جلب الموظفين النشطين فقط
            // ============================================
            public static DataTable GetActiveEmployees()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT employee_id, employee_code, full_name, position, department, 
                       hire_date, salary, phone, email
                FROM employees 
                WHERE is_active = 1
                ORDER BY full_name";

               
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
                        Console.WriteLine($"Error getting active employees: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 12. جلب عدد الموظفين
            // ============================================
            public static int GetEmployeesCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM employees";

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
                        Console.WriteLine($"Error getting employees count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 13. جلب عدد الموظفين النشطين
            // ============================================
            public static int GetActiveEmployeesCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM employees WHERE is_active = 1";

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
                        Console.WriteLine($"Error getting active employees count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 14. جلب عدد الموظفين حسب القسم
            // ============================================
            public static DataTable GetEmployeesCountByDepartment()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT department, COUNT(*) as count
                FROM employees
                WHERE is_active = 1
                GROUP BY department
                ORDER BY department";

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
                        Console.WriteLine($"Error getting employees count by department: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 15. تحديث حالة الموظف (نشط/غير نشط)
            // ============================================
            public static bool UpdateEmployeeStatus(int employeeID, bool isActive)
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE employees  
                SET is_active = @is_active
                WHERE employee_id = @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_id", employeeID);
                    command.Parameters.AddWithValue("@is_active", isActive);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee status: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 16. تحديث راتب الموظف
            // ============================================
            public static bool UpdateEmployeeSalary(int employeeID, decimal newSalary)
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE employees  
                SET salary = @salary
                WHERE employee_id = @employee_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employee_id", employeeID);
                    command.Parameters.AddWithValue("@salary", newSalary);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee salary: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 17. جلب آخر 10 موظفين تم تعيينهم
            // ============================================
            public static DataTable GetLastHiredEmployees(int count = 10)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP(@count) 
                    employee_id, employee_code, full_name, position, department, 
                    hire_date, salary, is_active
                FROM employees 
                ORDER BY hire_date DESC";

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
                        Console.WriteLine($"Error getting last hired employees: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 18. البحث المتقدم في الموظفين
            // ============================================
            public static DataTable AdvancedEmployeeSearch(
                string employeeCode = "",
                string name = "",
                string position = "",
                string department = "",
                bool? isActive = null,
                DateTime? fromHireDate = null,
                DateTime? toHireDate = null)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT employee_id, employee_code, full_name, position, department, 
                       hire_date, salary, phone, email, is_active
                FROM employees 
                WHERE 1 = 1";

                
                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(employeeCode))
                    {
                        command.CommandText += " AND employee_code LIKE @employee_code + '%'";
                        command.Parameters.AddWithValue("@employee_code", employeeCode);
                    }

                    if (!string.IsNullOrEmpty(name))
                    {
                        command.CommandText += " AND full_name LIKE '%' + @name + '%'";
                        command.Parameters.AddWithValue("@name", name);
                    }

                    if (!string.IsNullOrEmpty(position))
                    {
                        command.CommandText += " AND position LIKE '%' + @position + '%'";
                        command.Parameters.AddWithValue("@position", position);
                    }

                    if (!string.IsNullOrEmpty(department))
                    {
                        command.CommandText += " AND department = @department";
                        command.Parameters.AddWithValue("@department", department);
                    }

                    if (isActive.HasValue)
                    {
                        command.CommandText += " AND is_active = @is_active";
                        command.Parameters.AddWithValue("@is_active", isActive.Value);
                    }

                    if (fromHireDate.HasValue)
                    {
                        command.CommandText += " AND hire_date >= @from_hire_date";
                        command.Parameters.AddWithValue("@from_hire_date", fromHireDate.Value);
                    }

                    if (toHireDate.HasValue)
                    {
                        command.CommandText += " AND hire_date <= @to_hire_date";
                        command.Parameters.AddWithValue("@to_hire_date", toHireDate.Value);
                    }

                    command.CommandText += " ORDER BY full_name";

                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in advanced employee search: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 19. جلب الموظفين حسب المنصب
            // ============================================
            public static DataTable GetEmployeesByPosition(string position)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT employee_id, employee_code, full_name, department, 
                       hire_date, salary, phone, email
                FROM employees 
                WHERE position = @position AND is_active = 1
                ORDER BY full_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@position", position);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting employees by position: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 20. جلب إجمالي الرواتب
            // ============================================
            public static decimal GetTotalSalaries()
            {
                decimal total = 0;

                string query = "SELECT SUM(salary) FROM employees WHERE is_active = 1";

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
                        Console.WriteLine($"Error getting total salaries: {ex.Message}");
                    }
                }

                return total;
            }
        }
    }


