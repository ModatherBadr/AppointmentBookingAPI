using AppointmentBookingDataAccessLayer;

namespace AppointmentBookingBusinessLayer
{
    public class AvailabilityBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public AvailabilityDTO ADTO
        {
            get { return (new AvailabilityDTO(this.AvailabilityID, this.ProviderID, this.DayOfWeek, this.StartTime, this.EndTime)); }
        }

        public int AvailabilityID { get; set; }
        public int ProviderID { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public AvailabilityBusiness(AvailabilityDTO ADTO, enMode cMode = enMode.AddNew)
        {
            this.AvailabilityID = ADTO.AvailabilityID;
            this.ProviderID = ADTO.ProviderID;
            this.DayOfWeek = ADTO.DayOfWeek;
            this.StartTime = ADTO.StartTime;
            this.EndTime = ADTO.EndTime;

            Mode = cMode;
        }

        public static List<AvailabilityDTO> GetProviderAvailability(int ProviderID)
        {
            
            if (ProviderID <= 0)
            {
                return new List<AvailabilityDTO>(); 
            }

           
            List<AvailabilityDTO> availabilityList = AvailabilityData.GetProviderAvailability(ProviderID);

            return availabilityList;
        }

        public static int AddAvailability(AvailabilityDTO Availability)
        {
            // Validate ProviderID
            if (Availability.ProviderID <= 0)
                return -1;

            // Validate DayOfWeek
            if (Availability.DayOfWeek < 0 || Availability.DayOfWeek > 6)
                return -2;

            // Validate Working Hours
            if (Availability.StartTime >= Availability.EndTime)
                return -3;

            // Call Data Access Layer
            return AvailabilityData.AddAvailability(Availability);
        }

        public static int UpdateAvailability(AvailabilityDTO Availability)
        {
            return AvailabilityData.UpdateAvailability(Availability);
        }

        public static bool DeleteAvailability(int AvailabilityID)
        {
            return AvailabilityData.DeleteAvailability(AvailabilityID);
        }
    }
}
