using ClsLayerData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsVihicleBooking
    {

            // =========================================
            // Add New Vehicle Booking
            // =========================================
            public static int AddNewVehicleBooking(string miko, int tripID, int vehicleID,
                DateTime bookingDate, DateTime fromDate, DateTime toDate,
                decimal costPerDay, string status = "Pending", string notes = "")
            {
                using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    // حساب التكلفة الإجمالية
                    int days = (toDate - fromDate).Days;
                    decimal totalCost = days * costPerDay;

                    string query = @"
                INSERT INTO VehicleBookings 
                (Miko, TripID, VehicleID, BookingDate, FromDate, ToDate, 
                 CostPerDay, TotalCost, Status, Notes, CreatedAt)
                VALUES 
                (@Miko, @TripID, @VehicleID, @BookingDate, @FromDate, @ToDate,
                 @CostPerDay, @TotalCost, @Status, @Notes, GETDATE());
                SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Miko", miko);
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    cmd.Parameters.AddWithValue("@VehicleID", vehicleID);
                    cmd.Parameters.AddWithValue("@BookingDate", bookingDate);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    cmd.Parameters.AddWithValue("@CostPerDay", costPerDay);
                    cmd.Parameters.AddWithValue("@TotalCost", totalCost);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Notes", notes);

                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }

            // =========================================
            // Get Vehicle Booking Info By ID
            // =========================================
            public static bool GetVehicleBookingInfoByID(int bookingID,
                 ref int tripID, ref int vehicleID,
                ref DateTime bookingDate, ref DateTime fromDate, ref DateTime toDate,
                ref decimal costPerDay, ref decimal totalCost, ref string status,
               ref DateTime createdAt)
            {
                bool isFound = false;

                using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    string query = "SELECT * FROM VehicleBookings WHERE BookingID = @BookingID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            isFound = true;
                           
                            tripID = (int)reader["TripID"];
                            vehicleID = (int)reader["VehicleID"];
                            bookingDate = (DateTime)reader["BookingDate"];
                            fromDate = (DateTime)reader["FromDate"];
                            toDate = (DateTime)reader["ToDate"];
                            costPerDay = (decimal)reader["CostPerDay"];
                            totalCost = (decimal)reader["TotalCost"];
                            status = reader["Status"].ToString();

                            

                            createdAt = (DateTime)reader["CreatedAt"];
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        // Log error
                        isFound = false;
                    }
                }
                return isFound;
            }

            // =========================================
            // Get Vehicle Booking Info By ID (return DataTable)
            // =========================================
            public static DataTable GetVehicleBookingInfoByID(int bookingID)
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT * FROM VehicleBookings WHERE BookingID = @BookingID", con);
                    da.SelectCommand.Parameters.AddWithValue("@BookingID", bookingID);

                    try
                    {
                        da.Fill(dt);
                    }
                    catch { }
                }
                return dt;
            }

            // =========================================
            // Update Vehicle Booking
            // =========================================
            public static bool UpdateVehicleBooking(int bookingID,  int tripID, int vehicleID,
                DateTime bookingDate, DateTime fromDate, DateTime toDate,
                decimal costPerDay, string status)
            {
                using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
                {
                    // إعادة حساب التكلفة الإجمالية
                    int days = (toDate - fromDate).Days;
                    decimal totalCost = days * costPerDay;

                    string query = @"
                UPDATE VehicleBookings 
                SET 
                    TripID = @TripID,
                    VehicleID = @VehicleID,
                    BookingDate = @BookingDate,
                    FromDate = @FromDate,
                    ToDate = @ToDate,
                    CostPerDay = @CostPerDay,
                    TotalCost = @TotalCost,
                    Status = @Status,
                    Notes = @Notes,
                    UpdatedAt = GETDATE()
                WHERE BookingID = @BookingID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@BookingID", bookingID);
                  
                    cmd.Parameters.AddWithValue("@TripID", tripID);
                    cmd.Parameters.AddWithValue("@VehicleID", vehicleID);
                    cmd.Parameters.AddWithValue("@BookingDate", bookingDate);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    cmd.Parameters.AddWithValue("@CostPerDay", costPerDay);
                    cmd.Parameters.AddWithValue("@TotalCost", totalCost);
                    cmd.Parameters.AddWithValue("@Status", status);
                  
                    try
                    {
                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch
                    {
                        return false;
                    }
                }
            }

            // =========================================
            // Delete Vehicle Booking
            // =========================================
            public static bool DeleteVehicleBooking(int bookingID)
    

{
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = "DELETE FROM VehicleBookings WHERE BookingID = @BookingID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@BookingID", bookingID);

                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch
                {
                    return false;
                }
}
        }

        // =========================================
        // GetAllVehicleBookings
        // =========================================
        public static DataTable GetAllVehicleBookings()
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM VehicleBookings ORDER BY BookingDate DESC, CreatedAt DESC", con);
        try
        {
            da.Fill(dt);
        }
        catch { }
    }
    return dt;
}

