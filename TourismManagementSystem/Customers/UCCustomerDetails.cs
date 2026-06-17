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
using TourismManagementSystem.Properties;

namespace TourismManagementSystem.Customers
{
    public partial class UCCustomerDetails : UserControl
    {

        private ClsCustomersBusinus _Customer;

        private int _CustomerID = -1;

        public int CustomerID
        {
            get { return _CustomerID; }
        }

        public ClsCustomersBusinus SelectedCustomerInfo
        {
            get { return _Customer; }
        }
        public UCCustomerDetails()
        {
            InitializeComponent();
        }

        public void LoadCustomerInfo(int customerid)
        {
            _Customer = ClsCustomersBusinus.Find(customerid);
            if (_Customer == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Customer with CustomerID = " + customerid.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }


        private void _FillPersonInfo()
        {
            linkLabelEdit.Enabled = true;
            _CustomerID = _Customer.CustomerID;
            LabelID.Text = _Customer.CustomerID.ToString();
            LabelAddress.Text = _Customer.Address;
            Labeldate.Text = _Customer.RegistrationDate.ToString("dd-MMM-yyyy");
            LabelEmail.Text = _Customer.Email;
           // LabelNationl.Text = ClsCustomersBusinus.Find2(_Customer.NationalityID).NationaltyName.ToString();
            LabelPhone.Text = _Customer.Phone;
            LabelName.Text = _Customer.FullName;
           
        }

        public void ResetPersonInfo()
        {
            _CustomerID = -1;
            LabelName.Text = "[????]";
            LabelPhone.Text = "[????]";
            LabelNationl.Text = "[????]";

            LabelEmail.Text = "[????]";
            Labeldate.Text = "[????]";
            LabelAddress.Text = "[????]";
            LabelID.Text = "[????]";
     
        

        }

        private void linkLabelEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
