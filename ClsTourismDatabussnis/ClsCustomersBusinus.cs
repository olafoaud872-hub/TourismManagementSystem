using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClsTourismDatabussnis
{
    public class ClsCustomersBusinus
    {



            public int CustomerID { get; set; }
            public int NationalityID { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
        public string NationaltyName {  get; set; }
            public DateTime RegistrationDate { get; set; }


            public ClsCustomersBusinus()
            {
                CustomerID = -1;
                NationalityID = -1;
            NationaltyName = "";
                FullName = "";
                Phone = "";
                Email = "";
                Address = "";
                RegistrationDate = DateTime.Now;
            }
        public ClsCustomersBusinus(int CustomerID, string NationalityName)
        {
            this.CustomerID = CustomerID;
            this.NationaltyName = NationalityName;
            // ممكن تكملي باقي الخصائص بقيم افتراضية أو تسيبيها
        }

        public bool AddNewCustomer()
            {
                return ClsCustomers.AddCustomer(
                   
                    this.FullName,
                    this.Phone,
                    this.Email,
                    this.Address,
                    this.RegistrationDate);
            }


            public bool UpdateCustomer()
            {
                return ClsCustomers.UpdateCustomer(
                    this.CustomerID,
                    this.NationalityID,
                    this.FullName,
                    this.Phone,
                    this.Email,
                    this.Address);
            }


            public static bool DeleteCustomer(int CustomerID)
            {
                return ClsCustomers.DeleteCustomer(CustomerID);
            }


            public static DataTable GetAllCustomers()
            {
                return ClsCustomers.GetAllCustomers();
            }


            public static DataTable GetCustomersFromView()
            {
                return ClsCustomers.GetAllCustomers();
            }

        public static ClsCustomersBusinus Find2(int CustomerID)
        {
            string CustomerName = "";

            if (ClsCustomers.GetNationaltyInfoByID(CustomerID, ref CustomerName))

                return new ClsCustomersBusinus(CustomerID, CustomerName);
            else
                return null;

        }


        public static ClsCustomersBusinus Find(int CustomerID)
            {

               
          
                string FullName = "";
                string Phone = "";
                string Email = "";
                string Address = "";
                DateTime RegistrationDate =DateTime.Today;


                if (ClsCustomers.GetCustomerByID(
                    CustomerID,
                   
                    ref FullName,
                    ref Phone,
                    ref Email,
                    ref Address,
                    ref RegistrationDate))
                {

                ClsCustomersBusinus Customer =
                        new ClsCustomersBusinus();

                    Customer.CustomerID = CustomerID;
                  
                    Customer.FullName = FullName;
                    Customer.Phone = Phone;
                    Customer.Email = Email;
                    Customer.Address = Address;
                    Customer.RegistrationDate = RegistrationDate;

                    return Customer;
                }

                return null;
            }

        public bool Save()
        {

            if (this.CustomerID == -1)
            {
                return ClsCustomers.AddCustomer(
                  
                    this.FullName,
                    this.Phone,
                    this.Email,
                    this.Address,
                    this.RegistrationDate
                );
            }

            else
            {
                return ClsCustomers.UpdateCustomer(
                    this.CustomerID,
                    this.NationalityID,
                    this.FullName,
                    this.Phone,
                    this.Email,
                    this.Address
                );
            }

        }

    }
    }

