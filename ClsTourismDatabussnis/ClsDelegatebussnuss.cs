using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ClsTourismDatabussnis.ClsUserBussnuss;

namespace ClsTourismDatabussnis
{
    public class ClsDelegatebussnuss
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public DelegateDTO delegateDTOs
        {
            get
            {
                return new DelegateDTO(
                    this.QuotaID,
                    this.DelegateID,
                    this.TripTypeID,
                    this.MonthlyTarget,
                    this.CurrentCount,
                    this.MonthDate
                   
                );
            }
        }
       public int QuotaID { get; set; }
        public int DelegateID { get; set; }
        public int TripTypeID { get; set; }
        public int MonthlyTarget { get; set; }
        public int CurrentCount { get; set; }
        public DateTime MonthDate { get; set; }

        public ClsDelegatebussnuss()

        {
            this.QuotaID = -1;
            this.DelegateID = -1;
            this.TripTypeID = -1;
            this.MonthlyTarget = -1;
            this.CurrentCount = -1;
            this.MonthDate = DateTime.Now;
            

        }

        public ClsDelegatebussnuss(DelegateDTO delegateDTOs, enMode cMode = enMode.AddNew)

        {
            this.QuotaID=delegateDTOs.QuotaID;
            this.DelegateID = delegateDTOs.DelegateID;
            this.TripTypeID = delegateDTOs.TripTypeID;
            this.CurrentCount = delegateDTOs.CurrentCount;
            this.MonthDate = delegateDTOs.MonthDate;
            this.MonthlyTarget = delegateDTOs.MonthlyTarget;
            this.Mode = cMode;

        }

        public bool _AddNewDelegate()
        {
            //call DataAccess Layer 

            this.QuotaID = ClsDelegateData.AddNewDelegate(delegateDTOs);

            return (this.QuotaID != -1);
        }
        public static DataTable GetAllDelegate()
        {
            return ClsDelegateData.GetAllDelegate();
        }
        public static DataTable GetDelegateReoprt()
        {
            return ClsDelegateData.GetDelegateQuotaReport();
        }
        private bool _UpdateDelegate()
        {
            //call DataAccess Layer 

            return ClsDelegateData.UpdateDelegate(delegateDTOs);
        }
        public  bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDelegate())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateDelegate();
            }
            return false;
        }
    }
}
