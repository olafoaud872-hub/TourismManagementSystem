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
    public class ClsBookingData
    {

        public static DataTable GetPendingBookings()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetPendingBookings", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                }
            }

            return dt;
        }

        public static void UpdateBookingStatus(int bookingId, string status, int employeeId)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateBookingStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@booking_id", bookingId);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@employee_id", employeeId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public static DataTable GetNextPendingBooking()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("Sp_GetNextPendingBooking", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }
        public static bool GetBookingInfoByID(int booking_id,
       ref int customer_id,ref int trip_id, ref decimal price,  ref decimal paid_amount,
          ref string booking_status, ref string payment_status, ref int employeeId,ref string requarse, ref DateTime booking_date)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

            string query = "SELECT * FROM Bookings WHERE booking_id = @booking_id";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@booking_id", booking_id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;

                    customer_id = (int)reader["customer_id"];
                    trip_id = (int)reader["trip_id"];

                    paid_amount = (int)reader["paid_amount"];
                    payment_status = (string)reader["payment_status"];
               
                    employeeId = (int)reader["booked_by"];
                    booking_date = (DateTime)reader["booking_date"];
                    booking_status = (string)reader["booked_by_employee"];
                    requarse = (string)reader["special_requests"];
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
        public static DataTable GetAllBookingDetails()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn=new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand cmd=new SqlCommand("GetAllBookingDetails", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter da=new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

            }
            return dt;
        }


        public static int AddNewBooking(int customerId, int tripId, DateTime date, decimal total,  string requests, int employeeId)
        {
            int newId = 0;
            // نفترض وجود كلاس Connection جاهز لديك
            using (SqlConnection conn = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_AddNewBooking_Simple", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // إضافة البرامترات (الترتيب غير مهم طالما الأسماء متطابقة)
                cmd.Parameters.AddWithValue("@customer_id", customerId);
                cmd.Parameters.AddWithValue("@trip_id", tripId);
                cmd.Parameters.AddWithValue("@booking_date", date);
                cmd.Parameters.AddWithValue("@total_amount", total);
            

                cmd.Parameters.AddWithValue("@special_requests", (object)requests ?? DBNull.Value); // معالجة القيمة الفارغة
                cmd.Parameters.AddWithValue("@booked_by_employee", employeeId);

                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    newId = Convert.ToInt32(result);
                }
            }
            return newId;
        }


        public static DataTable GetAllBooking()
        {

            DataTable dt = new DataTable();
          

            string query = "select * from bookings order by booking_date desc";
            using (SqlConnection connection=new SqlConnection (DataAssiccSetting.ConnectionString))
            using (SqlCommand command=new SqlCommand(query,connection))

           try
                {
                    connection.Open();
                    using (SqlDataReader reader=command.ExecuteReader())
                    {
                        if(reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                }
                catch(Exception ex)
                {

                }
            return dt;

        }


        public static DataTable GetAllStatus()
        {
            DataTable dt = new DataTable();
            // 1. جملة الاستعلام بسيطة وبدون شرط WHERE
            string query = "SELECT * FROM BookingStatus";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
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
            }
            catch (Exception ex)
            {
                // هنا ممكن تعرض رسالة خطأ أو تسجلها (Logging)
                // MessageBox.Show("Error: " + ex.Message);
            }

            return dt;
        }

        public static DataTable GetAllPaymentStatus()
        {
            DataTable dt = new DataTable();
            // 1. جملة الاستعلام بسيطة وبدون شرط WHERE
            string query = "SELECT * FROM PaymentStatuses";

            try
            {
                using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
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
            }
            catch (Exception ex)
            {
                // هنا ممكن تعرض رسالة خطأ أو تسجلها (Logging)
                // MessageBox.Show("Error: " + ex.Message);
            }

            return dt;
        }
        public static DataTable GetFullBookingDetails()
        {
            DataTable dt = new DataTable();
            // تأكدي من اسم الـ Stored Procedure الجديد اللي عملناه في SQL
            string query = "GetFullBookingDetails";

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // لازم نحدد نوع الأمر إنه Stored Procedure
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                    catch (Exception ex)
                    {
                        // ممكن تضيفي رسالة خطأ هنا للتصحيح
                    }
                }
            }
            return dt;

        }


   

        public static bool UpdateBooking(int bookingId, int customerId, int tripId, DateTime date, decimal total, decimal paid, string pStatus, string bStatus, string requests, int employeeId)
        {
            bool isSuccess = false;
            using (SqlConnection conn = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateBooking", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // إضافة البرامترات - يجب أن تطابق أسماء البروسيدجر في SQL بالظبط
                cmd.Parameters.AddWithValue("@booking_id", bookingId);
                cmd.Parameters.AddWithValue("@customer_id", customerId);
                cmd.Parameters.AddWithValue("@trip_id", tripId);
                cmd.Parameters.AddWithValue("@booking_date", date);
                cmd.Parameters.AddWithValue("@total_amount", total);
                cmd.Parameters.AddWithValue("@paid_amount", paid);
                cmd.Parameters.AddWithValue("@payment_status", pStatus);
                cmd.Parameters.AddWithValue("@booking_status", bStatus);
                cmd.Parameters.AddWithValue("@special_requests", (object)requests ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@booked_by_employee", employeeId);

                conn.Open();
                // ExecuteScalar هنا ستعيد لنا @@ROWCOUNT الذي وضعناه في البروسيدجر
                int rowsAffected = Convert.ToInt32(cmd.ExecuteScalar());

                if (rowsAffected > 0)
                    isSuccess = true;
            }
            return isSuccess;
        }
        public static bool DeleteBooking(int id)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

            string query = @"Delete bookings 
                                where id = @id";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);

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

        public static bool UpdateStatus(int id, string booking_status)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

            string query = @"Update  Applications  
                            set 
                                ApplicationStatus = @NewStatus, 
                                booking_date = @booking_date
                            where ApplicationID=@ApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@booking_status", booking_status);
            command.Parameters.AddWithValue("@booking_date", DateTime.Now);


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

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

    }
}
