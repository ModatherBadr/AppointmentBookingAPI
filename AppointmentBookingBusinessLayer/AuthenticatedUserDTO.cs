using AppointmentBookingDataAccessLayer;

namespace AppointmentBookingBusinessLayer
{
    public class AuthenticatedUserDTO
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
