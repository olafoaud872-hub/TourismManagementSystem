//using ClsLayerData;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ClsTourismDatabussnis
//{
//    public class ClsActivityBookingBussniss
//    {


//        public enum EnMode { AddNew = 0, Update = 1 };
//        public enum enActivityBookingStatus { Pending = 1, Confirmed = 2, Cancelled = 3, Completed = 4, NoShow = 5 };
//        public enum enPaymentStatus { Pending = 1, Partial = 2, Paid = 3, Refunded = 4 };

//        public EnMode Mode = EnMode.AddNew;
//        public int ActivityBookingID { get; set; }
//        public int BookingID { get; set; }
//        public ClsBookingData BookingInfo { get; set; }
//        public int ActivityID { get; set; }
//        public ClsActivityBookingBussniss ActivityInfo { get; set; }
//        public DateTime ActivityDate { get; set; }
//        public int NumberOfParticipants { get; set; }
//        public decimal TotalCost { get; set; }
//        public enActivityBookingStatus Status { get; set; }
//        public enPaymentStatus PaymentStatus { get; set; }
//        public string Notes { get; set; }
//        public int BookedByUserID { get; set; }
//        public ClsUserData BookedByUserInfo { get; set; }
//        public DateTime CreatedDate { get; set; }
//        public DateTime? ModifiedDate { get; set; }
      
//        // Computed Properties
//        public string StatusText
//        {
//            get
//            {
//                switch (Status)
//                {
//                    case enActivityBookingStatus.Pending:
//                        return "قيد الانتظار";
//                    case enActivityBookingStatus.Confirmed:
//                        return "مؤكد";
//                    case enActivityBookingStatus.Cancelled:
//                        return "ملغي";
//                    case enActivityBookingStatus.Completed:
//                        return "مكتمل";
//                    case enActivityBookingStatus.NoShow:
//                        return "لم يحضر";
//                    default:
//                        return "غير معروف";
//                }
//            }
//        }

//        public string PaymentStatusText
//        {
//            get
//            {
//                switch (PaymentStatus)
//                {
//                    case enPaymentStatus.Pending:
//                        return "قيد الدفع";
//                    case enPaymentStatus.Partial:
//                        return "مدفوع جزئياً";
//                    case enPaymentStatus.Paid:
//                        return "مدفوع بالكامل";
//                    case enPaymentStatus.Refunded:
//                        return "تم الاسترداد";
//                    default:
//                        return "غير معروف";
//                }
//            }
//        }

//        public string ActivityName => ActivityInfo?.ActivityName ?? "غير محدد";
//       //ublic string CustomerName => BookingInfo?.CustomerName ?? "غير محدد";

//        public decimal PricePerPerson
//        {
//            get
//            {
//                if (NumberOfParticipants > 0)
//                    return TotalCost / NumberOfParticipants;
//                return 0;
//            }
//        }

//        public bool IsUpcoming => ActivityDate > DateTime.Now && Status == enActivityBookingStatus.Confirmed;
//        public bool IsPast => ActivityDate < DateTime.Now;
//        public bool IsConfirmed => Status == enActivityBookingStatus.Confirmed;
//        public bool IsCancellable => Status == enActivityBookingStatus.Pending || Status == enActivityBookingStatus.Confirmed;
//        public bool IsPaid => PaymentStatus == enPaymentStatus.Paid;
//        public bool HasBalance => PaymentStatus == enPaymentStatus.Partial || PaymentStatus == enPaymentStatus.Pending;
//        public bool CanMarkAsCompleted => Status == enActivityBookingStatus.Confirmed && IsPast;


//        // Constructor for Add New Mode
//        public ClsActivityBookingBussniss()
//        {
//            this.ActivityBookingID = -1;
//            this.BookingID = -1;
//            this.ActivityID = -1;
//            this.ActivityDate = DateTime.Now.AddDays(1);
//            this.NumberOfParticipants = 1;
//            this.TotalCost = 0;
//            this.Status = enActivityBookingStatus.Pending;
//            this.PaymentStatus = enPaymentStatus.Pending;
//            this.Notes = "";
//            this.BookedByUserID = -1;
//            this.CreatedDate = DateTime.Now;
//            this.ModifiedDate = null;

//            Mode = EnMode.AddNew;
//        }

//        // Constructor for Update Mode
//        public ClsActivityBookingBussniss(int activityBookingID, int bookingID, int activityID,
//                                           DateTime activityDate, int numberOfParticipants,
//                                           decimal totalCost, enActivityBookingStatus status,
//                                           enPaymentStatus paymentStatus, string notes,
//                                           int bookedByUserID, DateTime createdDate,
//                                           DateTime? modifiedDate)
//        {
//            this.ActivityBookingID = activityBookingID;
//            this.BookingID = bookingID;
//            this.ActivityID = activityID;
//            this.ActivityDate = activityDate;
//            this.NumberOfParticipants = numberOfParticipants;
//            this.TotalCost = totalCost;
//            this.Status = status;
//            this.PaymentStatus = paymentStatus;
//            this.Notes = notes;
//            this.BookedByUserID = bookedByUserID;
//            this.CreatedDate = createdDate;
//            this.ModifiedDate = modifiedDate;

