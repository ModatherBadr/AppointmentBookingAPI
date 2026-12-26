using AppointmentBookingDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentBookingBusinessLayer
{
    public class ProviderServicesBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ProviderServicesDTO PSDTO
        {
            get { return (new ProviderServicesDTO(this.ProviderServiceID, this.ProviderID, this.ServiceID , this.serviceName , this.description , this.durationMinutes , this.price));}
        }

        public int ProviderServiceID { get; set; }
        public int ProviderID { get; set; }
        public int ServiceID { get; set; }
        public string serviceName { get; set; }
        public string description { get; set; }
        public int durationMinutes { get; set; }
        public decimal price { get; set; }

        public ProviderServicesBusiness(ProviderServicesDTO PDTO, enMode cMode = enMode.AddNew)
        {
            this.ProviderServiceID = PSDTO.ProviderServiceID;
            this.ProviderID = PSDTO.ProviderID;
            this.ServiceID = PSDTO.ServiceID;
            this.serviceName = PSDTO.serviceName;
            this.description = PSDTO.description;
            this.durationMinutes = PSDTO.durationMinutes;
            this.price = PSDTO.price;


            Mode = cMode;
        }

        public static List<ProviderServicesDTO> GetProviderServices(int ProviderID)
        {
            return ProviderServicesData.GetProviderServices(ProviderID);
        }

        public static int AddServiceToProvider(int ProviderID, int ServiceID)
        {
            int Result = ProviderServicesData.AddServiceToProvider(ProviderID, ServiceID);

            switch (Result)
            {
                case 1:
                    return 1; // Successfully Added

                case -1:
                    return -1; // Provider Not Found

                case -2:
                    return -2; // Service Not Found or Inactive

                case -3:
                    return -3; // Service Already Assigned

                default:
                    return 0; // Failed
            }
        }

        public static int DeleteServiceFromProvider(int ProviderID, int ServiceID)
        {
            return ProviderServicesData.DeleteServiceFromProvider(ProviderID, ServiceID);
        }
    }
}