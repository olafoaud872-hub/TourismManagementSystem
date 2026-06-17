using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;
namespace ClsLayerData
{

    public class UserDTO
    {

        public UserDTO(int UserID, string FullName, string Email, string UserName, string PasswordHash, bool IsActive)
        {

            this.UserID = UserID;
            this.FullName = FullName;
            this.UserName = UserName;
            this.PasswordHash = PasswordHash;
            this.IsActive = IsActive;
           this.Email = Email;


        }

        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }


    }


    public static class ClsUserData
    {


        // ===============================
        //   Add New User
        // ===============================
        public static int AddNewUser(UserDTO userDTO)
        {
            int UserID = -1;
            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserName", userDTO.UserName);
                    command.Parameters.AddWithValue("@PasswordHash", userDTO.PasswordHash);
                    command.Parameters.AddWithValue("@FullName", userDTO.FullName);
                    command.Parameters.AddWithValue("@Email", userDTO.Email);
                    command.Parameters.AddWithValue("@IsActive", userDTO.IsActive);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int insertedID))
                        {
                            UserID = insertedID;
                        }
                    }
                    catch (Exception ex)
                    {
                        // ضيفي دي عشان لو حصل فشل تعرفي السبب من الشاشة
                        // System.Windows.Forms.MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            return UserID;
        }

        // ===============================
        // 2️⃣ Is User Exist
        // ===============================
        public static bool IsUserExist(int UserID)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE UserID = @UserID", con);

                cmd.Parameters.AddWithValue("@UserID", UserID);
                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ===============================
        // 3️⃣ Is UserName Exist
        // ===============================
        public static bool IsUserNameExist(string UserName)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE UserName = @UserName", con);

                cmd.Parameters.AddWithValue("@UserName", UserName);
                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ===============================
        // 4️⃣ Update User Status
        // ===============================
        public static bool UpdateUserStatus(int UserID, bool IsActive)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET IsActive = @IsActive WHERE UserID = @UserID", con);

                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===============================
        // 5️⃣ Update Password Hash
        // ===============================
        public static bool UpdatePasswordHash(int UserID, string passwordHash)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET passwordHash = @passwordHash WHERE UserID = @UserID", con);

                cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===============================
        // 6️⃣ Delete User
        // ===============================
        public static bool DeleteUser(int UserID)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Users WHERE UserID = @UserID", con);

                cmd.Parameters.AddWithValue("@UserID", UserID);
                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===============================
        // 7️⃣ Get User By UserName
        // ===============================
        public static UserDTO GetUserByUserName(string UserName)
        {

            UserDTO userDTO = null;

            // الاتصال بقاعدة البيانات
            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                // استخدام Stored Procedure هو الأفضل أمنياً وتنظيمياً
                using (SqlCommand command = new SqlCommand("SP_GetUserByUserName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserName", UserName);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // هنا "وظيفة" طبقة الداتا: تحويل السجل من SQL إلى كائن DTO
                                userDTO = new UserDTO
                                (
                                    reader.GetInt32(reader.GetOrdinal("UserID")),
                                    reader.GetString(reader.GetOrdinal("FullName")),
                                    reader.GetString(reader.GetOrdinal("Email")),
                                    reader.GetString(reader.GetOrdinal("UserName")),
                                    reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    reader.GetBoolean(reader.GetOrdinal("IsActive"))
                                );
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // طبقة الداتا هنا ممكن ترجع null لو حصل خطأ، والـ Business هو اللي يتصرف
                        userDTO = null;
                    }
                }
            }

            // بنرجع الـ DTO لطبقة الـ Business
            return userDTO;
        }
        

        //public static string HashPassword(string password)
        //{
        //    using (var sha256 = SHA256.Create())
        //    {
        //        var bytes = Encoding.UTF8.GetBytes(password);
        //        var hash = sha256.ComputeHash(bytes);
        //        return Convert.ToBase64String(hash);
        //    }
        //}
        //public static bool VerifyPassword(string enteredPassword, string storedHash)
        //{
        //    string hashedInput = HashPassword(enteredPassword);

        //    return hashedInput == storedHash;
        //}

        // ===============================
        // 8️⃣ Get Active Users
        // ===============================
        public static DataTable GetActiveUsers()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Users WHERE IsActive = 1", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ===============================
        // 9️⃣ Get Users Count
        // ===============================
        public static int GetUsersCount()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users", con);

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public static DataTable LoginUser(string userName, string passwordHash)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                string query = @"
        SELECT u.user_id, u.user_name, u.user_status, u.role_id, r.role_name
        FROM Users u
        INNER JOIN Roles r ON u.role_id = r.role_id
        WHERE u.user_name = @UserName AND u.password_hash = @PasswordHash";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }




        // =========================================
        // Is User Exist


        // =========================================
        // Login (return UserID)
        // =========================================
        //public static bool Login(string userName, string passwordHash)
        //{
        //    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand(@"
        //    SELECT COUNT(1)
        //    FROM Users
        //    WHERE UserName = @UserName
        //      AND PasswordHash = @PasswordHash
        //      AND IsActive = 1",con);

        //        cmd.Parameters.AddWithValue("@UserName", userName);
        //        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

        //        con.Open();
        //        int count = (int)cmd.ExecuteScalar();

        //        return count > 0;
        //    }
        //}

        //public static bool GetUserInfobyPersonID(int PersonID, ref int UserID, ref string UserName, ref string PassWord, ref bool IsActive)
        //{
        //    bool Isfount = false;
        //    SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
        //    string qure = @"select * from Users where PersonID=@PersonID";
        //    SqlCommand command = new SqlCommand(qure, connection);
        //    command.Parameters.AddWithValue("PersonID", PersonID);
        //    try
        //    {
        //        connection.Open();
        //        SqlDataReader reader = command.ExecuteReader();
        //        if (reader.Read())
        //        {
        //            Isfount = true;
        //            PersonID = (int)reader["PersonID"];
        //            UserName = (string)reader["UserName"];
        //            PassWord = (string)reader["PassWord"];
        //            IsActive = (bool)reader["IsActive"];
        //        }
        //        else
        //        {
        //            Isfount = false;
        //        }
        //        reader.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        Isfount = false;

        //    }
        //    finally
        //    {
        //        connection.Close();
        //    }
        //    return Isfount;

        //}



        public static UserDTO FindUserByUserNameAndPassword(string UserName, string Password)
        {
            UserDTO userDTO = null;

            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_FindUserByUserNameAndPassword", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // بنرجع الـ DTO كامل، وده بيغنينا عن استخدام الـ ref والـ bool
                                userDTO = new UserDTO
                                (
                                    (int)reader["UserID"],
                                    (string)reader["FullName"],
                                    (string)reader["Email"],
                                    (string)reader["UserName"],
                                    (string)reader["PasswordHash"],
                                    (bool)reader["IsActive"]
                                );
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // يمكن هنا استخدام ex.Message لتشخيص الأعطال
                        userDTO = null;
                    }
                }
            }

            return userDTO; // لو اليوزر صح هيرجع بياناته، لو غلط هيرجع null
        }


        // =========================================
        // Get User Info By ID
        // =========================================

        public static UserDTO GetUserByID(int UserID)
        {
            UserDTO isFound = null;
            // استبدلي بـ Connection String الخاص بمشروعك
            SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString);

            // اسم البروسيدجر الذي أنشأتِه في SQL
            SqlCommand command = new SqlCommand("SP_GetUserByID", connection);
            command.CommandType = CommandType.StoredProcedure;
             command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new UserDTO
                      (
                          reader.GetInt32(reader.GetOrdinal("UserID")),
                          reader.GetString(reader.GetOrdinal("FullName")),
                          reader.GetString(reader.GetOrdinal("Email")),
                              reader.GetString(reader.GetOrdinal("UserName")),
                                 reader.GetString(reader.GetOrdinal("PasswordHash")),
                          reader.GetBoolean(reader.GetOrdinal("IsActive"))
                      );

                }
                reader.Close();
            }
            catch (Exception ex)
            {
                // isFound = false;
                throw;
            }
            finally { connection.Close(); }

            return isFound;
        }
        // =========================================
        // Update User
        // =========================================
        public static bool UpdateUser(UserDTO user)
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                    UPDATE Users
                    SET UserName = @UserName,
     
                        IsActive = @IsActive
                    WHERE UserID = @UserID", con);

                cmd.Parameters.AddWithValue("@UserID", user.UserID);
                cmd.Parameters.AddWithValue("@UserName", user.UserName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                cmd.Parameters.AddWithValue("@FullName", user.FullName);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // =========================================
        // Update Password Hash
        // =========================================
    
        public static bool UpdatePassword(int userID,string userName, string passwordHash)
        {
            int rowsAffected = 0;
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_UpdateUserPassword", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // إضافة جميع البارامترات المطلوبة
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

                    con.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            return rowsAffected > 0;
        }

        // =========================================
        // Get All Users
        // =========================================
        public static DataTable GetAllUsers()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Users ORDER BY CreatedAt DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // =========================================
        //// Get Active Users
        //// =========================================
        //public static DataTable GetActiveUsers()
        //{
        //    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
        //    {
        //        SqlDataAdapter da = new SqlDataAdapter(
        //            "SELECT * FROM Users WHERE IsActive = 1", con);

        //        DataTable dt = new DataTable();
        //        da.Fill(dt);
        //        return dt;
        //    }
        //}

        // =========================================
        // Get Users Count
        //// =========================================
        //public static int GetUsersCount()
        //{
        //    using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand(
        //            "SELECT COUNT(*) FROM Users", con);

        //        con.Open();
        //        return Convert.ToInt32(cmd.ExecuteScalar());
        //    }
        //}

        // =========================================
        // Get User Statistics
        // =========================================
        public static DataTable GetUserStatistics()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT
                        COUNT(*) AS TotalUsers,
                        SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveUsers,
                        SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS InactiveUsers
                    FROM Users", con);


                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // =========================================
        // Get Last Added User
        // =========================================
        public static DataTable GetLastAddedUser()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT TOP 1 * FROM Users ORDER BY CreatedAt DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}





