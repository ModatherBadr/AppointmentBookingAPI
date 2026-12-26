using AppointmentBookingDataAccessLayer;

namespace AppointmentBookingBusinessLayer
{
    public class ServiceBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ServiceDTO SDTO
        {
            get { return (new ServiceDTO(this.ServiceID, this.ServiceName, this.Description, this.DurationMinutes, this.Price, this.IsActive)); }
        }

        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ServiceBusiness(ServiceDTO SDTO, enMode cMode = enMode.AddNew)
        {
            this.ServiceID = SDTO.ServiceID;
            this.ServiceName = SDTO.ServiceName;
            this.Description = SDTO.Description;
            this.DurationMinutes = SDTO.DurationMinutes;
            this.Price = SDTO.Price;
            this.IsActive = SDTO.IsActive;

            Mode = cMode;
        }

        public static List<ServiceDTO> GetAllServices()
        {
            return ServiceData.GetAllServices();
        }

        public static ServiceBusiness Find(int ServiceID)
        {

            ServiceDTO SDTO = ServiceData.GetServiceById(ServiceID);

            if (SDTO != null)
            {
                return new ServiceBusiness(SDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddNewService()
        {
            //call DataAccess Layer 

            this.ServiceID = ServiceData.AddService(SDTO);

            return (this.ServiceID != -1);
        }

        private bool _UpdateService()
        {
            return ServiceData.UpdateService(SDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewService())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateService();
            }
            return false;
        }

        public static bool DeleteService(int ServiceID)
        {
            return ServiceData.DeleteService(ServiceID);
        }
    }
}
