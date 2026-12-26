using AppointmentBookingDataAccessLayer;

namespace AppointmentBookingBusinessLayer
{
    public class UserBusiness
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public UserDTO UDTO
        {
            get { return (new UserDTO(this.UserID, this.FullName , this.PasswordHash , this.Email, this.Phone, this.Role, this.IsActive)); }
        }

        public int UserID { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }

        public UserBusiness(UserDTO UDTO, enMode cMode = enMode.AddNew)
        {
            this.UserID = UDTO.UserID;
            this.FullName = UDTO.FullName;
            this.PasswordHash = UDTO.PasswordHash;
            this.Email = UDTO.Email;
            this.Phone = UDTO.Phone;
            this.Role = UDTO.Role;
            this.IsActive = UDTO.IsActive;

            Mode = cMode;
        }

        public static List<UserDTO> GetAllUsers()
        {
            return UserData.GetAllUsers();
        }

        public static UserBusiness Find(int ID)
        {

            UserDTO UDTO = UserData.GetUserById(ID);

            if (UDTO != null)
            {
                return new UserBusiness(UDTO, enMode.Update);
            }
            else
                return null;
        }

        private bool _AddNewUser()
        {
            //call DataAccess Layer 

            this.UserID = UserData.AddUser(UDTO);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return UserData.UpdateUser(UDTO);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateUser();
            }
            return false;
        }

        public static bool DeleteUser(int ID)
        {
            return UserData.DeleteUser(ID);
        }
    }
}
