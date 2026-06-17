using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsSuppliersData
    {

      
            // ============================================
            // 1. إضافة مورد جديد
            // ============================================
            public static int AddNewSupplier(
                string supplierName,
                string contactPerson,
                string phone,
                string email,
                string serviceType,
                string bankAccount,
                string taxRecord,
                string notes = "")
            {
                int supplierID = -1;

                string query = @"
                INSERT INTO suppliers 
                (supplier_name, contact_person, phone, email, service_type, 
                 bank_account, tax_record, notes, created_date, is_active)
                VALUES
                (@supplier_name, @contact_person, @phone, @email, @service_type, 
                 @bank_account, @tax_record, @notes, GETDATE(), 1);
                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_name", supplierName);
                    command.Parameters.AddWithValue("@contact_person", string.IsNullOrEmpty(contactPerson) ? (object)DBNull.Value : contactPerson);
                    command.Parameters.AddWithValue("@phone", phone);
                    command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    command.Parameters.AddWithValue("@service_type", serviceType);
                    command.Parameters.AddWithValue("@bank_account", string.IsNullOrEmpty(bankAccount) ? (object)DBNull.Value : bankAccount);
                    command.Parameters.AddWithValue("@tax_record", string.IsNullOrEmpty(taxRecord) ? (object)DBNull.Value : taxRecord);
                    command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            supplierID = Convert.ToInt32(result);
                    }
                    catch (SqlException ex)
                    {
                        Console.WriteLine($"Error adding supplier: {ex.Message}");
                        throw;
                    }
                }

                return supplierID;
            }

            // ============================================
            // 2. جلب معلومات المورد بواسطة ID
            // ============================================
            public static bool GetSupplierInfoByID(
                int supplierID,
                ref string supplierName,
                ref string contactPerson,
                ref string phone,
                ref string email,
                ref string serviceType,
                ref string bankAccount,
                ref string taxRecord,
                ref string notes,
                ref bool isActive ,
                ref  DateTime CreatedDate


               )
            {
                bool isFound = false;

                string query = @"
                SELECT supplier_name, contact_person, phone, email, service_type, 
                       bank_account, tax_record, notes,IsActive,CreatedDate
                FROM suppliers 
                WHERE supplier_id = @supplier_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_id", supplierID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;

                             
                                supplierName = (string)reader["supplier_name"];
                                contactPerson = reader["contact_person"] == DBNull.Value ? "" : (string)reader["contact_person"];
                                phone = (string)reader["phone"];
                                email = reader["email"] == DBNull.Value ? "" : (string)reader["email"];
                                serviceType = (string)reader["service_type"];
                                bankAccount = reader["bank_account"] == DBNull.Value ? "" : (string)reader["bank_account"];
                                taxRecord = reader["tax_record"] == DBNull.Value ? "" : (string)reader["tax_record"];
                                notes = reader["notes"] == DBNull.Value ? "" : (string)reader["notes"];
                                isActive = (bool)reader["IsActive"];
                            CreatedDate = (DateTime)reader["CreatedDate"];
                        }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error getting supplier info: {ex.Message}");
                        isFound = false;
                    }
                }

                return isFound;
            }

            // ============================================
            // 3. تحديث بيانات المورد
            // ============================================
            public static bool UpdateSupplier(
                int supplierID,
                string supplierName,
                string contactPerson,
                string phone,
                string email,
                string serviceType,
                string bankAccount,
                string taxRecord,
                string notes = "")
            {
                int rowsAffected = 0;

                string query = @"
                UPDATE suppliers  
                SET supplier_name = @supplier_name,
                    contact_person = @contact_person,
                    phone = @phone,
                    email = @email,
                    service_type = @service_type,
                    bank_account = @bank_account,
                    tax_record = @tax_record,
                    notes = @notes
                WHERE supplier_id = @supplier_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_id", supplierID);
                    command.Parameters.AddWithValue("@supplier_name", supplierName);
                    command.Parameters.AddWithValue("@contact_person", string.IsNullOrEmpty(contactPerson) ? (object)DBNull.Value : contactPerson);
                    command.Parameters.AddWithValue("@phone", phone);
                    command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    command.Parameters.AddWithValue("@service_type", serviceType);
                    command.Parameters.AddWithValue("@bank_account", string.IsNullOrEmpty(bankAccount) ? (object)DBNull.Value : bankAccount);
                    command.Parameters.AddWithValue("@tax_record", string.IsNullOrEmpty(taxRecord) ? (object)DBNull.Value : taxRecord);
                    command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating supplier: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 4. تحديث حالة المورد (نشط/غير نشط)
            // ============================================
            public static bool UpdateSupplierStatus(int supplierID, bool isActive)
            {
                int rowsAffected = 0;

               
    string query = @"
                UPDATE suppliers  
                SET is_active = @is_active
                WHERE supplier_id = @supplier_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_id", supplierID);
                    command.Parameters.AddWithValue("@is_active", isActive);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating supplier status: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 5. حذف مورد
            // ============================================
            public static bool DeleteSupplier(int supplierID)
            {
                int rowsAffected = 0;

                string query = @"DELETE FROM suppliers WHERE supplier_id = @supplier_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_id", supplierID);

                    try
                    {
                        connection.Open();
                        rowsAffected = command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting supplier: {ex.Message}");
                        return false;
                    }
                }

                return (rowsAffected > 0);
            }

            // ============================================
            // 6. التحقق من وجود مورد
            // ============================================
            public static bool IsSupplierExist(int supplierID)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM suppliers 
                WHERE supplier_id = @supplier_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_id", supplierID);

                    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking supplier: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 7. التحقق من وجود اسم المورد
            // ============================================
            public static bool IsSupplierNameExist(string supplierName, int excludeSupplierID = -1)
            {
                bool exists = false;

                string query = @"
                SELECT COUNT(*) 
                FROM suppliers 
                WHERE supplier_name = @supplier_name";

                if (excludeSupplierID > 0)
                    query += " AND supplier_id != @supplier_id";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplier_name", supplierName);

                    if (excludeSupplierID > 0)
                        command.Parameters.AddWithValue("@supplier_id", excludeSupplierID);

    try
                    {
                        connection.Open();
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        exists = (count > 0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error checking supplier name: {ex.Message}");
                    }
                }

                return exists;
            }

            // ============================================
            // 8. البحث عن مورد بالاسم
            // ============================================
            public static DataTable FindSupplierByName(string supplierName)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, phone, email, 
                       service_type, bank_account, tax_record, is_active
                FROM suppliers 
                WHERE supplier_name LIKE '%' + @supplier_name + '%'
                ORDER BY supplier_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@supplier_name", supplierName);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding supplier by name: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 9. البحث عن مورد بنوع الخدمة
            // ============================================
            public static DataTable FindSupplierByServiceType(string serviceType)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, phone, email, 
                       bank_account, tax_record, created_date, is_active
                FROM suppliers 
                WHERE service_type = @service_type
                ORDER BY supplier_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@service_type", serviceType);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding supplier by service type: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 10. جلب جميع الموردين
            // ============================================
            public static DataTable GetAllSuppliers()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, phone, email, 
                       service_type, bank_account, tax_record, created_date, is_active
                FROM suppliers 
                ORDER BY supplier_name";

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
                        Console.WriteLine($"Error getting all suppliers: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 11. جلب الموردين النشطين فقط
            // ============================================
            public static DataTable GetActiveSuppliers()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, phone, email, 
                       service_type, bank_account, tax_record
                FROM suppliers 
                WHERE is_active = 1
                ORDER BY supplier_name";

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
                        Console.WriteLine($"Error getting active suppliers: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 12. جلب عدد الموردين
            // ============================================
            public static int GetSuppliersCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM suppliers";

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
                        Console.WriteLine($"Error getting suppliers count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 13. جلب عدد الموردين النشطين
            // ============================================
            public static int GetActiveSuppliersCount()
            {
                int count = 0;

                string query = "SELECT COUNT(*) FROM suppliers WHERE is_active = 1";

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
                        Console.WriteLine($"Error getting active suppliers count: {ex.Message}");
                    }
                }

                return count;
            }

            // ============================================
            // 14. جلب عدد الموردين حسب نوع الخدمة
            // ============================================
            public static DataTable GetSuppliersCountByServiceType()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT service_type, COUNT(*) as count
                FROM suppliers
                WHERE is_active = 1
                GROUP BY service_type
                ORDER BY service_type";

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
                        Console.WriteLine($"Error getting suppliers count by service type: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 15. البحث المتقدم في الموردين
            // ============================================
            public static DataTable AdvancedSupplierSearch(
                string supplierName = "",
                string serviceType = "",
                string phone = "",
                bool? isActive = null,
                DateTime? fromDate = null,
                DateTime? toDate = null)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, phone, email, 
                       service_type, bank_account, tax_record, created_date, is_active
                FROM suppliers 
                WHERE 1 = 1";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(supplierName))
                    {
                        command.CommandText += " AND supplier_name LIKE '%' + @supplier_name + '%'";
                        command.Parameters.AddWithValue("@supplier_name", supplierName);
                    }

                    if (!string.IsNullOrEmpty(serviceType))
                    {
                        command.CommandText += " AND service_type = @service_type";
                        command.Parameters.AddWithValue("@service_type", serviceType);
                    }

                    if (!string.IsNullOrEmpty(phone))
                    {
                        command.CommandText += " AND phone LIKE '%' + @phone + '%'";
                        command.Parameters.AddWithValue("@phone", phone);
                    }

                    if (isActive.HasValue)
                    {
                        command.CommandText += " AND is_active = @is_active";
                        command.Parameters.AddWithValue("@is_active", isActive.Value);
                    }

                    if (fromDate.HasValue)
                    {
                        command.CommandText += " AND created_date >= @from_date";
                        command.Parameters.AddWithValue("@from_date", fromDate.Value);
                    }

                    if (toDate.HasValue)
                    {
                        command.CommandText += " AND created_date <= @to_date";
                        command.Parameters.AddWithValue("@to_date", toDate.Value);
                    }

                    command.CommandText += " ORDER BY supplier_name";

                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error in advanced supplier search: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 16. جلب آخر 10 موردين تم إضافتهم
            // ============================================
            public static DataTable GetLastAddedSuppliers(int count = 10)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT TOP(@count) 
                    supplier_id, supplier_name, contact_person, phone, email, 
                    service_type, created_date, is_active
                FROM suppliers 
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
                        Console.WriteLine($"Error getting last added suppliers: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 17. جلب إحصائيات الموردين
            // ============================================
            public static DataTable GetSupplierStatistics()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT 
                    'إجمالي الموردين' as item, COUNT(*) as value FROM suppliers
                UNION ALL
                SELECT 
                    'موردين نشطين' as item, COUNT(*) as value FROM suppliers WHERE is_active = 1
                UNION ALL
                SELECT 
                    'موردين غير نشطين' as item, COUNT(*) as value FROM suppliers WHERE is_active = 0
                UNION ALL
                SELECT 
                    'أنواع خدمات مختلفة' as item, COUNT(DISTINCT service_type) as value FROM suppliers";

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
                        Console.WriteLine($"Error getting supplier statistics: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 18. جلب الموردين حسب الحساب البنكي
            // ============================================
            public static DataTable GetSuppliersWithBankAccount()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, phone, email, 
                       service_type, bank_account, tax_record
                FROM suppliers 
                WHERE bank_account IS NOT NULL AND bank_account != ''
                ORDER BY supplier_name";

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
                        Console.WriteLine($"Error getting suppliers with bank account: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 19. جلب الموردين حسب السجل الضريبي
            // ============================================
            public static DataTable GetSuppliersWithTaxRecord()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, phone, email, 
                       service_type, bank_account, tax_record
                FROM suppliers 
                WHERE tax_record IS NOT NULL AND tax_record != ''
                ORDER BY supplier_name";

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
                        Console.WriteLine($"Error getting suppliers with tax record: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 20. البحث عن مورد بالهاتف
            // ============================================
            public static DataTable FindSupplierByPhone(string phone)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, email, 
                       service_type, bank_account, tax_record, is_active
                FROM suppliers 
                WHERE phone LIKE '%' + @phone + '%'
                ORDER BY supplier_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@phone", phone);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding supplier by phone: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 21. البحث عن مورد بالبريد الإلكتروني
            // ============================================
            public static DataTable FindSupplierByEmail(string email)
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT supplier_id, supplier_name, contact_person, phone, 
                       service_type, bank_account, tax_record, is_active
                FROM suppliers 
                WHERE email LIKE '%' + @email + '%'
                ORDER BY supplier_name";

                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@email", email);

                    try
                    {
                        adapter.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error finding supplier by email: {ex.Message}");
                    }
                }

                return dt;
            }

            // ============================================
            // 22. جلب أنواع الخدمات المميزة
            // ============================================
            public static DataTable GetDistinctServiceTypes()
            {
                DataTable dt = new DataTable();

                string query = @"
                SELECT DISTINCT service_type
                FROM suppliers
                WHERE service_type IS NOT NULL AND service_type != ''
                ORDER BY service_type";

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
                        Console.WriteLine($"Error getting distinct service types: {ex.Message}");
                    }
                }

                return dt;
            }
        }
    }
