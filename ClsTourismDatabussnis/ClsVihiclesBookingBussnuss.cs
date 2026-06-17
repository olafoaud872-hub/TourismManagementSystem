//using ClsLayerData;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ClsTourismDatabussnis
//{
//    public class ClsVihiclesBookingBussnuss
//    {

//            public enum EnMode { AddNew = 0, Update = 1 };
//            public enum EnBookingStatus { Pending = 1, Confirmed = 2, Cancelled = 3, Completed = 4 };
//            public enum EnVehicleType { Car = 1, Bus = 2, Van = 3, SUV = 4, Truck = 5 };

//            public EnMode Mode = EnMode.AddNew;
//            public int BookingID { get; set; }
  
//            public int TripID { get; set; }
//            public int VehicleID { get; set; }
//            public DateTime BookingDate { get; set; }
//            public DateTime FromDate { get; set; }
//            public DateTime ToDate { get; set; }
//            public decimal CostPerDay { get; set; }
//            public decimal TotalCost { get; set; }
//            public EnBookingStatus Status { get; set; }
 
//            public DateTime CreatedAt { get; set; }
//            public DateTime? UpdatedAt { get; set; }

//            // Computed Properties
//            public int BookingDays => (ToDate - FromDate).Days;
//            public string StatusText
//            {
//                get
//                {
//                    switch (Status)
//                    {
//                        case EnBookingStatus.Pending: return "قيد الانتظار";
//                        case EnBookingStatus.Confirmed: return "مؤكد";
//                        case EnBookingStatus.Cancelled: return "ملغي";
//                        case EnBookingStatus.Completed: return "مكتمل";
//                        default: return "غير معروف";
//                    }
//                }
//            }

//            public bool IsActive => Status == EnBookingStatus.Confirmed;
//            public bool IsPast => ToDate < DateTime.Now;
//            public bool IsUpcoming => FromDate > DateTime.Now;
//            public bool IsCurrent => FromDate <= DateTime.Now && ToDate >= DateTime.Now;
//            public bool CanCancel => Status == EnBookingStatus.Pending || Status == EnBookingStatus.Confirmed;
//            public bool CanConfirm => Status == EnBookingStatus.Pending;

//            // Constructors
//            public ClsVihiclesBookingBussnuss()
//            {
//            this.BookingID = -1;
              
//                this.TripID = -1;
//                this.VehicleID = -1;
//                this.BookingDate = DateTime.Now;
//                this.FromDate = DateTime.Now.AddDays(1);
//                this.ToDate = DateTime.Now.AddDays(2);
//                this.CostPerDay = 0;
//                this.TotalCost = 0;
//                this.Status = EnBookingStatus.Pending;
              
//                this.CreatedAt = DateTime.Now;
//                this.UpdatedAt = null;

//                Mode = EnMode.AddNew;
//            }

//            public ClsVihiclesBookingBussnuss(int bookingID,int tripID, int vehicleID,
//                DateTime bookingDate, DateTime fromDate, DateTime toDate, decimal costPerDay,
//                decimal totalCost, EnBookingStatus status, string notes, DateTime createdAt,
//                DateTime? updatedAt)
//            {
//                this.BookingID = bookingID;
              
//                this.TripID = tripID;
//                this.VehicleID = vehicleID;
//                this.BookingDate = bookingDate;
//                this.FromDate = fromDate;
//                this.ToDate = toDate;
//                this.CostPerDay = costPerDay;
//                this.TotalCost = totalCost;
//                this.Status = status;
               
//                this.CreatedAt = createdAt;
//                this.UpdatedAt = updatedAt;

//                Mode = EnMode.Update;
//            }

//            // Business Logic Methods
//            public bool CalculateTotalCost()
//            {
//                try
//                {
//                    if (FromDate >= ToDate)
//                        return false;

//                    int days = (ToDate - FromDate).Days;
//                    if (days <= 0)
//                        return false;

