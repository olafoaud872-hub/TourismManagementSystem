using ClsLayerData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ClsTourismDatabussnis.ClsBookingBusines;

namespace ClsTourismDatabussnis
{
    public class ClsBookingBusines
    {


        public enum EnMode { AddNew = 0, Update = 1 };
        public enum EnBookingStatus { Pending = 1, Confirmed = 2, Cancelled = 3, Completed = 4, NoShow = 5 };
        public enum EnPaymentStatus { Pending = 1, Partial = 2, Paid = 3, Refunded = 4 };
        public enum EnPaymentMethod { Cash = 1, CreditCard = 2, BankTransfer = 3, Online = 4 };

        public EnMode Mode = EnMode.AddNew;
        public int booking_id { get; set; }
        public int trip_id { get; set; }
        public ClsTripsBussnss TripInfo;
        public int CustomerID { get; set; }
        public int employeeId { get; set; }
        public decimal Price { get; set; }
        public decimal PaidAmount { get; set; }
        public string requests { get; set; }
        public DateTime BookingDate { get; set; }
        public EnBookingStatus BookingStatus { get; set; }
        public EnPaymentStatus PaymentStatus { get; set; }
        public EnPaymentMethod PaymentMethod { get; set; }

        // Constructor للـ AddNew
        public ClsBookingBusines()
        {
            this.booking_id = -1;
            this.CustomerID = -1;
            this.trip_id = -1;
            this.employeeId = -1;
            this.Price = 0;
            this.PaidAmount = 0;
            this.requests = "";
            this.BookingStatus = EnBookingStatus.Pending;
            this.PaymentStatus = EnPaymentStatus.Pending;
            this.BookingDate = DateTime.Now;
            Mode = EnMode.AddNew;
        }

        // Constructor للـ Update
        public ClsBookingBusines(int id, int trip_id, int customerID, decimal price, decimal paidAmount,
            EnBookingStatus bookingStatus, EnPaymentStatus paymentStatus, int employeeId, DateTime bookingDate, string requests)
        {
            this.booking_id = id;
            this.trip_id = trip_id;
            this.CustomerID = customerID;
            this.Price = price;
            this.PaidAmount = paidAmount;
            this.BookingStatus = bookingStatus;
            this.PaymentStatus = paymentStatus;
            this.employeeId = employeeId;
            this.BookingDate = bookingDate;
            this.requests = requests;
            Mode = EnMode.Update;
        }

        private bool _AddNewBooking()
        {
            this.booking_id = ClsBookingData.AddNewBooking(
                 this.CustomerID,
                 this.trip_id,
                 this.BookingDate,
                 this.Price,
              
              
                 this.requests,
                 this.employeeId
            );
            return (this.booking_id != -1);
        }

        // تعديل الدالة لترجع bool بدلاً من string عشان تشتغل في الـ Save
        private bool _UpdateBooking()
        {
            // تحديث حالة الدفع تلقائياً قبل الحفظ (Business Logic)
            string pStatus = (PaidAmount >= Price) ? "Paid" : (PaidAmount > 0 ? "Partial" : "Pending");
           
            return ClsBookingData.UpdateBooking(
                this.booking_id,
                this.CustomerID,
                this.trip_id,
                this.BookingDate,
                this.Price,
                this.PaidAmount,
                pStatus,
                this.BookingStatus.ToString(),
                this.requests,
                this.employeeId
            );
        }

        public static ClsBookingBusines Find(int bookingID)
        {
            int customer_id = -1, t_id = -1, e_id = -1;
            decimal price = 0, paid_amount = 0;
            string b_status = "", p_status = "", reqs = "";
            DateTime b_date = DateTime.Now;

            bool isFound = ClsBookingData.GetBookingInfoByID(
                bookingID, ref customer_id, ref t_id, ref price, ref paid_amount,
                ref b_status, ref p_status, ref e_id, ref reqs, ref b_date
            );
            if (isFound)
            {
                return new ClsBookingBusines(
                    bookingID, t_id, customer_id, price, paid_amount,
                    ParseBookingStatus(b_status), ParsePaymentStatus(p_status), e_id, b_date, reqs
                );
            }
            return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case EnMode.AddNew:
                    if (_AddNewBooking())
                    {
                        Mode = EnMode.Update;
                        return true;
                    }
                    return false;

                case EnMode.Update:
                    return _UpdateBooking();
            }
            return false;
        }

