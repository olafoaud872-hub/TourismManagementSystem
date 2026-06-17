using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ClsLayerData;
namespace ClsTourismDatabussnis
{
    public class ClsBookingBussins
    {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            // Properties based on your parameters
            public int ID { get; private set; }
            public int ScheduleID { get; set; }
            public decimal Price { get; set; }
            public int NumAdults { get; set; }
            public int CustomerID { get; set; }
            public int TotalGuests { get; set; }
            public int NumChildren { get; set; }
            public decimal Discount { get; set; }

            public enum enBookingStatus { Pending = 1, Confirmed = 2, Cancelled = 3, Completed = 4 };
            public enBookingStatus BookingStatus { get; set; }

            public decimal PaidAmount { get; set; }

            public enum enPaymentStatus { Pending = 1, Paid = 2, PartiallyPaid = 3, Refunded = 4 };
            public enPaymentStatus PaymentStatus { get; set; }

            public enum enPaymentMethod { Cash = 1, CreditCard = 2, BankTransfer = 3, Other = 4 };
            public enPaymentMethod PaymentMethod { get; set; }

            public enum enBookingSource { Website = 1, Phone = 2, Agency = 3, WalkIn = 4 };
            public enBookingSource BookingSource { get; set; }

            public string BookedBy { get; set; }
            public DateTime BookingDate { get; set; }

            // Private constructors
            private ClsBookingBussins(int id, int schedule_id, int num_adults,
                              int customer_id, int total_guests, int num_children,
                             decimal price ,decimal discount, enBookingStatus booking_status,
                              decimal paid_amount, enPaymentStatus payment_status,
                              enPaymentMethod payment_method, enBookingSource booking_source,
                              string booked_by, DateTime booking_date)
            {
                ID = id;
                ScheduleID = schedule_id;
                Price = price;
                NumAdults = num_adults;
                CustomerID = customer_id;
                TotalGuests = total_guests;
                NumChildren = num_children;
                Discount = discount;
                BookingStatus = booking_status;
                PaidAmount = paid_amount;
                PaymentStatus = payment_status;
                PaymentMethod = payment_method;
                BookingSource = booking_source;
                BookedBy = booked_by;
                BookingDate = booking_date;
                Mode = enMode.Update;
            }

            private ClsBookingBussins()
            {
                ID = -1;
                ScheduleID = -1;
                Price = 0;
                NumAdults = 0;
                CustomerID = -1;
                TotalGuests = 0;
                NumChildren = 0;
                Discount = 0;
                BookingStatus = enBookingStatus.Pending;
                PaidAmount = 0;
                PaymentStatus = enPaymentStatus.Pending;
                PaymentMethod = enPaymentMethod.Cash;
                BookingSource = enBookingSource.Website;
                BookedBy = "";
                BookingDate = DateTime.Now;
                Mode = enMode.AddNew;
            }

            // Public constructors and factory methods
            public static ClsBookingBussins AddNew()
            {
                return new ClsBookingBussins();
            }

            private bool _AddNewBooking()
            {
                // Assuming you have this method in Data Layer
                // I'll create a placeholder - adjust based on your actual Data Layer
                this.ID = ClsBookingData.AddNewBooking(
                    this.ID,
                    this.ScheduleID,
                    this.Price,
                    this.NumAdults,
                    this.CustomerID,
                    this.TotalGuests,
                    this.NumChildren,
                    this.Discount,
                    this.BookingStatus.ToString(),
                    this.PaidAmount,
                    this.PaymentStatus.ToString(),
                    this.PaymentMethod.ToString(),
                    this.BookingSource.ToString(),
                    this.BookedBy,
                    this.BookingDate
                );

                return (this.ID != -1);
            }

            private bool _UpdateBooking()
            {
                return ClsBookingData.UpdateBooking(
                    this.ID,
                    this.ScheduleID,
                     this.NumChildren,
                    this.NumAdults,
                    this.CustomerID,
                    this.TotalGuests,
                    this.NumChildren,
                     this.Price,
                    this.Discount,
                    this.PaidAmount,
                     this.BookingStatus.ToString(),
                    this.PaymentStatus.ToString(),
                    this.PaymentMethod.ToString(),
                    this.BookingSource.ToString(),
                    this.BookedBy,
                    this.BookingDate
                );
            }

        public static ClsBookingBussins Find(int id)
        {
            // These would come from your Data Layer GetBookingInfoByID method
            int schedule_id = -1;
            decimal price = 0;
            int num_adults = 0;
            int customer_id = -1;
            int total_guests = 0;
            int num_children = 0;
            decimal discount = 0;
            string booking_status = "";
            decimal paid_amount = 0;
            string payment_status = "";
            string payment_method = "";
            string booking_source = "";
            string booked_by = "";
                DateTime booking_date = DateTime.Now;

                // Assuming you have this method in Data Layer
                bool isFound = ClsBookingData.GetBookingInfoByID(
                    id,
                    ref schedule_id,
                    ref num_adults,
                    ref customer_id,
                    ref num_children,
                    ref total_guests,
                    ref price,
                    ref discount,
                    ref paid_amount,
                    ref booking_status,
                    ref payment_status,
                    ref payment_method,
                    ref booking_source,
                    ref booked_by,
                    ref booking_date
                );

                if (isFound)
                {
                    // Parse enums from strings
                    enBookingStatus status = (enBookingStatus)Enum.Parse(typeof(enBookingStatus), booking_status);
                    enPaymentStatus payStatus = (enPaymentStatus)Enum.Parse(typeof(enPaymentStatus), payment_status);
                    enPaymentMethod payMethod = (enPaymentMethod)Enum.Parse(typeof(enPaymentMethod), payment_method);
                    enBookingSource source = (enBookingSource)Enum.Parse(typeof(enBookingSource), booking_source);

                    return new ClsBookingBussins(
                        id,
                        schedule_id,
                        price,
                        num_adults,
                        customer_id,
                        total_guests,
                        num_children,
                        discount,
                        status,
                        paid_amount,
                        payStatus,
                        payMethod,
                        source,
                        booked_by,
                        booking_date
                    );
                }
                else
                {
                    return null;
                }
            }

