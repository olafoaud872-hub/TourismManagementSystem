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

namespace TourismManagementSystem.Customers
{
    public partial class frmQuotas : Form
    {
        public frmQuotas()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. التأكد إن الضغطة على صف حقيقي فيه بيانات مش على رأس الجدول (Header)
            if (e.RowIndex >= 0)
            {
                // 2. سحب الصف اللي أنتِ ضغطتِ عليه حالياً
                DataGridViewRow row = DataGridViewDelegate.Rows[e.RowIndex];

                // 3. توزيع البيانات على الـ Labels اللي فوق بالترتيب المريح 
                // (ملحوظة: غيري الأرقام اللي بين القوسين [ ] حسب ترتيب الأعمدة الحقيقي اللي ظاهر قدامك في الجدول)

                labelName.Text = row.Cells[1].Value?.ToString(); // العمود الأول في الجدول (مثلاً الاسم)
                LabelCurrently.Text = row.Cells[4].Value?.ToString(); // العمود الثاني في الجدول
                LabelTotal.Text = row.Cells[3].Value?.ToString(); // العمود الثالث في الجدول
                LabelTrip.Text = row.Cells[2].Value?.ToString(); // العمود الرابع في الجدول
                LabelAvailab.Text = row.Cells[5].Value?.ToString(); // العمود الخامس في الجدول
               // LabelStutas.Text = row.Cells[5].Value?.ToString(); // العمود السادس في الجدول
            }
        }
        //private void _RefreshRealTimeQuotaReport()
        //{

        //    // 2. سحب القيم الحالية من الكومبو بوكس والـ NumericUpDown
        //    int delegateID = (int)Cbname.SelectedValue;
        //    int tripTypeID = (int)CbtripType.SelectedValue;
        //    int requestedSeats = (int)NpDcount.Value;

        //    // 3. استدعاء الداتا عبر طبقة البزنس (الـ SP المشترك اللي عملناه)
        //    DataTable dtReport = ClsDelegatebussnuss.GetDelegateReoprt();

        //    // 4. لو الـ SP رجع داتا، نملأ المربعات فوراً
        //    if (dtReport.Rows.Count > 0)
        //    {
        //        DataRow row = dtReport.Rows[0];

        //        // توزيع البيانات على الـ Labels حسب أسامي الأعمدة في الـ SP
        //        labelName.Text = row["DelegateName"].ToString();
        //        LabelTrip.Text = row["TripTypeName"].ToString();
        //        LabelAvailab.Text = row["CurrentlyUsed"].ToString();
        //        LabelCurrently.Text = row["TotalQuota"].ToString();
        //        LabelTotal.Text = row["AvailableRemaining"].ToString();
        //        LabelStutas.Text = row["Status"].ToString();

        //        // لمسة "Chic": تغيير لون الحالة (أخضر لو مسموح وأحمر لو الحصة لا تكفي)
        //        if (row["Status"].ToString() == "Allowed" || row["Status"].ToString() == "مسموح")
        //            LabelStutas.ForeColor = Color.Green;
        //        else
        //            LabelStutas.ForeColor = Color.Red;
        //    }
        //    else
        //    {
        //        // لو المندوب ده ملوش أي حصة متسجلة أصلاً في الداتابيز للشهر ده
        //        LabelCurrently.Text = "0";
        //        LabelTotal.Text = "0";
        //        LabelAvailab.Text = "0";
        //        LabelStutas.Text = "No Quota Assigned";
        //        LabelStutas.ForeColor = Color.Orange;
        //    }
        //}

