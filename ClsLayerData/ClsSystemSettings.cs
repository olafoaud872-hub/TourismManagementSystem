using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsLayerData
{
    public class ClsSystemSettings
    {
        public static bool IsFirstRun()
        {
            bool isFirst = false;

            SqlConnection conn = new SqlConnection(DataAssiccSetting.ConnectionString);

            SqlCommand cmd = new SqlCommand("SELECT IsFirstRun FROM SystemSettings WHERE SettingID = 1", conn);

            conn.Open();

            object result = cmd.ExecuteScalar();

            if (result != null)
                isFirst = Convert.ToBoolean(result);

            conn.Close();

            return isFirst;
        }
        public static void UpdateFirstRun(bool value)
        {
            SqlConnection conn = new SqlConnection(DataAssiccSetting.ConnectionString);

            SqlCommand cmd = new SqlCommand(
                "UPDATE SystemSettings SET IsFirstRun = @val WHERE SettingID = 1", conn);

            cmd.Parameters.AddWithValue("@val", value);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