// =========================================
// Get Vehicle Bookings By Miko
// =========================================
public static DataTable GetVehicleBookingsByMiko(string miko)
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM VehicleBookings WHERE Miko = @Miko ORDER BY BookingDate DESC", con);
        da.SelectCommand.Parameters.AddWithValue("@Miko", miko);

        try
        {
            da.Fill(dt);
        }
        catch { }
    }
    return dt;
}

// =========================================
// Get Vehicle Bookings By VehicleID
// =========================================
public static DataTable GetVehicleBookingsByVehicleID(int vehicleID)
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM VehicleBookings WHERE VehicleID = @VehicleID ORDER BY FromDate DESC", con);
        da.SelectCommand.Parameters.AddWithValue("@VehicleID", vehicleID);

        try
        {
            da.Fill(dt);
        }
        catch { }
    }
    return dt;
}

// =========================================
// Get Vehicle Bookings By TripID
// =========================================
public static DataTable GetVehicleBookingsByTripID(int tripID)
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM VehicleBookings WHERE TripID = @TripID ORDER BY BookingDate DESC", con);
        da.SelectCommand.Parameters.AddWithValue("@TripID", tripID);

        try
        {
            da.Fill(dt);
        }
        catch { }
    }
    return dt;
}

// =========================================
// Get Active Vehicle Bookings (الحجوزات النشطة)

// =========================================
        public static DataTable GetActiveVehicleBookings(DateTime currentDate)
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = @"
                SELECT * FROM VehicleBookings 
                WHERE Status = 'Confirmed' 
                  AND FromDate <= @CurrentDate 
                  AND ToDate >= @CurrentDate
                ORDER BY FromDate ASC";

        SqlDataAdapter da = new SqlDataAdapter(query, con);
        da.SelectCommand.Parameters.AddWithValue("@CurrentDate", currentDate);

        try
        {
            da.Fill(dt);
        }
        catch { }
    }
    return dt;
}

// =========================================
// Get Vehicle Bookings By Date Range
// =========================================
public static DataTable GetVehicleBookingsByDateRange(DateTime fromDate, DateTime toDate)
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = @"
                SELECT * FROM VehicleBookings 
                WHERE (FromDate BETWEEN @FromDate AND @ToDate)
                   OR (ToDate BETWEEN @FromDate AND @ToDate)
                ORDER BY FromDate ASC";

        SqlDataAdapter da = new SqlDataAdapter(query, con);
        da.SelectCommand.Parameters.AddWithValue("@FromDate", fromDate);
        da.SelectCommand.Parameters.AddWithValue("@ToDate", toDate);

        try
        {
            da.Fill(dt);
        }
        catch { }
    }
    return dt;
}

// =========================================
// Update Vehicle Booking Status
// =========================================
public static bool UpdateVehicleBookingStatus(int bookingID, string newStatus)
{
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = @"
                UPDATE VehicleBookings 
                SET Status = @Status,
                    UpdatedAt = GETDATE()
                WHERE BookingID = @BookingID";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@BookingID", bookingID);
        cmd.Parameters.AddWithValue("@Status", newStatus);

        try
        {
            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch
        {
            return false;
        }
    }
}

// =========================================
// Get Vehicle Booking Statistics
// =========================================
public static DataTable GetVehicleBookingStatistics()
{
    DataTable dt = new DataTable();
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = @"
                SELECT
                    COUNT(*) AS TotalBookings,
                    SUM(CASE WHEN Status = 'Confirmed' THEN 1 ELSE 0 END) AS ConfirmedBookings,
                    SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingBookings,
                    SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledBookings,
                    SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedBookings,
                    SUM(TotalCost) AS TotalRevenue,
                    AVG(TotalCost) AS AverageCost
                FROM VehicleBookings";

     
SqlDataAdapter da = new SqlDataAdapter(query, con);
try
{
    da.Fill(dt);
}
catch { }
            }
            return dt;
        }

        // =========================================
        // Is Vehicle Booking Exist
        // =========================================
        public static bool IsVehicleBookingExist(int bookingID)
{
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = "SELECT COUNT(*) FROM VehicleBookings WHERE BookingID = @BookingID";
        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@BookingID", bookingID);

        try
        {
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        catch
        {
            return false;
        }
    }
}

// =========================================
// Get Total Vehicle Bookings Count
// =========================================
public static int GetTotalVehicleBookingsCount()
{
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = "SELECT COUNT(*) FROM VehicleBookings";
        SqlCommand cmd = new SqlCommand(query, con);

        try
        {
            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        catch
        {
            return 0;
        }
    }
}

// =========================================
// Get Total Revenue
// =========================================
public static decimal GetTotalRevenue()
{
    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
    {
        string query = "SELECT ISNULL(SUM(TotalCost), 0) FROM VehicleBookings WHERE Status = 'Confirmed' OR Status = 'Completed'";
        SqlCommand cmd = new SqlCommand(query, con);

        try
        {
            con.Open();
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
        catch
        {
            return 0;
        }
    }
}
    }
}