//            // Load related objects
//            this.BookingInfo = ClsBookingBusines.fkingID);
//            this.ActivityInfo = ClsActivityBookingBussniss.Find(activityID);
//            this.BookedByUserInfo = ClsUsers.Find(bookedByUserID);

//            Mode = EnMode.Update;
//        }

//        // Business Methods
//        public bool Confirm()
//        {
//            if (Status == enActivityBookingStatus.Pending)
//            {
//                Status = enActivityBookingStatus.Confirmed;
//                return Save();
//            }
//            return false;
//        }

//        public bool Cancel(string cancellationReason = "", decimal refundPercentage = 0)
//        {
//            if (IsCancellable)
//            {
//                if (!string.IsNullOrEmpty(cancellationReason))
//                {
//                    if (!string.IsNullOrEmpty(Notes))
//                        Notes += $"\nسبب الإلغاء: {cancellationReason}";
//                    else
//                        Notes = $"سبب الإلغاء: {cancellationReason}";

//                    if (refundPercentage > 0)
//                        Notes += $"\nنسبة الاسترداد: {refundPercentage}%";
//                }

//                Status = enActivityBookingStatus.Cancelled;

//                // Update payment status if refund
//                if (refundPercentage > 0 && IsPaid)
//                    PaymentStatus = enPaymentStatus.Refunded;

//                return Save();
//            }
//            return false;
//        }

//        public bool MarkAsCompleted()
//        {
//            if (CanMarkAsCompleted)
//            {
//                Status = enActivityBookingStatus.Completed;
//                return Save();
//            }
//            return false;
//        }

//        public bool MarkAsNoShow()
//        {
//            if (Status == enActivityBookingStatus.Confirmed && IsPast)
//            {
//                Status = enActivityBookingStatus.NoShow;
//                return Save();
//            }
//            return false;
//        }

//        public bool UpdatePaymentStatus(enPaymentStatus newStatus, decimal amountPaid = 0)


//        {
//            PaymentStatus = newStatus;

//            // Update notes if payment received
//            if (newStatus == enPaymentStatus.Paid || newStatus == enPaymentStatus.Partial)
//            {
//                string paymentNote = $"تم سداد {amountPaid} جنيهاً في {DateTime.Now:yyyy-MM-dd}";

//                if (!string.IsNullOrEmpty(Notes))
//                    Notes += $"\n{paymentNote}";
//                else
//                    Notes = paymentNote;
//            }

//            return Save();
//        }

//        public bool AddPayment(decimal amount, string paymentMethod, string receiptNumber = "")
//        {
//            try
//            {
//                // Calculate remaining balance
//                decimal totalPaid = GetTotalPaid() + amount;
//                decimal remainingBalance = TotalCost - totalPaid;

//                // Update payment status
//                if (totalPaid >= TotalCost)
//                    PaymentStatus = enPaymentStatus.Paid;
//                else if (totalPaid > 0)
//                    PaymentStatus = enPaymentStatus.Partial;
//                else
//                    PaymentStatus = enPaymentStatus.Pending;

//                // Add payment note
//                string paymentNote = $"دفعة: {amount} جنيهاً بتاريخ {DateTime.Now:yyyy-MM-dd}";
//                if (!string.IsNullOrEmpty(paymentMethod))
//                    paymentNote += $" - طريقة الدفع: {paymentMethod}";
//                if (!string.IsNullOrEmpty(receiptNumber))
//                    paymentNote += $" - رقم الإيصال: {receiptNumber}";

//                if (!string.IsNullOrEmpty(Notes))
//                    Notes += $"\n{paymentNote}";
//                else
//                    Notes = paymentNote;

//                return Save();
//            }
//            catch (Exception)
//            {
//                return false;
//            }
//        }

//        public decimal GetTotalPaid()
//        {
//            // This should query from Payments table
//            // For now, return based on payment status
//            return PaymentStatus == enPaymentStatus.Paid ? TotalCost :
//                   PaymentStatus == enPaymentStatus.Partial ? TotalCost * 0.5m : 0;
//        }

//        public decimal GetBalanceDue()
//        {
//            return TotalCost - GetTotalPaid();
//        }

//        // Private Data Access Methods
//        private bool _AddNewActivityBooking()
//        {
//            // Calculate total cost if not provided
//            if (TotalCost == 0 && ActivityInfo != null)
//            {
//                TotalCost = ActivityInfo.PricePerPerson * NumberOfParticipants;
//            }