            public bool Cancel()
            {
                this.BookingStatus = enBookingStatus.Cancelled;
                this.BookingDate = DateTime.Now;

                if (Mode == enMode.Update)
                {
                    return ClsBookingData.UpdateStatus(this.ID, this.BookingStatus.ToString());
                }
                return false;
            }

      
            public bool Confirm()
            {
                this.BookingStatus = enBookingStatus.Confirmed;

                if (Mode == enMode.Update)
                {
                    return ClsBookingData.UpdateStatus(this.ID, this.BookingStatus.ToString());
                }

                return false;
            }

            public bool SetCompleted()
            {
                this.BookingStatus = enBookingStatus.Completed;

                if (Mode == enMode.Update)
                {
                    return ClsBookingData.UpdateStatus(this.ID, this.BookingStatus.ToString());
                }

                return false;
            }

            public bool Save()
            {
                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewBooking())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:
                        return _UpdateBooking();
                }

                return false;
            }

            public bool Delete()
            {
                return ClsBookingData.DeleteBooking(this.ID);
            }

           

            // Business Logic Methods
            public decimal CalculateTotalAmount()
            {
                return this.Price - this.Discount;
            }

            public decimal CalculateBalanceDue()
            {
                return CalculateTotalAmount() - this.PaidAmount;
            }

            public bool IsFullyPaid()
            {
                return this.PaidAmount >= CalculateTotalAmount();
            }

            public bool IsPaymentPending()
            {
                return this.PaymentStatus == enPaymentStatus.Pending;
            }

            public void MakePayment(decimal amount, enPaymentMethod method)
            {
                this.PaidAmount += amount;
                this.PaymentMethod = method;

                if (this.PaidAmount >= CalculateTotalAmount())
                {
                    this.PaymentStatus = enPaymentStatus.Paid;
                }
                else if (this.PaidAmount > 0)
                {
                    this.PaymentStatus = enPaymentStatus.PartiallyPaid;
                }

                // Auto-save if in Update mode
                if (Mode == enMode.Update)
                {
                    this.Save();
                }
            }

            public int CalculateTotalGuests()
            {
                // If TotalGuests is not being calculated automatically
                return this.NumAdults + this.NumChildren;
            }

            public bool ValidateGuestCount()
            {
                // Ensure TotalGuests matches sum of adults and children
                return this.TotalGuests == (this.NumAdults + this.NumChildren);
            }

            public bool CanBeCancelled()
            {
                return this.BookingStatus == enBookingStatus.Pending ||
                       this.BookingStatus == enBookingStatus.Confirmed;
            }

            public string GetStatusText()
            {
                switch (this.BookingStatus)
                {
                    case enBookingStatus.Pending:
                        return "قيد الانتظار";
                    case enBookingStatus.Confirmed:
                        return "مؤكد";
                    case enBookingStatus.Cancelled:
                        return "ملغى";
                    case enBookingStatus.Completed:
                        return "مكتمل";
                    default:
                        return "غير معروف";
                }
            }

            public string GetPaymentStatusText()
            {
                switch (this.PaymentStatus)


{
                case enPaymentStatus.Pending:
                        return "قيد الدفع";
                    case enPaymentStatus.Paid:
                        return "مدفوع بالكامل";
                    case enPaymentStatus.PartiallyPaid:
                        return "مدفوع جزئياً";
                    case enPaymentStatus.Refunded:
                        return "تم الاسترداد";
                    default:
                        return "غير معروف";
                    }
                }

                // Validation methods
                public bool ValidateBooking()
                {
                    if (this.ScheduleID <= 0)
                        return false;

                    if (this.CustomerID <= 0)
                        return false;

                    if (this.Price < 0)
                        return false;

                    if (this.NumAdults < 0)
                        return false;

                    if (this.TotalGuests <= 0)
                        return false;

                    if (this.NumChildren < 0)
                        return false;

                    if (!ValidateGuestCount())
                        return false;

                    return true;
                }

                // Clone method
                public ClsBookingBussins Clone()
                {
                    return new ClsBookingBussins(
                        this.ID,
                        this.ScheduleID,
                        this.Price,
                        this.NumAdults,
                        this.CustomerID,
                        this.TotalGuests,
                        this.NumChildren,
                        this.Discount,
                        this.BookingStatus,
                        this.PaidAmount,
                        this.PaymentStatus,
                        this.PaymentMethod,
                        this.BookingSource,
                        this.BookedBy,
                        this.BookingDate
                    );
                }

        // Override ToString
        public override string ToString()
            {
                return $"Booking #{ID} - Customer: {CustomerID} - Status: {GetStatusText()} - Amount: {CalculateTotalAmount():C}";
            }

            // Static helper methods
            public static bool DoesCustomerHaveActiveBooking(int customerId)
            {
                // You need to implement this in Data Layer
                return false; // Placeholder
            }

            public static int CountBookingsByStatus(enBookingStatus status)
            {
                // You need to implement this in Data Layer
                return 0; // Placeholder
            }

            public static decimal CalculateTotalRevenue()
            {
                // You need to implement this in Data Layer
                return 0; // Placeholder
            }
        }
    }





