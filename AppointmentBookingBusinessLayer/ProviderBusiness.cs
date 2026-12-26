using AppointmentBookingDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentBookingBusinessLayer
{
    public class ProviderBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ProviderDTO PDTO
        {
            get { return (new ProviderDTO(this.ProviderID, this.UserID, this.Description)); }
        }

        public int ProviderID { get; set; }
        public int UserID { get; set; }
        public string Description { get; set; }

        public ProviderBusiness(ProviderDTO PDTO, enMode cMode = enMode.AddNew)
        {
            this.ProviderID = PDTO.ProviderID;
            this.UserID = PDTO.UserID;
            this.Description = PDTO.Description;

            Mode = cMode;
        }

        public static List<ProviderDTO> GetAllProviders()
        {
            return ProviderData.GetAllProviders();
        }

        public static ProviderBusiness FindByProviderID(int ProviderID)
        {
            ProviderDTO PDTO = ProviderData.GetProviderByproviderID(ProviderID);

            if (PDTO != null)
            {
                return new ProviderBusiness(PDTO, enMode.Update);
            }
            else
                return null;
        }

        public static ProviderBusiness FindByUserID(int UserID)
        {
            ProviderDTO PDTO = ProviderData.GetProviderByUserID(UserID);

            if (PDTO != null)
            {
                return new ProviderBusiness(PDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddNewProvider()
        {
            //call DataAccess Layer 

            this.ProviderID = ProviderData.AddProvider(PDTO);

            return (this.ProviderID != -1);
        }

        private bool _UpdateProvider()
        {
            return ProviderData.UpdateProvider(PDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewProvider())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateProvider();
            }
            return false;
        }

        public static bool DeleteProvider(int ProviderID)
        {
            return ProviderData.DeleteProvider(ProviderID);
        }
    }
}
