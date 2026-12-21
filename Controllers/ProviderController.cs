using AppointmentBookingBusinessLayer;
using AppointmentBookingDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;


namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/Provider")]

    public class ProviderController : ControllerBase
    {
        [HttpGet("GetAllProviders", Name = "GetAllProviders")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProviderDTO>> GetAllProviders()
        {
            List<ProviderDTO> ProviderList = AppointmentBookingBusinessLayer.ProviderBusiness.GetAllProviders();

            if (ProviderList.Count == 0)
            {
                return NotFound("NO Provider Found");
            }
            return Ok(ProviderList);
        }



        //
        [HttpGet("GetProviderByProviderID", Name = "GetProviderByProviderID")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProviderDTO> GetProviderByProviderID(int ProviderID)
        {
            // 1. التحقق من صحة الـ ID
            if (ProviderID < 1)
            {
                return BadRequest($"Not accepted ID {ProviderID}");
            }

            // 2. البحث عن مقدم الخدمة في طبقة الأعمال
            AppointmentBookingBusinessLayer.ProviderBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

            if (AppointmentBooking == null)
            {
                return NotFound($"Provider with ID {ProviderID} not found.");
            }

            // 3. التحقق من الصلاحيات (Ownership Logic)
            // استخراج UserID و Role من التوكن (JWT)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            // التحقق من وجود UserID وتحويله إلى رقم
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            // تحديد ما إذا كان المستخدم الحالي Admin
            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن Admin، يجب أن يكون الـ UserID الخاص بالتوكن مطابقاً للـ UserID الخاص بالمزود
            if (!isAdmin && AppointmentBooking.UserID != authenticatedUserId)
            {
                return Forbid(); // HTTP 403
            }

            // 4. إرجاع البيانات
            ProviderDTO DTO = AppointmentBooking.PDTO;
            return Ok(DTO);
        }



        //
        [HttpGet("GetProviderByUserID", Name = "GetProviderByUserID")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProviderDTO> GetProviderByUserID(int UserID)
        {
            // 1. التحقق من صحة الـ ID
            if (UserID < 1)
            {
                return BadRequest($"Not accepted ID {UserID}");
            }

            // 2. جلب المزود بناءً على الـ UserID
            AppointmentBookingBusinessLayer.ProviderBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ProviderBusiness.FindByUserID(UserID);

            if (AppointmentBooking == null)
            {
                return NotFound($"Provider with UserID {UserID} not found.");
            }

            // 3. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، يجب أن يكون الـ UserID المطلوب هو نفسه الـ UserID الموجود في التوكن
            if (!isAdmin && UserID != authenticatedUserId)
            {
                return Forbid(); // HTTP 403
            }

            // 4. إرجاع البيانات
            ProviderDTO PDTO = AppointmentBooking.PDTO;
            return Ok(PDTO);
        }



        //
        [HttpPost("AddNewProvider", Name = "AddNewProvider")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ProviderDTO> AddNewProvider(ProviderDTO AddNewProvider)
        {
            if (AddNewProvider == null || string.IsNullOrEmpty(AddNewProvider.Description))
            {
                return BadRequest("Invalid Provider data.");
            }

            AppointmentBookingBusinessLayer.ProviderBusiness AppointmentBooking = new AppointmentBookingBusinessLayer.ProviderBusiness(new ProviderDTO(AddNewProvider.ProviderID, AddNewProvider.UserID, AddNewProvider.Description));
            AppointmentBooking.Save();

            AddNewProvider.ProviderID = AppointmentBooking.ProviderID;
            return CreatedAtRoute("GetProviderByProviderID", new { ProviderID = AddNewProvider.ProviderID }, AddNewProvider);
        }



        //
        [HttpPut("UpdateProvider", Name = "UpdateProvider")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> UpdateProvider(int ProviderID, ProviderDTO UpdateProvider)
        {
            if (ProviderID < 1 || UpdateProvider == null || string.IsNullOrEmpty(UpdateProvider.Description))
            {
                return BadRequest("Invalid Provider data.");
            }

            AppointmentBookingBusinessLayer.ProviderBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

            if (AppointmentBooking == null)
            {
                return NotFound($"Provider with ID {ProviderID} not found.");
            }

            AppointmentBooking.ProviderID = ProviderID;
            AppointmentBooking.UserID = UpdateProvider.UserID;
            AppointmentBooking.Description = UpdateProvider.Description;
            AppointmentBooking.Save();

            return Ok(AppointmentBooking.PDTO);
        }



        //
        [HttpDelete("DeleteProvider", Name = "DeleteProvider")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteProvider(int ProviderID)
        {
            if (ProviderID < 1)
            {
                return BadRequest($"Not accepted ID {ProviderID}");
            }

            if (AppointmentBookingBusinessLayer.ProviderBusiness.DeleteProvider(ProviderID))

                return Ok($"Provider with ID {ProviderID} has been Deleted.");
            else
                return NotFound($"Provider with ID {ProviderID} not found. no rows been Deleted!");
        }
    }
}