//            this.ActivityBookingID = ClsActivityBookingsData.AddNewActivityBooking(
//                bookingID: this.BookingID,
//                activityID: this.ActivityID,
//                activityDate: this.ActivityDate,
//                numberOfParticipants: this.NumberOfParticipants,
//                totalCost: this.TotalCost,
//                status: this.Status.ToString(),
//                paymentStatus: this.PaymentStatus.ToString(),
//                notes: this.Notes,
//                bookedByUserID: this.BookedByUserID
//            );

//            return (this.ActivityBookingID != -1);
//        }

//        private bool _UpdateActivityBooking()
//        {
//            return ClsActivityBookingsData.UpdateActivityBooking(
//                activityBookingID: this.ActivityBookingID,
//                bookingID: this.BookingID,
//                activityID: this.ActivityID,
//                activityDate: this.ActivityDate,
//                numberOfParticipants: this.NumberOfParticipants,
//                totalCost: this.TotalCost,
//                status: this.Status.ToString(),
//                paymentStatus: this.PaymentStatus.ToString(),
//                notes: this.Notes,
//                bookedByUserID: this.BookedByUserID
//            );
//        }

//        // Static Methods
//        public static ClsActivityBookingBussniss Find(int activityBookingID)
//        {
//            int bookingID = -1, activityID = -1, numberOfParticipants = 0, bookedByUserID = -1;
//            DateTime activityDate = DateTime.Now, createdDate = DateTime.Now;
//            decimal totalCost = 0;
//            string status = "", paymentStatus = "", notes = "";
//            DateTime? modifiedDate = null;

//            bool isFound = ClsActivityBookingsData.GetActivityBookingInfoByID(
//                activityBookingID,
//                ref  bookingID,
//                ref  activityID,
//                ref  activityDate,
//                ref  numberOfParticipants,
//                ref  totalCost,
//                ref  status,
//                ref  paymentStatus,
//                ref  notes,
//                ref  createdDate
//            );

//            if (isFound)
//            {
//                enActivityBookingStatus bookingStatus = ParseBookingStatus(status);
//                enPaymentStatus payStatus = ParsePaymentStatus(paymentStatus);

//                return new ClsActivityBookingBussniss(
//                    activityBookingID: activityBookingID,
//                    bookingID: bookingID,
//                    activityID: activityID,
//                    activityDate: activityDate,
//                    numberOfParticipants: numberOfParticipants,
//                    totalCost: totalCost,
//                    status: bookingStatus,
//                    paymentStatus: payStatus,
//                    notes: notes,
//                    bookedByUserID: bookedByUserID,
//                    createdDate: createdDate,
//                    modifiedDate: modifiedDate
//                );
//            }
//            else
//                return null;
//        }

//        public bool Save()
//        {
//            switch (Mode)
//            {
//                case EnMode.AddNew:
//                    if (_AddNewActivityBooking())
//                    {
//                        Mode = EnMode.Update;
//                        return true;
//                    }
//                    else
//                    {
//                        return false;
//                    }

//                case EnMode.Update:
//                    return _UpdateActivityBooking();
//            }

//            return false;
//        }

//        public bool Delete()
//        {
//            return ClsActivityBookingsData.DeleteActivityBooking(this.ActivityBookingID);
//        }

//        public static bool IsActivityBookingExists(int activityBookingID)
//        {
//            return Find(activityBookingID) != null;
//        }

//        public static List<ClsActivityBookingBussniss> GetAllActivityBookings()
//        {
//            List<ClsActivityBookingBussniss> bookingsList = new List<ClsActivityBookingBussniss>();

//            var dt = ClsActivityBookingsData.GetAllActivityBookings();

//            foreach (DataRow row in dt.Rows)
//            {
//                int activityBookingID = Convert.ToInt32(row["activity_booking_id"]);
//                var booking = Find(activityBookingID);
//                if (booking != null)
//                    bookingsList.Add(booking);
//            }

//            return bookingsList;
//        }

//        public static List<ClsActivityBookingBussniss> GetActivityBookingsByBooking(int bookingID)
//        {
//            List<ClsActivityBookingBussniss> bookingsList = new List<ClsActivityBookingBussniss>();

//            var dt = ClsActivityBookingsData.GetActivityBookingsByBooking(bookingID);

//            foreach (DataRow row in dt.Rows)
//            {
//                int activityBookingID = Convert.ToInt32(row["activity_booking_id"]);
//                var booking = Find(activityBookingID);
//                if (booking != null)
//                    bookingsList.Add(booking);
//            }

//            return bookingsList;
//        }

//        public static List<ClsActivityBookingBussniss> GetActivityBookingsByActivity(int activityID)
//        {
//            List<ClsActivityBookingBussniss> bookingsList = new List<ClsActivityBookingBussniss>();

//            var dt = ClsActivityBookingsData.GetActivityBookingsByActivity(activityID);

//            foreach (DataRow row in dt.Rows)
//            {
//                int activityBookingID = Convert.ToInt32(row["activity_booking_id"]);
//                var booking = Find(activityBookingID);
//                if (booking != null)
//                    bookingsList.Add(booking);
//            }

//            return bookingsList;
//        }


//    }
//}
