using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsCustomers
    {

        // 1. إضافة عميل جديد

        public static bool AddCustomer(
        
         string FullName,
         string Phone,
         string Email,
         string Address,
         DateTime RegistrationDate)
        {
            int RowsAffected = 0;

            using (SqlConnection conn =
                new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand("AddNewCustomer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                
                    cmd.Parameters.AddWithValue("@full_name", FullName);
                    cmd.Parameters.AddWithValue("@Phone", Phone);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@Address", Address);
                    cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);

                    conn.Open();

                    RowsAffected = cmd.ExecuteNonQuery();
                }
            }

            return (RowsAffected > 0);
        }


        public static bool GetNationaltyInfoByID(int ID, ref string NationaltyName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

            string query = "SELECT * FROM Nationalities WHERE NationalityID = @NationalityID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalityID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;

                    NationaltyName = (string)reader["NationalityName"];

                }
                else
                {
                    // The record was not found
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

        public static bool UpdateCustomer(
                int CustomerID,
                int NationalityID,
                string FullName,
                string Phone,
                string Email,
                string Address)
            {

                int RowsAffected = 0;

                using (SqlConnection conn =
                    new SqlConnection(DataAssiccSetting.ConnectionString))
                {

                    using (SqlCommand cmd =
                        new SqlCommand("Sp_Customers_Update", conn))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                        cmd.Parameters.AddWithValue("@NationalityID", NationalityID);
                        cmd.Parameters.AddWithValue("@FullName", FullName);
                        cmd.Parameters.AddWithValue("@Phone", Phone);
                        cmd.Parameters.AddWithValue("@Email", Email);
                        cmd.Parameters.AddWithValue("@Address", Address);

                        conn.Open();

                        RowsAffected = cmd.ExecuteNonQuery();
                    }
                }

                return (RowsAffected > 0);
            }


            public static bool DeleteCustomer(int CustomerID)
            {

                int RowsAffected = 0;

                using (SqlConnection conn =
                    new SqlConnection(DataAssiccSetting.ConnectionString))
                {

                    using (SqlCommand cmd =
                        new SqlCommand("Sp_Customers_Delete", conn))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@customer_id", CustomerID);

                        conn.Open();

                        RowsAffected = cmd.ExecuteNonQuery();
                    }
                }

                return (RowsAffected > 0);
            }



        public static bool GetCustomerByID(int CustomerID, ref string FullName, ref string Phone, ref string Email, ref string Address, ref DateTime RegistrationDate)
        {
            bool IsFound = false;

            using (SqlConnection conn = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = "sp_GetCustomerByID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // السطر اللي كان ناقص عشان يفهم إن ده Stored Procedure
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerID", CustomerID);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                IsFound = true;
                             
                                 
                                
                                FullName = (string)reader["full_name"];
                                Phone = (string)reader["phone"];
                                Email = (string)reader["email"];
                                Address = (string)reader["address"];
                                RegistrationDate = (DateTime)reader["registration_date"];
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // ممكن هنا تسجل الخطأ لو حصل مشكلة في الاتصال
                        IsFound = false;
                    }
                }
            }

            return IsFound;
        }



        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                // نضع اسم البروسيدجر الذي جربناه في SQL
                using (SqlCommand command = new SqlCommand("sp_GetAllCustomers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        connection.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dt); // هنا يتم ملء الجدول بالبيانات
                    }
                    catch { /* التعامل مع الأخطاء هنا */ }
                }
            }
            return dt;
        }
    }

}
    
