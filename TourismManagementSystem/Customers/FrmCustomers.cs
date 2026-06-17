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
    public partial class FrmCustomers : Form
    {
        private DataTable _AllCustomers;
        public DataTable dtCustomers;
        public FrmCustomers()
        {
            InitializeComponent();
            _AllCustomers = ClsCustomersBusinus.GetAllCustomers();
            dtCustomers = _AllCustomers.DefaultView.ToTable(false, "customer_id", "full_name",  "phone", "email", "address", "registration_date");

        }


        private void FrmCustomers_Load(object sender, EventArgs e)
        {
            dataGridViewCustomer.DataSource = dtCustomers;
            ComboBoxSearch.SelectedIndex = 0;

            // data is found ?
            if (dataGridViewCustomer.Rows.Count > 0)
            {
                dataGridViewCustomer.Columns[0].HeaderText = " ID ";
                dataGridViewCustomer.Columns[0].Width = 60;

                dataGridViewCustomer.Columns[1].HeaderText = " Name";
                dataGridViewCustomer.Columns[1].Width = 120;

             
                dataGridViewCustomer.Columns[2].HeaderText = "Phone";
                dataGridViewCustomer.Columns[2].Width = 120;

                dataGridViewCustomer.Columns[3].HeaderText = " Email";
                dataGridViewCustomer.Columns[3].Width = 120;


                dataGridViewCustomer.Columns[4].HeaderText = "Address";
                dataGridViewCustomer.Columns[4].Width = 120;


                dataGridViewCustomer.Columns[5].HeaderText = "Registration Date";
                dataGridViewCustomer.Columns[5].Width = 120;




            }
        }


        private void TextBoxSearch_TextChanged(object sender, EventArgs e)
        {

            string filterCoulm = "";
            switch (ComboBoxSearch.Text)
            {
                case "CustomerID":
                    filterCoulm = "customer_id";
                    break;
            
                case "FullName":
                    filterCoulm = "full_name";
                    break;
                default:
                    filterCoulm = "None";
                    break;

            }
            if (TextBoxSearch.Text.Trim() == "" || filterCoulm == "None")
            {
                dtCustomers.DefaultView.RowFilter = string.Format("[{0}]={1}", filterCoulm, TextBoxSearch);

            }
            else
            {
                dtCustomers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", filterCoulm, TextBoxSearch);
            }

        }
        private void ComboBoxSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextBoxSearch.Visible = (ComboBoxSearch.Text != "None");
            if (TextBoxSearch.Visible)
            {
                TextBoxSearch.Text = "";
                TextBoxSearch.Focus();

            }
        }
           
        

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int customerID = (int)dataGridViewCustomer.CurrentRow.Cells[0].Value;
            Form frm = new ShowCustomerDetails(customerID);
            frm.ShowDialog();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. أول حاجة بنجيب الـ ID بتاع الكاستمر اللي إحنا واقفين عليه في الجدول
            int customerID = (int)dataGridViewCustomer.CurrentRow.Cells[0].Value;

            // 2. بنطلع رسالة تأكيد احترافية نسأله: هل أنت متأكد؟
            if (MessageBox.Show("Are you sure you want to delete this customer?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                // 3. بننادي على دالة الحذف اللي في البيزنس لير اللي أنتِ عملتيها
                if (ClsCustomersBusinus.DeleteCustomer(customerID))
                {
                    MessageBox.Show("Customer deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. هنا بنعمل ريفريش للجدول عشان السطر المحذوف يختفي فوراً
                    // (تأكدي من اسم دالة الـ Refresh عندك، لو اسمها مختلف غيري الاسم ده)
                    _RefreshCustomersList();
                }
                else
                {
                    MessageBox.Show("Failed to delete customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void _RefreshCustomersList()
        {
            // بنسحب البيانات الجديدة بعد الحذف
            _AllCustomers = ClsCustomersBusinus.GetAllCustomers();

            // بنحولها لجدول بنفس الأعمدة
            dtCustomers = _AllCustomers.DefaultView.ToTable(false, "customer_id", "full_name", "phone", "email", "address", "registration_date");

            // بنربط الجدول الجديد بالـ DataGridView عشان يعرض التحديث فوراً
            dataGridViewCustomer.DataSource = dtCustomers;
        }
    }
    }

