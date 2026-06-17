namespace TourismManagementSystem.Booking
{
    partial class FrmBooking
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
            this.ComboBoxSeach = new Guna.UI2.WinForms.Guna2ComboBox();
            this.guna2ContextMenuStrip1 = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.TextBoxSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.DateTimePicker1 = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.ButtonAddBooking = new Guna.UI2.WinForms.Guna2Button();
            this.PanelbookingConstractor = new System.Windows.Forms.FlowLayoutPanel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.labelCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ComboBoxSeach
            // 
            this.ComboBoxSeach.BackColor = System.Drawing.Color.Transparent;
            this.ComboBoxSeach.BorderRadius = 11;
            this.ComboBoxSeach.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ComboBoxSeach.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ComboBoxSeach.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBoxSeach.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ComboBoxSeach.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ComboBoxSeach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.ComboBoxSeach.ItemHeight = 30;
            this.ComboBoxSeach.Items.AddRange(new object[] {
            "None",
            "ID ",
            "Customer Name "});
            this.ComboBoxSeach.Location = new System.Drawing.Point(72, 21);
            this.ComboBoxSeach.Name = "ComboBoxSeach";
            this.ComboBoxSeach.Size = new System.Drawing.Size(281, 36);
            this.ComboBoxSeach.TabIndex = 1;
            this.ComboBoxSeach.SelectedIndexChanged += new System.EventHandler(this.guna2ComboBox1_SelectedIndexChanged);
            // 
            // guna2ContextMenuStrip1
            // 
            this.guna2ContextMenuStrip1.Name = "guna2ContextMenuStrip1";
            this.guna2ContextMenuStrip1.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.guna2ContextMenuStrip1.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.guna2ContextMenuStrip1.RenderStyle.ColorTable = null;
            this.guna2ContextMenuStrip1.RenderStyle.RoundedEdges = true;
            this.guna2ContextMenuStrip1.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.guna2ContextMenuStrip1.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.guna2ContextMenuStrip1.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.guna2ContextMenuStrip1.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.guna2ContextMenuStrip1.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.guna2ContextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // TextBoxSearch
            // 
            this.TextBoxSearch.BorderRadius = 11;
            this.TextBoxSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TextBoxSearch.DefaultText = "";
            this.TextBoxSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TextBoxSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TextBoxSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextBoxSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TextBoxSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextBoxSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.TextBoxSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TextBoxSearch.Location = new System.Drawing.Point(370, 21);
            this.TextBoxSearch.Name = "TextBoxSearch";
            this.TextBoxSearch.PlaceholderText = "";
            this.TextBoxSearch.SelectedText = "";
            this.TextBoxSearch.Size = new System.Drawing.Size(120, 36);
            this.TextBoxSearch.TabIndex = 3;
            this.TextBoxSearch.TextChanged += new System.EventHandler(this.TextBoxSearch_TextChanged_1);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(3, 21);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(63, 26);
            this.guna2HtmlLabel1.TabIndex = 4;
            this.guna2HtmlLabel1.Text = "Search ";
            // 
            // DateTimePicker1
            // 
            this.DateTimePicker1.BorderRadius = 8;
            this.DateTimePicker1.Checked = true;
            this.DateTimePicker1.FillColor = System.Drawing.Color.GhostWhite;
            this.DateTimePicker1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.DateTimePicker1.Location = new System.Drawing.Point(530, 21);
            this.DateTimePicker1.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateTimePicker1.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateTimePicker1.Name = "DateTimePicker1";
            this.DateTimePicker1.Size = new System.Drawing.Size(223, 36);
            this.DateTimePicker1.TabIndex = 5;
            this.DateTimePicker1.Value = new System.DateTime(2026, 4, 3, 6, 33, 19, 175);
            this.DateTimePicker1.ValueChanged += new System.EventHandler(this.guna2DateTimePicker1_ValueChanged);
            // 
            // ButtonAddBooking
            // 
            this.ButtonAddBooking.BackColor = System.Drawing.Color.Transparent;
            this.ButtonAddBooking.BorderRadius = 22;
            this.ButtonAddBooking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ButtonAddBooking.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ButtonAddBooking.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ButtonAddBooking.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ButtonAddBooking.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ButtonAddBooking.FillColor = System.Drawing.Color.LightSkyBlue;
            this.ButtonAddBooking.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonAddBooking.ForeColor = System.Drawing.Color.MidnightBlue;
            this.ButtonAddBooking.HoverState.FillColor = System.Drawing.Color.DarkSlateGray;
            this.ButtonAddBooking.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.ButtonAddBooking.Location = new System.Drawing.Point(558, 373);
            this.ButtonAddBooking.Name = "ButtonAddBooking";
            this.ButtonAddBooking.Size = new System.Drawing.Size(180, 45);
            this.ButtonAddBooking.TabIndex = 6;
            this.ButtonAddBooking.Text = "Add Booking";
            this.ButtonAddBooking.Click += new System.EventHandler(this.ButtonAddBooking_Click);
            // 
            // PanelbookingConstractor
            // 
            this.PanelbookingConstractor.AutoScroll = true;
            this.PanelbookingConstractor.BackColor = System.Drawing.Color.Transparent;
            this.PanelbookingConstractor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.PanelbookingConstractor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelbookingConstractor.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.PanelbookingConstractor.Location = new System.Drawing.Point(0, 0);
            this.PanelbookingConstractor.Margin = new System.Windows.Forms.Padding(0);
            this.PanelbookingConstractor.Name = "PanelbookingConstractor";
            this.PanelbookingConstractor.Size = new System.Drawing.Size(823, 450);
            this.PanelbookingConstractor.TabIndex = 7;
            this.PanelbookingConstractor.WrapContents = false;
            this.PanelbookingConstractor.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelbookingConstractor_Paint);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.guna2Panel1.Controls.Add(this.DateTimePicker1);
            this.guna2Panel1.Controls.Add(this.guna2HtmlLabel1);
            this.guna2Panel1.Controls.Add(this.ComboBoxSeach);
            this.guna2Panel1.Controls.Add(this.TextBoxSearch);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(823, 75);
            this.guna2Panel1.TabIndex = 8;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(12, 400);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(103, 18);
            this.guna2HtmlLabel2.TabIndex = 0;
            this.guna2HtmlLabel2.Text = "Bookings Count :";
            // 
            // labelCount
            // 
            this.labelCount.BackColor = System.Drawing.Color.Transparent;
            this.labelCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCount.Location = new System.Drawing.Point(143, 400);
            this.labelCount.Name = "labelCount";
            this.labelCount.Size = new System.Drawing.Size(43, 18);
            this.labelCount.TabIndex = 9;
            this.labelCount.Text = "?????";
            // 
            // FrmBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(823, 450);
            this.Controls.Add(this.labelCount);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.ButtonAddBooking);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.PanelbookingConstractor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmBooking";
            this.Text = "Booking";
            this.Load += new System.EventHandler(this.FrmBooking_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2ComboBox ComboBoxSeach;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip guna2ContextMenuStrip1;
        private Guna.UI2.WinForms.Guna2TextBox TextBoxSearch;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateTimePicker1;
        private Guna.UI2.WinForms.Guna2Button ButtonAddBooking;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.FlowLayoutPanel PanelbookingConstractor;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel labelCount;
    }
}