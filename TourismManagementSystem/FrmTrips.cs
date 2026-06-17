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

namespace TourismManagementSystem
{
    public partial class FrmTrips : Form
    {
        private DataTable _Alltrips;
        public DataTable dttrips;
        public FrmTrips()
        {
            InitializeComponent();
           _Alltrips = ClsTripsBussnss.GetAllTrips();
            dttrips = _Alltrips.DefaultView.ToTable(false, "TripID", "TripCode", "TripName", "Destination", "StartDate", "EndDate", "Baseprice", "status",
            "CurrentBookings", "notes");

        }
 
        private void buttonclose_Click(object sender, EventArgs e)
        {
            Close();
        }

     

        private void FrmTrips_Load(object sender, EventArgs e)
        {
           
            dataGridViewtrips.DataSource = dttrips;
            ComboBoxSearch.SelectedIndex = 0;
            labelcount.Text = dataGridViewtrips.Rows.Count.ToString();

            // data is found ?
            if (dataGridViewtrips.Rows.Count > 0)
            {
                dataGridViewtrips.Columns[0].HeaderText = " Trip ID ";
                dataGridViewtrips.Columns[0].Width = 70;

                dataGridViewtrips.Columns[1].HeaderText = " Trip Code ";
                dataGridViewtrips.Columns[1].Width = 120;

                dataGridViewtrips.Columns[2].HeaderText = " Trip Name ";
                dataGridViewtrips.Columns[2].Width = 120;

                dataGridViewtrips.Columns[3].HeaderText = "Destination";
                dataGridViewtrips.Columns[3].Width = 120;

                dataGridViewtrips.Columns[4].HeaderText = " Start Date ";
                dataGridViewtrips.Columns[4].Width = 120;


                dataGridViewtrips.Columns[5].HeaderText = "End Date";
                dataGridViewtrips.Columns[5].Width = 120;


                dataGridViewtrips.Columns[6].HeaderText = "Base price";
                dataGridViewtrips.Columns[6].Width = 120;


                dataGridViewtrips.Columns[7].HeaderText = "status";
                dataGridViewtrips.Columns[7].Width = 120;

                dataGridViewtrips.Columns[8].HeaderText = "CurrentBookings";
                dataGridViewtrips.Columns[8].Width = 120;

                dataGridViewtrips.Columns[9].HeaderText = "notes";
                dataGridViewtrips.Columns[9].Width = 120;
            }
        }
  
        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            string filterCoulm = "";
            switch(ComboBoxSearch.Text)
            {
                case "Trip ID":
                    filterCoulm = "TripID";
                    break;
                case "Trip Name":
                    filterCoulm = "TripName";
                    break;
                case "Destination":
                    filterCoulm = "Destination";
                    break;
                default:
                    filterCoulm = "None";
                    break;

            }
            if(textBoxSearch.Text.Trim()=="" || filterCoulm== "None")
            {

                dttrips.DefaultView.RowFilter = string.Format("[{0}]={1}",filterCoulm,textBoxSearch);


            }else
            {
                dttrips.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", filterCoulm, textBoxSearch);
            }
            labelcount.Text= dataGridViewtrips.Rows.Count.ToString();
        }

        private void ComboBoxSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxSearch.Visible = (ComboBoxSearch.Text != "None");
            if(textBoxSearch.Visible)
            {
                textBoxSearch.Text = "";
                textBoxSearch.Focus();

            }
        }
    }
}
