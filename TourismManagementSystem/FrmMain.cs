using ClsTourismDatabussnis;
using Guna.UI2.WinForms;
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
    public partial class FrmMain : Form
    {

    
        public FrmMain()
        {
            InitializeComponent();
          
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            labeldate.Text = DateTime.Today.ToString("dddd/MMMM dd/yyyy");

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void newBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {

        }
            }
    }

