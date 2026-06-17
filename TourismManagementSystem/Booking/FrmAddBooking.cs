using ClsTourismDatabussnis;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheArtOfDevHtmlRenderer.Adapters;
using TourismManagementSystem.Properties;
using static ClsTourismDatabussnis.ClsBookingBusines;

namespace TourismManagementSystem.Booking
{
    public partial class FrmAddBooking : Form
    {
        public FrmAddBooking()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void iconButtonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _BookingID = -1;
        ClsBookingBusines _Booking;

        public FrmAddBooking(int BookingID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _BookingID = BookingID;
        }

        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values
           // _FillSuppliersInComoboBox();
            _FillTripsInComoboBox();
            _FillBookingStatusInComoboBox();
            _FillPaymentStatusInComoboBox();
            if (_Mode == enMode.AddNew)
            {
                labelName.Text = "Add New Booking";
                _Booking = new ClsBookingBusines();
            }
            else
            {
                labelName.Text = "Update Booking";
            }

         

            //we set the max date to 18 years from today, and set the default value the same.
            DateTimePickerBooking.MaxDate = DateTime.Now.AddYears(-18);
            DateTimePickerBooking.Value = DateTimePickerBooking.MaxDate;

            //should not allow adding age more than 100 years
            DateTimePickerBooking.MinDate = DateTime.Now.AddYears(-100);

            //this will set default country to jordan.
            ComboBoxTrips.SelectedIndex = ComboBoxTrips.FindString("Safari&Adventure");
           // ComboBoxSuplaer.SelectedIndex = ComboBoxTrips.FindString("Hurgada Excursions");
        
            TextBoxName.Text = "";
            TextBoxRequests.Text = "";
           
            RadioButtonFemale.Checked = true;
           


        }

        private void _FillTripsInComoboBox()
            
        {
            DataTable dtTrips = ClsTripsBussnss.GetAllTrips();

           ComboBoxTrips.DataSource= dtTrips;
            ComboBoxTrips.DisplayMember = "TripName";
            ComboBoxTrips.ValueMember= "TripID";

        }

        private void _FillPaymentStatusInComoboBox()

        {
            DataTable dtPayment = ClsBookingBusines.GetAllBookingsPaymentTatus();

            foreach (DataRow row in dtPayment.Rows)
            {
                CbPaymentStatus.Items.Add(row["StatusName"]);
            }

        }

      
        private void _FillBookingStatusInComoboBox()
        {
            DataTable dtStatus = ClsBookingBusines.GetAllBookingsTatus();

            foreach (DataRow row in dtStatus.Rows)
            {
                cbBookingStatus.Items.Add(row["StatusName"]);
            }
        }

        private void _LoadData()
        {

            _Booking = ClsBookingBusines.Find(_BookingID);

            if (_Booking == null)
            {
                MessageBox.Show("No Booking with ID = " + _BookingID, "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            //the following code will not be executed if the person was not found
            LabelID.Text = _BookingID.ToString();
            TextBoxpaidAmount.Text =_Booking.PaidAmount.ToString();
            CbPaymentStatus.Text = _Booking.PaymentStatus.ToString();
            cbBookingStatus.Text = _Booking.PaymentStatus.ToString();
            TextBoxName.Text = _Booking.CustomerID.ToString();
          
            DateTimePickerBooking.Value = _Booking.BookingDate;

            //if (.Gendor == 0)
            //    rbMale.Checked = true;
            //else
            //    rbFemale.Checked = true;

         
            ComboBoxTrips.SelectedIndex = ComboBoxTrips.FindString(_Booking.TripInfo.TripName);
            TextBoxRequests.Text=_Booking.requests.ToString();  

        

        }

        private void FrmAddBooking_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void iconButtonSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ComboBoxTrips.SelectedValue == null)
            {
                MessageBox.Show("Please choose the Trip");
                return;
            }

            // 1. ربط البيانات الأساسية
            _Booking.trip_id = (int)ComboBoxTrips.SelectedValue;
            _Booking.BookingDate = DateTimePickerBooking.Value;
            _Booking.requests = TextBoxRequests.Text;

            // 2. ربط المبالغ (تأكدي من تحويلها صح)
            if (!string.IsNullOrEmpty(LabelPrise.Text))
                _Booking.Price = Convert.ToDecimal(LabelPrise.Text);

            if (!string.IsNullOrEmpty(TextBoxpaidAmount.Text))
                _Booking.PaidAmount = Convert.ToDecimal(TextBoxpaidAmount.Text);
            else
                _Booking.PaidAmount = 0; // قيمة افتراضية لو فارغ

            // 3. ربط الحالة (Status)
            _Booking.BookingStatus = (ClsBookingBusines.EnBookingStatus)cbBookingStatus.SelectedIndex;
            _Booking.PaymentStatus = (ClsBookingBusines.EnPaymentStatus)CbPaymentStatus.SelectedIndex;

            //// 4. التعامل مع العميل (مؤقتاً تأكدي إن التكست بوكس فيه رقم موجود في جدول Customers)
            //if (int.TryParse(TextBoxName.Text.Trim(), out int customerID))
            //{
            //    _Booking.CustomerID = customerID;
            //}
            //else
            //{
            //    MessageBox.Show("Please enter a valid Customer ID (Numeric).");
            //    return;
            //}
            //int CustomerID = -1;

            // بننشئ كائن جديد للعميل ونحط فيه الاسم اللي كتبتيه في الشاشة
            ClsCustomersBusinus NewCust = new ClsCustomersBusinus();
            NewCust.FullName = TextBoxName.Text.Trim();

            // بنسيف العميل الأول.. هنا الداتابيز بتديله رقم (ID) تلقائي
            NewCust.Save();

            // السطر ده هو "السحر".. بناخد الرقم اللي الداتابيز لسه مطلعاه حالاً
            // ونخزنه في كائن الحجز عشان يتبعت للـ SQL صح
            _Booking.CustomerID = NewCust.CustomerID;
            // 5. الحفظ
            if (_Booking.Save())
            {
                LabelID.Text = _Booking.booking_id.ToString();
                _Mode = enMode.Update;
                labelName.Text = "Update Booking";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataBack?.Invoke(this, _Booking.booking_id);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        

        private void ComboBoxTrips_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. التأكد أن هناك رحلة مختارة فعلاً
            if (ComboBoxTrips.SelectedItem == null) return;

            // 2. الحصول على الـ DataTable المرتبطة بالكومبو بوكس
            // بما أننا ربطنا الكومبو بوكس بـ DataTable في دالة الـ Fill
            // يمكننا الوصول للبيانات بسهولة
            DataRowView selectedRow = (DataRowView)ComboBoxTrips.SelectedItem;

            // 3. سحب قيمة السعر من العمود اللي اسمه "Price" في قاعدة البيانات
            // تأكدي من كتابة اسم العمود كما هو موجود في SQL بالضبط
            if (selectedRow["Baseprice"] != DBNull.Value)
            {
                decimal price = Convert.ToDecimal(selectedRow["Baseprice"]);
                LabelPrise.Text = price.ToString("N2"); // N2 تعني عرض رقمين عشريين (مثلاً 150.00)
            }
        }
    }
}
