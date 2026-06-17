using ClsTourismDatabussnis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using TourismManagementSystem.Globel;

namespace TourismManagementSystem.Users
{
    public partial class ChangePasswordanduserName : Form
    {
      
        

        private void _ResetDefualtValues()
        {
            TextBoxCurentPassword.Text = "";
            TextBoxNewPassword.Text = "";
            TextBoxConfirm.Text = "";
            TextBoxCurentPassword.Focus();
        }

            private int _UserID;
            private ClsUserBussnuss _User;

            // ✔️ Constructor الصحيح
            public ChangePasswordanduserName(int UserID)
            {
                InitializeComponent();
                _UserID = UserID;
            }

         


        private void TextBoxCurentPassword_Validating(object sender, CancelEventArgs e)
        {
            // 1. التأكد من أن الحقل ليس فارغاً
            if (string.IsNullOrWhiteSpace(TextBoxCurentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBoxCurentPassword, "Cannot be blank");
                return;
            }

             errorProvider1.SetError(TextBoxCurentPassword, null);
            //_User == null ||
            if (_User == null || _User.Password != TextBoxCurentPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBoxCurentPassword, "Current password is wrong");
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.Password = TextBoxNewPassword.Text;

            if (_User.Save())
            {
                MessageBox.Show("Password Changed Successfully.",
                   "Saved.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ResetDefualtValues();
            }
            else
            {
                MessageBox.Show("An Erro Occured, Password did not change.",
                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void TextBoxConfirm_Validating(object sender, CancelEventArgs e)
        {
            if (TextBoxConfirm.Text.Trim() != TextBoxNewPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBoxConfirm, "Password Confirmation does not match New Password!");
            }
            else
            {
                errorProvider1.SetError(TextBoxConfirm, null);
            }
        }

        private void TextBoxNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxNewPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(TextBoxNewPassword, "New Password cannot be blank");
            }
            else
            {
                errorProvider1.SetError(TextBoxNewPassword, null);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChangePasswordanduserName_Load_1(object sender, EventArgs e)
        {

             _ResetDefualtValues();

            _User = ClsUserBussnuss.FindByUserID(_UserID);

            if (_User == null)
            {
                MessageBox.Show("Could not find user with id = " + _UserID,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                this.Close();
                return;
            }

            TextBoxName.Text = _User.UserName;

        }
    }
}
