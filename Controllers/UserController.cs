using AppointmentBookingBusinessLayer;
using AppointmentBookingDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/User")]

    public class UserController : ControllerBase
    {
        [HttpGet("GetAllUser", Name = "GetAllUser")]
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<UserDTO>> GetAllUsers()
        {
            List<UserDTO> UserList = AppointmentBookingBusinessLayer.UserBusiness.GetAllUsers();

            if (UserList.Count == 0)
            {
                return NotFound("NO User Found");
            }
            return Ok(UserList);
        }



        [HttpGet("GetUserById", Name = "GetUserById")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> GetUserById(int UserID)
        {
            if (UserID < 1)
            {
                return BadRequest($"Not accepted ID {UserID}");
            }

            // 2. استخراج بيانات المستخدم الحالي من التوكن
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // 3. تطبيق منطق الملكية (Ownership Logic)
            // إذا لم يكن أدمن، وكان الـ ID المطلوب ليس هو الـ ID الخاص به، ارفض الطلب
            if (!isAdmin && UserID != authenticatedUserId)
            {
                return Forbid(); // HTTP 403
            }

            // 4. جلب بيانات المستخدم
            AppointmentBookingBusinessLayer.UserBusiness AppointmentBooking = AppointmentBookingBusinessLayer.UserBusiness.Find(UserID);

            if (AppointmentBooking == null)
            {
                return NotFound($"User with ID {UserID} not found.");
            }

            // 5. إرجاع البيانات
            UserDTO UDTO = AppointmentBooking.UDTO;
            return Ok(UDTO);
        }



        //
        [HttpPost("AddNewUser", Name = "AddNewUser")]
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<UserDTO> AddNewUser(UserDTO AddNewUser)
        {
            if (AddNewUser == null || string.IsNullOrEmpty(AddNewUser.FullName) || string.IsNullOrEmpty(AddNewUser.Email))
            {
                return BadRequest("Invalid User data.");
            }

            AppointmentBookingBusinessLayer.UserBusiness AppointmentBooking = new AppointmentBookingBusinessLayer.UserBusiness(new UserDTO(AddNewUser.UserID, AddNewUser.FullName, AddNewUser.PasswordHash, AddNewUser.Email, AddNewUser.Phone, AddNewUser.Role, AddNewUser.IsActive));
            AppointmentBooking.Save();

            AddNewUser.UserID = AppointmentBooking.UserID;
            return CreatedAtRoute("GetUserById", new { UserID = AddNewUser.UserID }, AddNewUser);
        }



        [HttpPut("UpdateUser", Name = "UpdateUser")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> UpdatePerson(int UserID, [FromBody] UserDTO UpdateUser)
        {
            if (UserID < 1 || UpdateUser == null || string.IsNullOrEmpty(UpdateUser.FullName) || string.IsNullOrEmpty(UpdateUser.Email) || string.IsNullOrEmpty(UpdateUser.Phone))
            {
                return BadRequest("Invalid User data.");
            }

            // التحقق من الصلاحيات
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (User.FindFirstValue(ClaimTypes.Role) == "Admin");

            // منع المستخدم العادي من تعديل بيانات شخص آخر
            if (!isAdmin && UserID != authenticatedUserId)
            {
                return Forbid();
            }

            var user = AppointmentBookingBusinessLayer.UserBusiness.Find(UserID);
            if (user == null)
            {
                return NotFound($"User with ID {UserID} not found.");
            }

            // تحديث الحقول الأساسية
            user.FullName = UpdateUser.FullName;
            user.Email = UpdateUser.Email;
            user.Phone = UpdateUser.Phone;

            // فقط الأدمن هو من يحق له تغيير الصلاحيات والحالة
            if (isAdmin)
            {
                user.Role = UpdateUser.Role;
                user.IsActive = UpdateUser.IsActive;
            }

            if (!user.Save())
            {
                return BadRequest("Failed to update user data.");
            }

            return Ok(user.UDTO);
        }




        [HttpDelete("DeleteUser", Name = "DeleteUser")]
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePerson(int UserID)
        {
            if (UserID < 1)
            {
                return BadRequest($"Not accepted ID {UserID}");
            }

            if (AppointmentBookingBusinessLayer.UserBusiness.DeleteUser(UserID))

                return Ok($"Person with ID {UserID} has been deleted.");
            else
                return NotFound($"Person with ID {UserID} not found. no rows deleted!");
        }
    }
}

