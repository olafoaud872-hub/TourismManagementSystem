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
    public partial class FrmUserDetils : Form
    {
        public FrmUserDetils()
        {
            InitializeComponent();
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            
            ChangePasswordanduserName change=new ChangePasswordanduserName(ClsGlobal.CurrentUser.UserID);
            change.ShowDialog();
        }

        private void FrmUserDetils_Load(object sender, EventArgs e)
        {
            if(ClsGlobal.CurrentUser != null)
            {
                ctrUserInfo1.LoadUserInfo(ClsGlobal.CurrentUser.UserID);
            }
            else
            {
                MessageBox.Show("No current user session found !");
            }
        }
    }
}