        private void LoadCustomerDetails(int delegateID, int tripTypeID)
        {
            // استدعاء البيانات من طبقة البيزنس (بناءً على السطر اللي كان ضارب عندك)
            DataTable dtReport = ClsDelegatebussnuss.GetDelegateReoprt();

            if (dtReport != null && dtReport.Rows.Count > 0)
            {
                DataRow row = dtReport.Rows[0];

                // توزيع البيانات في الخانات [??????] بالترتيب
                labelName.Text = row["CustomerName"].ToString();      // خانة الاسم
                LabelCurrently.Text = row["CurrentlyStatus"].ToString();   // خانة الحالي
                LabelTotal.Text = row["TotalQuota"].ToString();        // خانة الكوتة الكلية
                LabelTrip.Text = row["TripName"].ToString();          // خانة الرحلة
                LabelAvailab.Text = row["AvailableSeats"].ToString();    // خانة المتبقي
                LabelStutas.Text = row["Status"].ToString();            // خانة الحالة
            }
            else
            {
                MessageBox.Show("لم يتم العثور على بيانات لهذا العميل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        //private void _FillEmployNameInComoboBox()
        //{
        //    DataTable dtName = ClsEmpoyeesBussnuss.GetAllEmployees();

        //    foreach (DataRow row in dtName.Rows)
        //    {
        //        Cbname.Items.Add(row["full_nameEmployee"]);
        //    }
        //}
        //private void _FillEmployTripsInComoboBox()
        //{
        //    DataTable dtName = ClsTripsBussnss.GetAllTrips();

        //    foreach (DataRow row in dtName.Rows)
        //    {
        //        CbtripType.Items.Add(row["TripName"]);
        //    }
        //}

        private void _FillEmployNameInComoboxBox()
        {
            DataTable dtName = ClsEmpoyeesBussnuss.GetAllEmployees();

            // الربط المباشر بالجدول عشان يقرأ النص والـ ID مع بعض
            Cbname.DataSource = dtName;
            Cbname.DisplayMember = "full_nameEmployee"; // الاسم اللي هيظهر للمستخدم
            Cbname.ValueMember = "employee_id";         // الـ ID اللي الكود هيقراه في الخلفية
        }

        private void _FillEmployTripsInComoboxBox()
        {
            DataTable dtName = ClsTripsBussnss.GetAllTrips();

            // الربط المباشر لجدول الرحلات
            CbtripType.DataSource = dtName;
            CbtripType.DisplayMember = "TripName"; // الاسم اللي هيظهر للمستخدم
            CbtripType.ValueMember = "TripID"; // تأكدي إن الحروف دي مطابقة لاسم العمود في الـ Database للرحلة
        }
        private void frmQuotas_Load(object sender, EventArgs e)
        {

            _FillEmployNameInComoboxBox();
            _FillEmployTripsInComoboxBox();
            DataGridViewDelegate.DataSource = ClsDelegatebussnuss.GetAllDelegate();
            //Cbname.DataSource = ClsEmpoyeesBussnuss.GetAllEmployees();
            //Cbname.DisplayMember = "full_nameEmployee";
            //Cbname.ValueMember = "employee_id";
            //CbtripType.DataSource = ClsTripsBussnss.GetAllTrips();
            //CbtripType.DisplayMember = "TripName";
            //CbtripType.ValueMember = "TripTypeID";
            Cbname.SelectedIndex = -1;
            CbtripType.SelectedIndex= -1;
        }

        private void Cbname_SelectedIndexChanged(object sender, EventArgs e)
        {
          //  _RefreshRealTimeQuotaReport();
        }

        private void CbtripType_SelectedIndexChanged(object sender, EventArgs e)
        {
          //  _RefreshRealTimeQuotaReport();
        }

        private void NpDcount_ValueChanged(object sender, EventArgs e)
        {
           // _RefreshRealTimeQuotaReport();
        }

        private void ButtonConfirm_Click(object sender, EventArgs e)
        {
            // 1. سحب القيم من عناصر الواجهة بأمان
            int delegateID = Cbname.SelectedValue != null ? (int)Cbname.SelectedValue : -1;
            int tripTypeID = CbtripType.SelectedValue != null ? (int)CbtripType.SelectedValue : -1;
            DateTime bookingDate = guna2DateTimePicker1.Value;
            int requestedSeats = (int)NpDcount.Value;

            // 2. التحقق من المدخلات (Validation Checks)
            if (delegateID == -1 || tripTypeID == -1)
            {
                MessageBox.Show("Please select both the Delegate Name and Trip Type first.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (requestedSeats <= 0)
            {
                MessageBox.Show("Please specify the number of requested seats.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. إنشاء كائن جديد وتعبئة الخصائص طبقاً لجدول البيانات والـ Business Layer عندك
            ClsDelegatebussnuss newBooking = new ClsDelegatebussnuss();

            // ربط الخصائص (تأكدي من مطابقة الحروف الكبيرة والصغيرة للـ Properties في كلاس البيزنس)
            newBooking.DelegateID = delegateID;
            newBooking.TripTypeID = tripTypeID;
            newBooking.MonthDate = bookingDate;
            // إذا كنتِ تقومي بزيادة الكاونتر الحالي بعدد المقاعد الجديدة:
            newBooking.CurrentCount = requestedSeats;

            // ضبط المود ليكون إضافة حجز جديد
            newBooking.Mode = ClsDelegatebussnuss.enMode.AddNew;

            // 4. استدعاء دالة الحفظ المعتمدة على الـ Mode
            if (newBooking.Save())
            {
                // رسالة النجاح بالإنجليزية كما طلبتِ
                MessageBox.Show("Booking confirmed and new turn added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. تحديث الـ DataGridView فوراً لرؤية السطر الجديد


                // 6. إعادة تصفير عداد المقاعد
                NpDcount.Value = 0;
            }
            else
            {
                // رسالة الفشل بالإنجليزية
                MessageBox.Show("Failed to confirm booking. Please verify the data or check the remaining quota.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
