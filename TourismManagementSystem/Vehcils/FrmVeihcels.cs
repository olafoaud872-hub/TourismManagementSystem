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
using static ClsTourismDatabussnis.ClsBookingBusines;

namespace TourismManagementSystem.Vehcils
{
    public partial class FrmVeihcels : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        public enum enGendor { Male = 0, Female = 1 };

        private enMode _Mode;
        private int _vehcilID = -1;
        ClsVehiclesBussnuss _Vehcila;
        public FrmVeihcels()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public FrmVeihcels(int VeihcelID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _vehcilID = VeihcelID;
        }


        private void iconButtonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

       
        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values
            _FillModelInComoboBox();
            _FillPrandInComoboBox();
            _FillStatusInComoboBox();
            _FillVehcilsTypeInComoboBox();
            if (_Mode == enMode.AddNew)
            {
             
                _Vehcila = new ClsVehiclesBussnuss();
            }
            else
            {
                LabelAddress.Text = "Update Vehicles";
            }



            //we set the max date to 18 years from today, and set the default value the same.
            DateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);
            DateTimePicker1.Value = DateTimePicker1.MaxDate;

            //should not allow adding age more than 100 years
            DateTimePicker1.MinDate = DateTime.Now.AddYears(-100);


            TextBoxID.Text = "";
            TextBoxphone.Text = "";
            TextBoxPlateNumber.Text = "";
            TextBoxdriverName.Text = "";



        }

 

        private void _FillPrandInComoboBox()

        {
            DataTable dtPayment = ClsVehiclesBussnuss.GetAllVehicles();

            foreach (DataRow row in dtPayment.Rows)
            {
                ComboBoxbrandName.Items.Add(row["BrandName"]);
            }

        }

        private void _FillVehcilsTypeInComoboBox()
        {
            DataTable dtCountries = ClsVehiclesBussnuss.GetAllVehicles();

            foreach (DataRow row in dtCountries.Rows)
            {
                ComboBoxType.Items.Add(row["vehicle_type"]);
            }
        }

        private void _FillStatusInComoboBox()
        {
            DataTable dtCountries = ClsVehiclesBussnuss.GetAllVehicles();

            foreach (DataRow row in dtCountries.Rows)
            {
                ComboBoxstatus.Items.Add(row["StatusName"]);
            }
        }
      

        private void _FillModelInComoboBox()
        {
            DataTable dtCountries = ClsVehiclesBussnuss.GetAllVehicles();

            foreach (DataRow row in dtCountries.Rows)
            {
                ComboBoxModelName.Items.Add(row["ModelName"]);
            }
        }
        private void _LoadData()
        {

            _Vehcila = ClsVehiclesBussnuss.Find(_vehcilID);

            if (_Vehcila == null)
            {
                MessageBox.Show("No Vehicles with ID = " + _vehcilID, "Vehicle Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            // عرض البيانات في التكست بوكس
            TextBoxID.Text = _vehcilID.ToString();
            TextBoxPlateNumber.Text = _Vehcila.PlateNumber;
            TextBoxdriverName.Text = _Vehcila.DriverName;
            TextBoxphone.Text = _Vehcila.DriverPhone;

            // ربط الكومبو بوكس بالقيم (تأكدي من أسماء الخصائص في كلاس الـ Business)
            ComboBoxbrandName.Text = _Vehcila.brandName;
            ComboBoxModelName.Text = _Vehcila.ModelID.ToString();

            // لو الكومبو بوكس مربوط بـ DataSource (ID)
            ComboBoxType.SelectedValue = _Vehcila.VehicleType;
            ComboBoxstatus.Text = _Vehcila.StatusID.ToString();

            // التاريخ
            DateTimePicker1.Value = _Vehcila.CreatedDate;


        }


        private void guna2Button3_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void ComboBoxbrandName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {

            // 1. التحقق من صحة البيانات (Validation)
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please fill all required fields correctly!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. تعبئة الكائن بالبيانات من الفورم
            _Vehcila.PlateNumber = TextBoxPlateNumber.Text.ToString();
            _Vehcila.DriverName = TextBoxdriverName.Text.Trim();
            _Vehcila.DriverPhone = TextBoxphone.Text.Trim();

            // بالنسبة للكومبو بوكس:
            if (ComboBoxModelName.SelectedValue != null)

                _Vehcila.ModelID = (int)ComboBoxModelName.SelectedValue;
            if (ComboBoxbrandName.SelectedValue != null)
            {
                // اسندي القيمة للـ ID وليس للاسم النصي
                _Vehcila.ModelID = (int)ComboBoxbrandName.SelectedValue;
            }
            // لو بتستخدمي ID للنوع (وهو الأفضل)

            _Vehcila.VehicleType = ComboBoxType.Text;
          
            if(ComboBoxstatus.SelectedValue != null)
            {
                _Vehcila.StatusID=(int)ComboBoxstatus.SelectedValue;
            }
            _Vehcila.CreatedDate = DateTimePicker1.Value;

            // 3. عملية الحفظ (إضافة أو تعديل)
            if (_Vehcila.Save())
            {
                TextBoxID.Text = _Vehcila.VehicleID.ToString();

                // تغيير وضع الفورم إلى "تعديل" بعد الحفظ لأول مرة
                _Mode = enMode.Update;
                LabelAddress.Text = "Update Vehicle Info";

                MessageBox.Show("Vehicle Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // إرجاع الـ ID للفورم الأساسية لو محتاجة تحدثي الـ Grid
                DataBack?.Invoke(this, _Vehcila.VehicleID);
            }
            else
            {
                MessageBox.Show("Error: Data was not saved successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void FrmVeihcels_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();

        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {

            TextBoxdriverName.Clear();
            TextBoxphone.Clear();
            TextBoxPlateNumber.Clear();
           
            // إرجاع الكومبوبوكس للحالة الأولى
            ComboBoxModelName.SelectedItem = null;
           // ComboBoxstatus.SelectedIndex = 0;
            ComboBoxbrandName.SelectedItem = null;
            ComboBoxType.SelectedItem = null;
            ComboBoxstatus.SelectedItem = null;
            // إرجاع الرقم للقيمة الافتراضية
            NumericUpDowncapacity.Minimum=1;



            // وضع التركيز على أول خانة ليبدأ المستخدم من جديد
            ComboBoxType.Focus();
        }
    }
}
