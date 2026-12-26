using AppointmentBookingDataAccessLayer;

namespace AppointmentBookingBusinessLayer
{
    public class ProviderTimeOffBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public ProviderTimeOffDTO TDTO
        {
            get { return (new ProviderTimeOffDTO(this.TimeOffID, this.ProviderID, this.StartDateTime, this.EndDateTime, this.Reason)); }
        }

        public int TimeOffID { get; set; }

        public int ProviderID { get; set; }

        public DateTime StartDateTime { get; set; }

        public DateTime EndDateTime { get; set; }

        public string Reason { get; set; }

        public ProviderTimeOffBusiness(ProviderTimeOffDTO TDTO, enMode cMode = enMode.AddNew)
        {
            this.TimeOffID = TDTO.TimeOffID;
            this.ProviderID = TDTO.ProviderID;
            this.StartDateTime = TDTO.StartDateTime;
            this.EndDateTime = TDTO.EndDateTime;
            this.Reason = TDTO.Reason;

            Mode = cMode;
        }

        public static List<ProviderTimeOffDTO> GetProviderTimeOff()
        {
            return ProviderTimeOffData.GetProviderTimeOff();
        }

        public static ProviderTimeOffBusiness Find(int TimeOffID)
        {

            ProviderTimeOffDTO TDTO = ProviderTimeOffData.GetTimeOffByID(TimeOffID);

            if (TDTO != null)
            {
                return new ProviderTimeOffBusiness(TDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddTimeOff()
        {
            //call DataAccess Layer 

            this.TimeOffID = ProviderTimeOffData.AddTimeOff(TDTO);

            return (this.TimeOffID != -1);
        }

        private bool _UpdateTimeOff()
        {
            return ProviderTimeOffData.UpdateTimeOff(TDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddTimeOff())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateTimeOff();
            }
            return false;
        }

        public static bool DeleteTimeOff(int TimeOffID)
        {
            return ProviderTimeOffData.DeleteTimeOff(TimeOffID);
        }
    }
}
