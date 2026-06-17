namespace TourismManagementSystem.Users
{
    partial class FrmUserDetils
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ButChangePassword = new Guna.UI2.WinForms.Guna2GradientButton();
            this.ctrUserInfo1 = new TourismManagementSystem.Users.CtrUserInfo();
            this.SuspendLayout();
            // 
            // ButChangePassword
            // 
            this.ButChangePassword.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ButChangePassword.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ButChangePassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ButChangePassword.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ButChangePassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ButChangePassword.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ButChangePassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ButChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.ButChangePassword.Location = new System.Drawing.Point(255, 291);
            this.ButChangePassword.Name = "ButChangePassword";
            this.ButChangePassword.Size = new System.Drawing.Size(238, 45);
            this.ButChangePassword.TabIndex = 1;
            this.ButChangePassword.Text = "ChangePassword";
            this.ButChangePassword.Click += new System.EventHandler(this.guna2GradientButton1_Click);
            // 
            // ctrUserInfo1
            // 
            this.ctrUserInfo1.Location = new System.Drawing.Point(31, 12);
            this.ctrUserInfo1.Name = "ctrUserInfo1";
            this.ctrUserInfo1.Size = new System.Drawing.Size(673, 260);
            this.ctrUserInfo1.TabIndex = 2;
            // 
            // FrmUserDetils
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 364);
            this.Controls.Add(this.ctrUserInfo1);
            this.Controls.Add(this.ButChangePassword);
            this.Name = "FrmUserDetils";
            this.Text = "FrmUserDetils";
            this.Load += new System.EventHandler(this.FrmUserDetils_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2GradientButton ButChangePassword;
        private CtrUserInfo ctrUserInfo1;
    }
}