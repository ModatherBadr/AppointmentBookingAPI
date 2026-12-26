using AppointmentBookingDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentBookingBusinessLayer
{
    public class ServicesProviderBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ServiceProviderDTO SPDTO
        {
            get { return new ServiceProviderDTO(this.ProviderID, this.UserID, this.FullName, this.Email, this.Phone, this.Description); }
        }

        public int ProviderID { get; set; }

        public int UserID { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Description { get; set; }

        public ServicesProviderBusiness(ServiceProviderDTO DTO, enMode cMode = enMode.AddNew)
        {
            ProviderID = DTO.ProviderID;
            UserID = DTO.UserID;
            FullName = DTO.FullName;
            Email = DTO.Email;
            Phone = DTO.Phone;
            Description = DTO.Description;

            Mode = cMode;
        }

        public static List<ServiceProviderDTO> GetServicesProvider(int ProviderID)
        {
            return ServicesProviderData.GetServiceProviders(ProviderID);
        }
    }
}
