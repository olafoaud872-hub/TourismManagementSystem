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
    public partial class ShowCustomerDetails : Form
    {

        private int _CustomerID;
        public ShowCustomerDetails(int Customerid)
        {
            InitializeComponent();
           // ucCustomerDetails1.LoadCustomerInfo(CustomerID);
           _CustomerID=Customerid;
        }

        private void ShowCustomerDetails_Load(object sender, EventArgs e)
        {
            ucCustomerDetails1.LoadCustomerInfo(_CustomerID);
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
