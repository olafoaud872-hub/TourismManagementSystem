using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{

    public class DelegateDTO
    {

        public DelegateDTO(int QuotaID,int DelegateID, int TripTypeID, int MonthlyTarget, int CurrentCount, DateTime MonthDate)
        {
            this.QuotaID= QuotaID;
            this.DelegateID = DelegateID;
            this.TripTypeID = TripTypeID;
            this.MonthlyTarget = MonthlyTarget;
            this.CurrentCount = CurrentCount;
            this.MonthDate = MonthDate;
          


        }

        public int QuotaID { get; set; }
        public int DelegateID { get; set; }
        public int TripTypeID { get; set; }
        public int MonthlyTarget { get; set; }
        public int CurrentCount { get; set; }
        public DateTime MonthDate { get; set; }
      


    }

    public class ClsDelegateData
    {

        public static int AddNewDelegate(DelegateDTO dTO)
        {
            int NewQuotaID = -1;

            // تأكدي من اسم كونكشن سترينج بتاعك
            using (SqlConnection connection = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                // اسم الـ Stored Procedure الحقيقي المسؤول عن إضافة الكوتة/الرحلة
                // (تأكدي من اسمه عندك في الـ SQL Server مثلاً SP_AddNewQuota أو شيئ مشابه)
                using (SqlCommand command = new SqlCommand("SP_AddNewQuota", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // ربط البارامترات الحقيقية بناءً على شكل جدول الـ Database بتاعك
                    command.Parameters.AddWithValue("@DelegateID", dTO.DelegateID);
                    command.Parameters.AddWithValue("@TripTypeID", dTO.TripTypeID);
               
                    command.Parameters.AddWithValue("@CurrentCount", dTO.CurrentCount);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int insertedId))
                        {
                            NewQuotaID = insertedId;
                        }
                    }
                    catch (Exception ex)
                    {
                        // لو حابة تشوفي الإيرور بالتفصيل لو حصل
                        // MessageBox.Show(ex.Message);
                    }
                }
            }
            return NewQuotaID; 
            //int UserID = -1;
    
        }


        public static DataTable GetAllDelegate()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SP_GetAllDelegateQuotas", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public static DataTable GetDelegateQuotaReport()
        {
            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SP_GetDelegateQuotaReport", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // SP_GetDelegateQuotaReport

        public static bool UpdateDelegate(DelegateDTO dTO)
        {
            int rowsAffected = 0;

            using (SqlConnection con = new SqlConnection(DataAssiccSetting.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_UpdateDelegateQuota", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // ربط البارامترات ببيانات الـ DTO الخاصة بالمناديب
                    cmd.Parameters.AddWithValue("@QuotaID", dTO.QuotaID);
                    cmd.Parameters.AddWithValue("@DelegateID", dTO.DelegateID);
                    cmd.Parameters.AddWithValue("@TripTypeID", dTO.TripTypeID);
                    cmd.Parameters.AddWithValue("@MonthlyTarget", dTO.MonthlyTarget);
                    cmd.Parameters.AddWithValue("@CurrentCount", dTO.CurrentCount);
                    cmd.Parameters.AddWithValue("@MonthDate", dTO.MonthDate);

                    try
                    {
                        con.Open();
                        rowsAffected = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // هنا تقدري تتعاملي مع أي خطأ لو حصل في الاتصال
                        return false;
                    }
                }
            }

            return rowsAffected > 0;
        }
    }

    
}
