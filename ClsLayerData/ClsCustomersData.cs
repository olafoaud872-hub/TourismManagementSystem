//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ClsLayerData
{
    public class ClsCustomersData
    {
        public static bool GetCustomerInfoByID(int id,
            ref string customer_code,
            ref string full_name,
            ref string phone,
            ref string email,
            ref string nationality,
            ref string hotel_name,
            ref string room_number,
            ref string notes,
            ref bool is_blacklisted,
            ref int total_bookings,
            ref decimal total_spent,
            ref DateTime created_at,
            ref DateTime updated_at)
        {
            bool IsFound = false;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT * FROM customers WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        IsFound = true;

                        customer_code = reader["customer_code"].ToString();
                        full_name = reader["full_name"].ToString();
                        phone = reader["phone"].ToString();
                        email = reader["email"].ToString();
                        nationality = reader["nationality"].ToString();
                        hotel_name = reader["hotel_name"] != DBNull.Value ? reader["hotel_name"].ToString() : "";
                        room_number = reader["room_number"] != DBNull.Value ? reader["room_number"].ToString() : "";
                        notes = reader["notes"] != DBNull.Value ? reader["notes"].ToString() : "";
                        is_blacklisted = (bool)reader["is_blacklisted"];
                        total_bookings = (int)reader["total_bookings"];
                        total_spent = (decimal)reader["total_spent"];
                        created_at = (DateTime)reader["created_at"];
                        updated_at = (DateTime)reader["updated_at"];
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    IsFound = false;
                    // Log error here
                }
            }

            return IsFound;
        }

        public static int AddNewCustomer(string customer_code,
            string full_name,
            string phone,
            string email,
            string nationality,
            string hotel_name,
            string room_number,
            string notes,
            bool is_blacklisted,
            int total_bookings,
            decimal total_spent)
        {
            int NewID = -1;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"INSERT INTO customers 
                                (customer_code, full_name, phone, email, nationality, 
                                 hotel_name, room_number, notes, is_blacklisted, 
                                 total_bookings, total_spent, created_at, updated_at)
                                VALUES 
                                (@customer_code, @full_name, @phone, @email, @nationality, 
                                 @hotel_name, @room_number, @notes, @is_blacklisted, 
                                 @total_bookings, @total_spent, @created_at, @updated_at);
                                SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@customer_code", customer_code);
                command.Parameters.AddWithValue("@full_name", full_name);
                command.Parameters.AddWithValue("@phone", phone);
                command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? DBNull.Value : (object)email);
                command.Parameters.AddWithValue("@nationality", nationality);
                command.Parameters.AddWithValue("@hotel_name", string.IsNullOrEmpty(hotel_name) ? DBNull.Value : (object)hotel_name);
                command.Parameters.AddWithValue("@room_number", string.IsNullOrEmpty(room_number) ? DBNull.Value : (object)room_number);
                command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? DBNull.Value : (object)notes);
                command.Parameters.AddWithValue("@is_blacklisted", is_blacklisted);
                command.Parameters.AddWithValue("@total_bookings", total_bookings);
                command.Parameters.AddWithValue("@total_spent", total_spent);
                command.Parameters.AddWithValue("@created_at", DateTime.Now);
                command.Parameters.AddWithValue("@updated_at", DateTime.Now);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        NewID = id;
                    }
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return NewID;
        }

        public static bool UpdateCustomer(int id,
            string customer_code,
            string full_name,
            string phone,
            string email,
            string nationality,
            string hotel_name,
            string room_number,
            string notes,
            bool is_blacklisted,
            int total_bookings,
            decimal total_spent)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"UPDATE customers SET 
                                customer_code = @customer_code,
                                full_name = @full_name,
                                phone = @phone,
                                email = @email,
                                nationality = @nationality,
                                hotel_name = @hotel_name,
                                room_number = @room_number,
                                notes = @notes,
                                is_blacklisted = @is_blacklisted,
                                total_bookings = @total_bookings,
                                total_spent = @total_spent,
                                updated_at = @updated_at
                                WHERE id = @id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@customer_code", customer_code);
                command.Parameters.AddWithValue("@full_name", full_name);
                command.Parameters.AddWithValue("@phone", phone);
                command.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? DBNull.Value : (object)email);
                command.Parameters.AddWithValue("@nationality", nationality);
                command.Parameters.AddWithValue("@hotel_name", string.IsNullOrEmpty(hotel_name) ? DBNull.Value : (object)hotel_name);
                command.Parameters.AddWithValue("@room_number", string.IsNullOrEmpty(room_number) ? DBNull.Value : (object)room_number);

                command.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(notes) ? DBNull.Value : (object)notes);
                command.Parameters.AddWithValue("@is_blacklisted", is_blacklisted);
                command.Parameters.AddWithValue("@total_bookings", total_bookings);
                command.Parameters.AddWithValue("@total_spent", total_spent);
                command.Parameters.AddWithValue("@updated_at", DateTime.Now);

                try
                {
                    connection.Open();
                    RowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return (RowsAffected > 0);
        }

        public static bool DeleteCustomer(int id)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"DELETE FROM customers WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                try
                {
                    connection.Open();
                    RowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return (RowsAffected > 0);
        }

        public static bool UpdateCustomerStats(int id, int additionalBookings, decimal additionalAmount)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"UPDATE customers SET 
                                total_bookings = total_bookings + @additionalBookings,
                                total_spent = total_spent + @additionalAmount,
                                updated_at = @updated_at
                                WHERE id = @id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@additionalBookings", additionalBookings);
                command.Parameters.AddWithValue("@additionalAmount", additionalAmount);
                command.Parameters.AddWithValue("@updated_at", DateTime.Now);

                try
                {
                    connection.Open();
                    RowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return (RowsAffected > 0);
        }

        public static bool UpdateBlacklistStatus(int id, bool isBlacklisted)
        {
            int RowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"UPDATE customers SET 
                                is_blacklisted = @isBlacklisted,
                                updated_at = @updated_at
                                WHERE id = @id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@isBlacklisted", isBlacklisted);
                command.Parameters.AddWithValue("@updated_at", DateTime.Now);

                try
                {
                    connection.Open();
                    RowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return (RowsAffected > 0);
        }

        public static bool IsCustomerExist(int id)
        {
            bool IsFound = false;


            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT Found = 1 FROM customers WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    IsFound = (result != null);
                }
                catch (Exception ex)
                {
                    IsFound = false;
                }
            }

            return IsFound;
        }

        public static bool IsCustomerCodeExist(string customerCode, int excludeID = -1)
        {
            bool IsFound = false;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT Found = 1 FROM customers 
                                WHERE customer_code = @customerCode";

                if (excludeID != -1)
                {
                    query += " AND id != @excludeID";
                }

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@customerCode", customerCode);

                if (excludeID != -1)
                {
                    command.Parameters.AddWithValue("@excludeID", excludeID);
                }

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    IsFound = (result != null);
                }
                catch (Exception ex)
                {
                    IsFound = false;
                }
            }

            return IsFound;
        }

        public static bool IsEmailExist(string email, int excludeID = -1)
        {
            bool IsFound = false;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT Found = 1 FROM customers 
                                WHERE email = @email AND email IS NOT NULL";

                if (excludeID != -1)
                {
                    query += " AND id != @excludeID";
                }

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@email", email);

                if (excludeID != -1)
                {
                    command.Parameters.AddWithValue("@excludeID", excludeID);
                }

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    IsFound = (result != null);
                }
                catch (Exception ex)
                {
                    IsFound = false;
                }
            }

            return IsFound;
        }

        public static bool IsPhoneExist(string phone, int excludeID = -1)
        {
            bool IsFound = false;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT Found = 1 FROM customers 
                                WHERE phone = @phone";

                if (excludeID != -1)
                {
                    query += " AND id != @excludeID";
                }

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@phone", phone);

                if (excludeID != -1)
                {
                    command.Parameters.AddWithValue("@excludeID", excludeID);
                }


                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    IsFound = (result != null);
                }
                catch (Exception ex)
                {
                    IsFound = false;
                }
            }

            return IsFound;
        }

        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT id, customer_code, full_name, phone, email, 
                                nationality, hotel_name, room_number, is_blacklisted,
                                total_bookings, total_spent, created_at
                                FROM customers 
                                ORDER BY created_at DESC";

                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return dt;
        }

        public static DataTable GetCustomersByNationality(string nationality)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT id, customer_code, full_name, phone, email, 
                                hotel_name, room_number, is_blacklisted,
                                total_bookings, total_spent, created_at
                                FROM customers 
                                WHERE nationality = @nationality
                                ORDER BY full_name";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@nationality", nationality);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return dt;
        }

        public static DataTable GetBlacklistedCustomers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT id, customer_code, full_name, phone, email, 
                                nationality, hotel_name, room_number,
                                total_bookings, total_spent, created_at
                                FROM customers 
                                WHERE is_blacklisted = 1
                                ORDER BY full_name";

                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return dt;
        }

        public static DataTable SearchCustomers(string searchText)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT id, customer_code, full_name, phone, email, 
                                nationality, hotel_name, room_number, is_blacklisted,
                                total_bookings, total_spent
                                FROM customers 
                                WHERE full_name LIKE @searchText 
                                   OR customer_code LIKE @searchText
                                   OR phone LIKE @searchText
                                   OR email LIKE @searchText
                                ORDER BY full_name";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return dt;
        }

        public static int GetTotalCustomersCount()
        {
            int count = 0;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM customers";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        count = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return count;
        }

        public static decimal GetTotalRevenueFromCustomers()
        {
            decimal totalRevenue = 0;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = "SELECT ISNULL(SUM(total_spent), 0) FROM customers";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        totalRevenue = Convert.ToDecimal(result);
                    }
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return totalRevenue;
        }

        public static string GetNextCustomerCode()
        {
            string nextCode = "CUST-0001";

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"SELECT MAX(customer_code) FROM customers 
                                WHERE customer_code LIKE 'CUST-%'";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        string maxCode = result.ToString();
                        if (!string.IsNullOrEmpty(maxCode) && maxCode.Contains("-")) ;

                        { 

                            string[] parts = maxCode.Split('-');
                            if (parts.Length == 2 && int.TryParse(parts[1], out int number))
                            {
                                nextCode = $"CUST-{(number + 1):D4}";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log error here
                }
            }

            return nextCode;
        }
    }
}

