namespace TourismManagementSystem.Customers
{
    partial class ShowCustomerDetails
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
            this.ButtonClose = new FontAwesome.Sharp.IconButton();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ucCustomerDetails1 = new TourismManagementSystem.Customers.UCCustomerDetails();
            this.SuspendLayout();
            // 
            // ButtonClose
            // 
            this.ButtonClose.BackgroundImage = global::TourismManagementSystem.Properties.Resources.download__1_;
            this.ButtonClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ButtonClose.IconChar = FontAwesome.Sharp.IconChar.None;
            this.ButtonClose.IconColor = System.Drawing.Color.Black;
            this.ButtonClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ButtonClose.Location = new System.Drawing.Point(620, 12);
            this.ButtonClose.Name = "ButtonClose";
            this.ButtonClose.Size = new System.Drawing.Size(51, 34);
            this.ButtonClose.TabIndex = 1;
            this.ButtonClose.UseVisualStyleBackColor = true;
            this.ButtonClose.Click += new System.EventHandler(this.ButtonClose_Click);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Maroon;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(183, 12);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(160, 26);
            this.guna2HtmlLabel1.TabIndex = 2;
            this.guna2HtmlLabel1.Text = "Customer Details";
            // 
            // ucCustomerDetails1
            // 
            this.ucCustomerDetails1.Location = new System.Drawing.Point(12, 52);
            this.ucCustomerDetails1.Name = "ucCustomerDetails1";
            this.ucCustomerDetails1.Size = new System.Drawing.Size(674, 284);
            this.ucCustomerDetails1.TabIndex = 3;
            // 
            // ShowCustomerDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 339);
            this.Controls.Add(this.ucCustomerDetails1);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.ButtonClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ShowCustomerDetails";
            this.Text = "ShowCustomerDetails";
            this.Load += new System.EventHandler(this.ShowCustomerDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private FontAwesome.Sharp.IconButton ButtonClose;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private UCCustomerDetails ucCustomerDetails1;
    }
}