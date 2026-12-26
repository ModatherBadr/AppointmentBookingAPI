using AppointmentBookingDataAccessLayer;
using System.ComponentModel.DataAnnotations;

namespace AppointmentBookingBusinessLayer
{
    public class BookingBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public BookingDTO BDTO
        {
            get { return (new BookingDTO(this.BookingID, this.CustomerID, this.ProviderID, this.ServiceID, this.StartDateTime, this.EndDateTime , this.Status , this.CreatedAt)); }
        }

        public int BookingID { get; set; }

        [Range(1, int.MaxValue)] // Model Validation 
        public int CustomerID { get; set; }

        [Range(1, int.MaxValue)]
        public int ProviderID { get; set; }

        [Range(1, int.MaxValue)]
        public int ServiceID { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        [StringLength(50)]
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public BookingBusiness(BookingDTO BDTO, enMode cMode = enMode.AddNew)
        {
            this.BookingID = BDTO.BookingID;
            this.CustomerID = BDTO.CustomerID;
            this.ProviderID = BDTO.ProviderID;
            this.ServiceID = BDTO.ServiceID;
            this.StartDateTime = BDTO.StartDateTime;
            this.EndDateTime = BDTO.EndDateTime;
            this.Status = BDTO.Status;
            this.CreatedAt = BDTO.CreatedAt;

            Mode = cMode;
        }

        public static BookingBusiness Find(int BookingID)
        {
            BookingDTO BDTO = BookingData.GetBookingByID(BookingID);

            if (BDTO != null)
            {
                return new BookingBusiness(BDTO, enMode.Update);
            }
            else
                return null;
        }

        public static BookingBusiness GetCustomerBookings(int CustomerID)
        {
            BookingDTO BDTO = BookingData.GetCustomerBookings(CustomerID);

            if (BDTO != null)
            {
                return new BookingBusiness(BDTO, enMode.Update);
            }
            else
                return null;
        }

        public static BookingBusiness GetProviderBookings(int ProviderID)
        {
            BookingDTO BDTO = BookingData.GetProviderBookings(ProviderID);

            if (BDTO != null)
            {
                return new BookingBusiness(BDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddBooking()
        {
            //call DataAccess Layer 

            this.BookingID = BookingData.AddBooking(BDTO);

            return (this.BookingID != -1);
        }

        private bool _UpdateBookingStatus()
        {
            return BookingData.UpdateBookingStatus(BDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddBooking())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateBookingStatus();
            }
            return false;
        }

        public static bool CancelBooking(int BookingID)
        {
            return BookingData.CancelBooking(BookingID);
        }
    }
}
