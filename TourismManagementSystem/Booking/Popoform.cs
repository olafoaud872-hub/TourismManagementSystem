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

namespace TourismManagementSystem.Booking
{
    public partial class Popoform : Form
    {

      
        public Popoform(string customerName, string tripName, string date, string status)
        {
            InitializeComponent();


            // حطي البيانات في الـ Labels عل طول أول ما الفورم تتبني
            Labelname.Text = customerName;
            Labeltripname.Text = tripName;
            Labeldate.Text     = date;
          
            Labelstutas.Text   = status;

            Labeltotal.Text = "55";
            //Labelstutas.Text = Booking.BookingStatus.ToString();
            Labelguest.Text = "2";
        }






        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Popoform_Load(object sender, EventArgs e)
        {
           
        }
    }
}