//                    TotalCost = days * CostPerDay;
//                    return true;
//                }
//                catch
//                {
//                    return false;
//                }
//            }

          
//    public bool Confirm()
//            {
//                if (CanConfirm)
//                {
//                    Status = EnBookingStatus.Confirmed;
//                    return Save();
//                }
//                return false;
//            }

//            public bool Cancel(string cancellationReason = "")
//            {
//                if (CanCancel)
//                {
//                    if (!string.IsNullOrEmpty(cancellationReason))
//                    {
//                        if (!string.IsNullOrEmpty(Notes))
//                            Notes += $"\nسبب الإلغاء: {cancellationReason}";
//                        else
//                            Notes = $"سبب الإلغاء: {cancellationReason}";
//                    }

//                    Status = EnBookingStatus.Cancelled;
//                    return Save();
//                }
//                return false;
//            }

//            public bool MarkAsCompleted()
//            {
//                if (Status == EnBookingStatus.Confirmed && IsPast)
//                {
//                    Status = EnBookingStatus.Completed;
//                    return Save();
//                }
//                return false;
//            }

//            public bool IsVehicleAvailableForDates(int vehicleID, DateTime checkFrom, DateTime checkTo, int excludeBookingID = -1)
//            {
//                try
//                {
//                    DataTable dt = ClsVihicleBooking.GetVehicleBookingsByVehicleID(vehicleID);
//                    foreach (DataRow row in dt.Rows)
//                    {
//                        int bookingID = Convert.ToInt32(row["BookingID"]);
//                        if (bookingID == excludeBookingID) continue;

//                        string status = row["Status"].ToString();
//                        if (status == "Cancelled") continue;

//                        DateTime fromDate = (DateTime)row["FromDate"];
//                        DateTime toDate = (DateTime)row["ToDate"];

//                        // Check for overlap
//                        if ((checkFrom >= fromDate && checkFrom <= toDate) ||
//                            (checkTo >= fromDate && checkTo <= toDate) ||
//                            (checkFrom <= fromDate && checkTo >= toDate))
//                        {
//                            return false;
//                        }
//                    }
//                    return true;
//                }
//                catch
//                {
//                    return false;
//                }
//            }

//            // Data Access Methods
//            private bool _AddNewVehicleBooking()
//            {
//                // Calculate total cost before saving
//                if (!CalculateTotalCost())
//                    return false;

//                this.BookingID = ClsVihicleBooking.AddNewVehicleBooking(
                   
//                    tripID: this.TripID,
//                    vehicleID: this.VehicleID,
//                    bookingDate: this.BookingDate,
//                    fromDate: this.FromDate,
//                    toDate: this.ToDate,
//                    costPerDay: this.CostPerDay,
//                    status: this.Status.ToString()
                    
//                );

//                return this.BookingID != -1;
//            }

//            private bool _UpdateVehicleBooking()
//            {
//                // Calculate total cost before updating
//                if (!CalculateTotalCost())
//                    return false;
             
//                return ClsVihicleBooking.UpdateVehicleBooking(
//                    this.BookingID,
//                     this.TripID,
//                    this.VehicleID,
//                    this.BookingDate,
//                   this.FromDate,
//                   this.ToDate,
//                    this.CostPerDay,
//                   this.Status.ToString()

//                );
//            }
       
//            // Static Methods
//            public static ClsVehiclesBussnuss Find(int BookingID)
//            {
//                string miko = "";
//                int tripID = -1, vehicleID = -1;

            
//    DateTime bookingDate = DateTime.Now, fromDate = DateTime.Now, toDate = DateTime.Now, createdAt = DateTime.Now;
//                decimal costPerDay = 0, totalCost = 0;
//                string status = "", notes = "";

//                bool isFound = ClsVihicleBooking.GetVehicleBookingInfoByID(
//                    BookingID,
//                    ref tripID, ref vehicleID,
//                    ref bookingDate, ref fromDate, ref toDate,
//                    ref costPerDay, ref totalCost, ref status,
//                     ref createdAt
//                );

