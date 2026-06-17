using ClsTourismDatabussnis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TourismManagementSystem.Users
{
    public partial class CtrUserInfo : UserControl
    {
        public CtrUserInfo()
        {
            InitializeComponent();
        }

        private ClsUserBussnuss _User;
        private int _UserID = -1;

        public int UserID
        {
            get { return _UserID; }
        }

      
        public void LoadUserInfo(int UserID)
        {
         _User = ClsUserBussnuss.FindByUserID(UserID);
            if (_User == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillUserInfo();
        }

        private void _FillUserInfo()
        {
            // هذا السطر هو الحماية.. إذا كان يوزر نل، اخرج من الدالة فوراً
            if (_User == null)
            {
                _ResetPersonInfo();
                return;
            }

            // الآن الكود سيعمل بأمان لأننا تأكدنا أن _User ليس null
            LabelUserid.Text = _User.UserID.ToString();
            LabelUserName.Text = _User.UserName;
           
            LabelEmail.Text = _User.Email;
            LabelName.Text = _User.FullName;
            if (_User.IsActive)
                LabelIsActive.Text = "Yes";
            else
                LabelIsActive.Text = "No";
        }

        private void _ResetPersonInfo()
        {

           
            LabelUserid.Text = "[???]";
            LabelIsActive.Text = "[???]";
            LabelNational.Text = "[???]";
            LabelEmail.Text = "[???]";
            LabelUserName.Text = "[???]";
            LabelName.Text= "[???]";
            
        }
    }
}
