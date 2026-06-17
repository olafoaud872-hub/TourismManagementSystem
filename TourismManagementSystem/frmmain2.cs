using ClsTourismDatabussnis;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TourismManagementSystem.Booking;
using TourismManagementSystem.Customers;
using TourismManagementSystem.Users;
using TourismManagementSystem.Vehcils;


namespace TourismManagementSystem
{
    public partial class frmmain2 : Form
    {
        FrmLogin _frmLogin;
        private DataTable _AllBooking;
        private DataTable _Booking;
        private int _CurrentBookingID = 0;
      
        int CurrentUserid;
        public frmmain2(FrmLogin frm)
        {
          
             _frmLogin = frm;

             InitializeComponent();
            this.IsMdiContainer= true;

            _AllBooking = ClsBookingBusines.GetAllBookings();
            _Booking = _AllBooking.DefaultView.ToTable(false, "customer_id", "trip_id", "total_amount", "booking_date", "booking_status");
        
        }

        private void LoadBooking()
        {
            DataTable dt = ClsBookingBusines.GetNextPendingBookings();

            if (dt != null && dt.Rows.Count > 0)
            {
                Labelcustomer.Text = dt.Rows[0]["customer_name"].ToString();
                labeltrip.Text = dt.Rows[0]["TripName"].ToString();
                labelDate.Text = dt.Rows[0]["booking_date"].ToString();

                _CurrentBookingID = Convert.ToInt32(dt.Rows[0]["booking_id"]);
            }
            else
            {
                Labelcustomer.Text = "";
                labeltrip.Text = "";
                labelDate.Text = "";

               // MessageBox.Show("No pending bookings");
            }
        }
        private void OpenForm(Form childForm)
        {
            
            // إخفاء الداش بورد أولاً
            panelDashbord.Visible = false;

            // إعدادات الفورم الجديد
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // إضافة الفورم للبانل الرئيسي إذا لم يكن مضافاً من قبل
            if (!PanelMain.Controls.Contains(childForm))
            {
                PanelMain.Controls.Add(childForm);
            }

            childForm.BringToFront();
            childForm.Show();
        }

        private void _RefreshBokkingList()
        {

            _Booking = ClsBookingBusines.GetAllBookingDetails();
            DataGridViewbooking.DataSource = _Booking;
            // تعيين الهيدرز
            DataGridViewbooking.Columns["CustomerName"].HeaderText = "Name";
            DataGridViewbooking.Columns["TripName"].HeaderText = "Trip";
            DataGridViewbooking.Columns["total_amount"].HeaderText = "Total Amount";
            DataGridViewbooking.Columns["booking_date"].HeaderText = "Date";
            DataGridViewbooking.Columns["booking_status"].HeaderText = "Status";

            DataGridViewbooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
    

        private void frmmain2_Load(object sender, EventArgs e)
        {
            if (ClsGlobal.CurrentUser != null)
            {
                CurrentUserid = ClsGlobal.CurrentUser.UserID;
                Labeluser.Text = ClsGlobal.CurrentUser.UserName;
            }
            else
            {
                MessageBox.Show("Current User is NULL");
                return;
            }
                guna2NotificationPaint1.TargetControl = ButtonNotivcation;
            _RefreshBokkingList(); 
        
            LabelTotalRevenue.Text=ClsPaymentsBussnuss.GetTotalPayments().ToString();
            LabelDaysReve.Text = ClsPaymentsBussnuss.GetTodayPaymentsCount().ToString();
            Labeluser.Text = ClsGlobal.CurrentUser.UserName;
            LoadBooking();
            LBuserName.Text = ClsGlobal.CurrentUser.UserName;
        }

      
        
        private void Buttonhome_Click(object sender, EventArgs e)
        {
            // أولاً: نخفي أي فورم (Trip, Customer, etc) تم فتحه سابقاً داخل البانل الرئيسي
            foreach (Control ctrl in PanelMain.Controls)
            {
                if (ctrl is Form f)
                {
                    f.Hide(); // أو f.Close() إذا كنتِ لا تريدين الاحتفاظ ببياناته في الخلفية
                }
            }

            // ثانياً: نُظهر بانل الداش بورد الذي يحتوي على كل تصميمك
            panelDashbord.Visible = true;
            panelDashbord.BringToFront(); // لضمان ظهوره في المقدمة
        }
        private void ButtonOpenTrips_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmTrips());
            LabelHome.Text = "Trips Section ";
        }

        private void ButtonopenCustomer_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmCustomers());
            LabelHome.Text = "Customer Section ";
        }

        private void ButtonopenBooking_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmBooking());
            LabelHome.Text = "Booking Section ";
        }

        private void Panelheader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ButtonopenVehicles_Click(object sender, EventArgs e)
        {
            OpenForm(new FmshowVeichels());
            LabelHome.Text = "Vehicles Section ";
        }

        private void ButtonNotivcation_Click(object sender, EventArgs e)
        {
            guna2ContextMenuStrip1.Show(ButtonNotivcation,0,ButtonNotivcation.Height);
        }

        private void LabelTotalRevenue_Click(object sender, EventArgs e)
        {

        }

        private void panelDashbord_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ButtonOk_Click(object sender, EventArgs e)
        {
            ClsBookingBusines.ApproveBooking(_CurrentBookingID, ClsGlobal.CurrentUser.UserID);

            MessageBox.Show("Booking Approved");

            LoadBooking(); // يجيب اللي بعده مباشرة

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            // 1. اسحبي النصوص المكتوبة حالياً في الكارت قدامك على الشاشة
            string name = Labelcustomer.Text; // حطي اسم الـ Label اللي شايل اسم سارة برة
            string trip = labeltrip.Text;     // الـ Label اللي شايل اسم الرحلة
           
            string date = Convert.ToDateTime(labelDate.Text).ToShortDateString();// الـ Label اللي شايل التاريخ 4/3/2008
            string status = "Pending Approval";

            // 2. ابعتي البيانات دي جوة القوسين للفورم الجديدة مباشرة!
            Booking.Popoform frm = new Booking.Popoform(name, trip, date, status);

            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();

        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            ClsBookingBusines.RejectBooking(_CurrentBookingID, ClsGlobal.CurrentUser.UserID);
           // LoadBooking(); // يجيب اللي بعده مباشرة
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {


            OpenForm(new FrmUserDetils());
            LabelHome.Text = " User Details  ";

           
        }

        private void ButtonopenFinance_Click(object sender, EventArgs e)
        {
            OpenForm(new frmQuotas());
            LabelHome.Text = " Delegate Quota Management ";
        }

        //private void LBuserName_Click(object sender, EventArgs e)
        //{
        //    LBuserName.Text = ClsGlobal.CurrentUser.UserName;
        //}

        private void ButtonOUT_Click(object sender, EventArgs e)
        {
            ClsGlobal.CurrentUser = null;
            FrmLogin frm=new FrmLogin();
            frm.Show();
            this.Close();
        }

        private void labelDate_Click(object sender, EventArgs e)
        {

        }
    }
    }