        // Helper Methods
        public static EnBookingStatus ParseBookingStatus(string status)
        {
            if (Enum.TryParse(status, true, out EnBookingStatus result)) return result;
            return EnBookingStatus.Pending;
        }

        public static EnPaymentStatus ParsePaymentStatus(string status)
        {
            if (Enum.TryParse(status, true, out EnPaymentStatus result)) return result;
            return EnPaymentStatus.Pending;
        }
        public static void ApproveBooking(int id, int empId)
        {
            ClsBookingData.UpdateBookingStatus(id, "Confirmed", empId);
        }

        public static void RejectBooking(int id, int empId)
        {
            ClsBookingData.UpdateBookingStatus(id, "Cancelled", empId);
        }
        public static DataTable GetPendingBookings()
        {

            return ClsBookingData.GetNextPendingBooking();
        }

        public static DataTable GetNextPendingBookings()
        {

            return ClsBookingData.GetNextPendingBooking();
        }
        public static DataTable GetAllBookings() => ClsBookingData.GetAllBooking();
        public static DataTable GetAllBookingsTatus() => ClsBookingData.GetAllStatus();
        public static DataTable GetAllBookingsPaymentTatus() => ClsBookingData.GetAllPaymentStatus();
        public bool Delete() => ClsBookingData.DeleteBooking(this.booking_id);
        
     public bool Delete2()
        {
            return ClsBookingData.DeleteBooking(this.booking_id);
        }

        //public static bool IsBookingExists(int bookingID)
        //{
        //    return Find(bookingID) != null;
        //}

        public static bool UpdateBookingStatus(int bookingID, string newStatus)
        {
            return ClsBookingData.UpdateStatus(bookingID, newStatus);
        }
        public static DataTable GetAllBookingDetails()
        {
            return ClsBookingData.GetAllBookingDetails();
        }

        // Helper Methods for Parsing
        //public static EnBookingStatus ParseBookingStatus(string status)
        //{
        //    if (Enum.TryParse(status, true, out EnBookingStatus result))
        //        return result;
        //    return EnBookingStatus.Pending;
        //}

        //public static EnPaymentStatus ParsePaymentStatus(string status)
        //{
        //    if (Enum.TryParse(status, true, out EnPaymentStatus result))
        //        return result;
        //    return EnPaymentStatus.Pending;
        //}

        public static EnPaymentMethod ParsePaymentMethod(string method)
        {
            if (Enum.TryParse(method, true, out EnPaymentMethod result))
                return result;
            return EnPaymentMethod.Cash;
        }






        // Statistics Methods
        public static DataTable GetBookingStatistics()
        {
            return ClsBookingData.GetAllBooking(); // يمكن تطوير هذه الدالة للحصول على إحصائيات
        }
        //public static DataTable GetFullBooking()
        //{
        //    return ClsBookingData.GetFullBookingDetails(); // يمكن تطوير هذه الدالة للحصول على إحصائيات
        //}

        public static async Task<DataTable> GetFullBooking()
        {

            // بنقول للبرنامج: شغل الدالة القديمة دي في خلفية منفصلة (Thread) ورجعلي النتيجة
            return await Task.Run(() => ClsBookingData.GetFullBookingDetails());
        }
        public static int GetTotalBookingsCount()
        {
            return ClsBookingData.GetAllBooking().Rows.Count;
        }

        public static decimal GetTotalRevenue()
        {
            DataTable dt = ClsBookingData.GetAllBooking();
            decimal totalRevenue = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal price = Convert.ToDecimal(row["price"]);
                decimal discount = Convert.ToDecimal(row["discount"]);
                totalRevenue += (price - discount);
            }

            return totalRevenue;
        }
    }


}
    
     

    
       
  
