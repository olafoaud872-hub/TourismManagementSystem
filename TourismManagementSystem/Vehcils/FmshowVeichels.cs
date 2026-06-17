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

namespace TourismManagementSystem.Vehcils
{
    public partial class FmshowVeichels : Form
    {

        private DataTable _AllVehicels;
        public DataTable dtVehcils;

        public FmshowVeichels()
        {
            InitializeComponent();
            _AllVehicels = ClsVehiclesBussnuss.GetAllVehicles();
            dtVehcils = _AllVehicels.DefaultView.ToTable(false, "vehicle_id", "plate_number", "vehicle_type", "Capacity", "driver_name", "driver_phone", "StatusName", "BrandName",
            "ModelName");

        }

        private void FmshowVeichels_Load(object sender, EventArgs e)
        {

            dataGridView1.DataSource = dtVehcils;
            
            Labelcount.Text = dataGridView1.Rows.Count.ToString();

            // data is found ?
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = " Vehicle ID ";
                dataGridView1.Columns[0].Width = 70;

                dataGridView1.Columns[1].HeaderText = " Plate Number ";
                dataGridView1.Columns[1].Width = 120;

                dataGridView1.Columns[2].HeaderText = " Vehicle type ";
                dataGridView1.Columns[2].Width = 120;

                dataGridView1.Columns[3].HeaderText = "Capacity";
                dataGridView1.Columns[3].Width = 120;

                dataGridView1.Columns[4].HeaderText = " Driver Name";
                dataGridView1.Columns[4].Width = 120;


                dataGridView1.Columns[5].HeaderText = "Driver Phone";
                dataGridView1.Columns[5].Width = 120;


                dataGridView1.Columns[6].HeaderText = "Status Name";
                dataGridView1.Columns[6].Width = 120;


                dataGridView1.Columns[7].HeaderText = "Brand Name";
                dataGridView1.Columns[7].Width = 120;

                dataGridView1.Columns[8].HeaderText = "Model Name";
                dataGridView1.Columns[8].Width = 120;

              

            }

       

        



      
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            FrmVeihcels frm=new FrmVeihcels();
            frm.ShowDialog();
        }

        private void DataGridViewVehcils_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