//                if (isFound)
//                {
//                    EnBookingStatus bookingStatus = ParseBookingStatus(status);

//                    return new ClsVehiclesBussnuss(
//                        bookingID,
                       
//                         tripID,
//                       vehicleID,
//                       bookingDate,
//                       fromDate,
//                        toDate,
//                       costPerDay,
//                         totalCost,
//                         bookingStatus,
            
//                        createdAt
                       
//                    );
//                }
//                else
//                {
//                    return null;
//                }
//            }

//            public bool Save()
//            {
//                switch (Mode)
//                {
//                    case EnMode.AddNew:
//                        if (_AddNewVehicleBooking())
//                        {
//                            Mode = EnMode.Update;
//                            return true;
//                        }
//                        break;

//                    case EnMode.Update:
//                        return _UpdateVehicleBooking();
//                }
//                return false;
//            }

//            public bool Delete()
//            {
//                return ClsVihicleBooking.DeleteVehicleBooking(this.BookingID);
//            }

//            public static bool IsVehicleBookingExist(int bookingID)
//            {
//                return ClsVihicleBooking.IsVehicleBookingExist(bookingID);
//            }

//            // Static Helper Methods
//            public static EnBookingStatus ParseBookingStatus(string status)
//            {
//                switch (status.ToLower())
//                {
//                    case "confirmed": return EnBookingStatus.Confirmed;
//                    case "cancelled": return EnBookingStatus.Cancelled;
//                    case "completed": return EnBookingStatus.Completed;
//                    default: return EnBookingStatus.Pending;
//                }
//            }

//            public static List<ClsVehiclesBussnuss> GetAllVehicleBookings()
//            {
//                List<ClsVehiclesBussnuss> bookings = new List<ClsVehiclesBussnuss>();
//                DataTable dt = ClsVihicleBooking.GetAllVehicleBookings();

//                foreach (DataRow row in dt.Rows)
//                {
//                    int bookingID = Convert.ToInt32(row["BookingID"]);
//                    var booking = Find(bookingID);
//                    if (booking != null)
//                        bookings.Add(booking);
//                }

//                return bookings;
//            }

//            public static List<ClsVehiclesBussnuss> GetVehicleBookingsByVehicleID(int vehicleID)
//            {
//                List<ClsVehiclesBussnuss> bookings = new List<ClsVehiclesBussnuss>();
//                DataTable dt = ClsVihicleBooking.GetVehicleBookingsByVehicleID(vehicleID);

//                foreach (DataRow row in dt.Rows)
//                {
//                    int bookingID = Convert.ToInt32(row["BookingID"]);
//                    var booking = Find(bookingID);
//                    if (booking != null)
//                        bookings.Add(booking);
//                }

//                return bookings;
//            }

//            public static List<ClsVehiclesBussnuss> GetActiveVehicleBookings()
//            {
//                List<ClsVehiclesBussnuss> bookings = new List<ClsVehiclesBussnuss>();
//                DataTable dt = ClsVihicleBooking.GetActiveVehicleBookings(DateTime.Now);

             
//    foreach (DataRow row in dt.Rows)
//                {
//                    int bookingID = Convert.ToInt32(row["BookingID"]);
//                    var booking = Find(bookingID);
//                    if (booking != null)
//                        bookings.Add(booking);
//                }

//                return bookings;
//            }

//            public static DataTable GetVehicleBookingStatistics()
//            {
//                return ClsVihicleBooking.GetVehicleBookingStatistics();
//            }

//            public static int GetTotalVehicleBookingsCount()
//            {
//                return ClsVihicleBooking.GetTotalVehicleBookingsCount();
//            }

//            public static decimal GetTotalRevenue()
//            {
//                return ClsVihicleBooking.GetTotalRevenue();
//            }
//        }
//    }

