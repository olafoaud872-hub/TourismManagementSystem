using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsSystemSettingsBussnus
    {


       
            public static bool IsFirstRun()
            {
                return ClsSystemSettings.IsFirstRun();
            }
          
            public static void SetFirstRunFalse()
            {
                ClsSystemSettings.UpdateFirstRun(false);
            }
        

    }
}
