using ClsTourismDatabussnis;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TourismManagementSystem.Booking
{
    public partial class FrmBooking : Form
    {
        public FrmBooking()
        {
            InitializeComponent();
           // this.DoubleBuffered = true;
          // DisplayAllBookings();
        }

        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // التاريخ اللي المستخدم اختاره من الأداة
            DateTime selectedDate = DateTimePicker1.Value.Date;

            foreach (Control control in PanelbookingConstractor.Controls)
            {
                if (control is UC_BookingItem item)
                {
                    // بنحول النص اللي في لابل التاريخ جوه اليوزر كنترول لتاريخ حقيقي عشان نقارنه
                    // تأكدي إن اسم اللابل lblBookingDate وإنه Public
                    DateTime itemDate;
                    bool isValidDate = DateTime.TryParse(item.LabelDate.Text, out itemDate);

                    if (isValidDate)
                    {
                        // لو التاريخ مطابق للي اخترناه، يظهر.. غير كدة يختفي
                        item.Visible = (itemDate.Date == selectedDate);
                    }
                }
            }


        }
        // 1. ميثود لعرض الحجوزات
        public async void DisplayAllBookings()
        {
            // hiden 
            PanelbookingConstractor.Visible = false;
            // 1. نظف الـ Panel الأول
            PanelbookingConstractor.Controls.Clear();

            // 2. السطر ده هو "السر" في السرعة
            // البرنامج هنا مش "هيتجمد"، هيفضل شغال والبيانات بتتحمل في الخلفية
            DataTable dtBookings = await ClsBookingBusines.GetFullBooking();

            // 3. لما الداتا توصل، نبدأ نرسمها

            List<UC_BookingItem> item = new List<UC_BookingItem>();

           // PanelbookingConstractor.SuspendLayout();

            foreach (DataRow row in dtBookings.Rows)
            {
                UC_BookingItem bookingItem = new UC_BookingItem();
                bookingItem.LoadDataFromRow(row);
               item.Add(bookingItem);
            }

            PanelbookingConstractor.Controls.AddRange(item.ToArray());
            PanelbookingConstractor.Visible=true;

            labelCount.Text = dtBookings.Rows.Count.ToString();
        }
        private void FrmBooking_Load(object sender, EventArgs e)
        {
            DisplayAllBookings();
            this.ActiveControl = null;
            ComboBoxSeach.SelectedIndex = 0;

        }

        private void PanelbookingConstractor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ButtonAddBooking_Click(object sender, EventArgs e)
        {
            FrmAddBooking frmAdd= new FrmAddBooking();


            frmAdd.ShowDialog();
            DisplayAllBookings();
        }
  
        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            TextBoxSearch.Visible = (ComboBoxSeach.Text != "None");
            if (TextBoxSearch.Visible)
            {
                TextBoxSearch.Text = "";
                TextBoxSearch.Focus();

            }
        }

        private void TextBoxSearch_TextChanged_1(object sender, EventArgs e)
        {

            string searchText = TextBoxSearch.Text.Trim().ToLower();

            // بنلف على كل يوزر كنترول موجود جوه البانل
            foreach (Control control in PanelbookingConstractor.Controls)
            {
                if (control is UC_BookingItem item)
                {
                    // لو التكست بوكس فاضي، اظهر كل العناصر
                    if (string.IsNullOrEmpty(searchText))
                    {
                        item.Visible = true;
                        continue;
                    }

                    bool isMatch = false;

                    // بنشوف المختار في الكومبوبوكس ونقارن (تأكدي من الكلمات بالظبط)
                    if (ComboBoxSeach.Text.Trim() == "ID")
                    {
                        // بنقارن الـ ID (تأكدي إن الـ Label واخد Modifiers -> Public)
                        isMatch = item.ID.Text.Contains(searchText);
                    }
                    else if (ComboBoxSeach.Text.Trim() == "Customer Name")
                    {
                        isMatch = item.Name.ToLower().Contains(searchText);
                    }

                    // دي أهم سطر: بيخفي أو يظهر العنصر بناءً على النتيجة
                    item.Visible = isMatch;
                }
            }

            // تحديث العداد
            labelCount.Text = PanelbookingConstractor.Controls.Cast<Control>().Count(c => c.Visible).ToString();
        }
            }


        }

