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
using TourismManagementSystem.Globel;

namespace TourismManagementSystem
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmFirstLogin frmFirstLogin  = new FrmFirstLogin();
            frmFirstLogin.ShowDialog();  
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            // 1. بندور باليوزر نيم فقط (لازم تعمل دالة FindByUsername في الـ Business)
            ClsUserBussnuss user = ClsUserBussnuss.FindByUsernameAndPassword(TextBoxUserName.Text.Trim(),TextBoxPassword.Text.Trim());

            // 2. نتحقق هل اليوزر موجود؟ وهل الباسوورد (بعد الهاش) مطابق للي في الداتا بيز؟
            if (user != null)
            {
              
                // إذا تحقق الشرطين، كمل كودك العادي...
                ClsGlobal.CurrentUser=user;
                if (CheckBoxlog.Checked)
                {
                    // ملاحظة: لو هتخزن الباسوورد (Remember Me)، يفضل تخزنه مشفر أو تكتفي باليوزر نيم للأمان
                    ClsGlobal.RememberUsernameAndPassword(TextBoxUserName.Text.Trim(), TextBoxPassword.Text.Trim());
                }
                else
                {
                    ClsGlobal.RememberUsernameAndPassword("", "");
                }

                if (!user.IsActive)
                {
                    TextBoxUserName.Focus();
                    MessageBox.Show("Your account is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ClsGlobal.CurrentUser = user;
                this.Hide();
                frmmain2 frm = new frmmain2(this);
                frm.ShowDialog();
            }
            else
            {
                // لو اليوزر مش موجود أو الباسوورد غلط بعد التحقق من الهاش
                TextBoxUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
      
    

  
        private void FrmLogin_Load_1(object sender, EventArgs e)
        {

            string UserName = "", Password = "";

            if (ClsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                TextBoxUserName.Text = UserName;
                TextBoxPassword.Text = Password;
                CheckBoxlog.Checked = true;
            }
            else
                CheckBoxlog.Checked = false;

        }

        private void btClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
