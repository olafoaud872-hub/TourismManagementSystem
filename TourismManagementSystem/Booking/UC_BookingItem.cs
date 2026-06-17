using ClsTourismDatabussnis;
using FontAwesome.Sharp;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TourismManagementSystem.Booking
{
    public partial class UC_BookingItem : UserControl
    {
        public UC_BookingItem()
        {
            InitializeComponent();
            this.Height = 60;


            // السطرين دول هما اللي هيقضوا على "الهالة" والرعشة في الرسم
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);

            // عشان السهم اللي مضايقك عند الطرف يختفي (بيشيل الفوكس التلقائي)
            this.ActiveControl = null;
        }

       

       

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            // 1. نتحقق من الارتفاع الحالي لليوزر كنترول
            if (this.Height == 60)
            {
                // 2. لو كان مقفول: نفتحه ونلف السهم
                this.Height = 150;
                iconPictureBox1.Rotation = 90; // بيلف الأيقونة 180 درجة
            }
            else
            {
                // 3. لو كان مفتوح: نقفله ونرجع السهم لوضعه الأصلي
                this.Height = 60;
                iconPictureBox1.Rotation = 0; // يرجع السهم للوضع 0
            }

        }


public void SetBookingData(string id, string customerName, string tripName, string status, string date, string paid, string balance,string Employee,string request,string PaymentsStatus)
        {
            // الجزء الظاهر (وش القفص)
            ID.Text = "#" + id;
            Labelname.Text = customerName;
            LbTripName.Text = tripName;
            LabelDate.Text = date;

            // ضبط الـ Chip للحالة
            guna2Chip1.Text = status;
            if (status.ToLower() == "confirmed")
            {
                guna2Chip1.FillColor = Color.FromArgb(192, 255, 192); // أخضر
                guna2Chip1.ForeColor = Color.Green;
            }
            else
            {
                guna2Chip1.FillColor = Color.FromArgb(255, 192, 192); // أحمر
                guna2Chip1.ForeColor = Color.Red;
            }

            // الجزء المستخبي (الدور التاني)
            LabelPaid.Text = paid + " EGP";
            Labelbalance.Text = balance + " EGP";
            Labelemployee.Text = Employee;
            Labelrequest.Text = request;
            Labelpayment.Text = PaymentsStatus;
        }




public void LoadDataFromRow(DataRow row)
    {
            // 1. البيانات الأساسية (اللي في السطر اللي فوق)
            ID.Text = "#" + row["booking_id"].ToString();
    
            Labelname.Text = row["full_name"].ToString();
         
            LbTripName.Text = row["TripName"].ToString();
      
        

            // تحويل التاريخ لشكل شيك (يوم-شهر-سنة)
            LabelDate.Text = Convert.ToDateTime(row["booking_date"]).ToString("dd-MM-yyyy");

        // 2. ضبط الـ Chip (الحالة)
        string status = row["booking_status"].ToString();
        guna2Chip1.Text = status;
        // لو الحالة confirmed خليها أخضر، غير كده خليها برتقالي أو أحمر
        guna2Chip1.FillColor = (status.ToLower() == "confirmed") ? Color.LightGreen : Color.LightSalmon;
          
            // 3. البيانات المستخبية (اللي بتظهر لما نفتح السهم)
            LabelPaid.Text = row["total_amount"].ToString() + " EGP";
            Labelbalance.Text = row["Balance"].ToString() + " EGP"; 
          //  Labelemployee.Text = row["full_nameEmployee"].ToString();
            Labelrequest.Text = row["special_requests"].ToString();
            Labelpayment.Text = row["payment_status"].ToString();


           // LabelNationl.Text = ClsCustomersBusinus.Find2(_Customer.NationalityID).NationaltyName.ToString();
        }
}
}
