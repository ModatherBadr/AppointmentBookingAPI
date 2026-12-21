using AppointmentBookingBusinessLayer;
using AppointmentBookingDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/Availability")]

    public class AvailabilityController : ControllerBase
    {
        //
        [HttpGet("GetProviderAvailability", Name = "GetProviderAvailability")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<AvailabilityDTO>> GetProviderAvailability(int ProviderID)
        {
            if (ProviderID < 1)
            {
                return BadRequest($"Not accepted ID {ProviderID}");
            }

            // 1. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، نتأكد أن هذا المزود يخص المستخدم الذي يسأل
            if (!isAdmin)
            {
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

                // إذا لم يكن المزود موجوداً، أو كان الـ UserID الخاص به لا يطابق المستخدم المسجل
                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // HTTP 403 - ممنوع الوصول
                }
            }

            // 2. جلب أوقات التوفر
            List<AvailabilityDTO> availabilityList = AvailabilityBusiness.GetProviderAvailability(ProviderID);

            if (availabilityList == null || availabilityList.Count == 0)
            {
                return NotFound($"No availability found for Provider with ID {ProviderID}.");
            }

            // 3. إرجاع النتيجة
            return Ok(availabilityList);
        }



        //
        [HttpPost("AddNewAvailability", Name = "AddNewAvailability")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        public ActionResult AddNewAvailability([FromBody] AvailabilityDTO Availability)
        {
            if (Availability == null)
            {
                return BadRequest("Invalid Availability data.");
            }

            // 1. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، نتأكد أن هذا المزود يخص المستخدم الذي يسأل
            if (!isAdmin)
            {
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(Availability.ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // HTTP 403 - ممنوع إضافة أوقات لمزود آخر
                }
            }

            // 2. إضافة أوقات التوفر
            int Result = AppointmentBookingBusinessLayer.AvailabilityBusiness.AddAvailability(Availability);

            // 3. معالجة النتيجة
            switch (Result)
            {
                case 1:
                    return Ok("Availability added successfully.");

                case -1:
                    return NotFound("Provider not found.");

                case -2:
                    return BadRequest("Invalid DayOfWeek. It must be between 0 and 6.");

                case -3:
                    return BadRequest("StartTime must be earlier than EndTime.");

                case -4:
                    return Conflict("This availability overlaps with an existing schedule.");

                default:
                    return StatusCode(500, $"Real Error: {Result}");
            }
        }



        //
        [HttpPut("UpdateAvailability/{availabilityId}")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult UpdateAvailability([FromRoute] int AvailabilityID, [FromBody] AvailabilityDTO AvailabilityDTO)
        {
            if (AvailabilityID < 1 || AvailabilityDTO == null)
            {
                return BadRequest("Invalid data provided.");
            }

            // 1. التحقق من الصلاحيات (Ownership Logic) بناءً على البيانات المرسلة
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            if (!isAdmin)
            {
                // نجلب المزود بناءً على الـ ProviderID المرسل في الـ Body
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(AvailabilityDTO.ProviderID);

                // إذا لم يكن المزود موجوداً أو لم يكن يخص المستخدم المسجل، نرفض الطلب
                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // HTTP 403
                }
            }

            // 2. تثبيت الـ AvailabilityID القادم من الرابط (لمنع التلاعب)
            AvailabilityDTO.AvailabilityID = AvailabilityID;

            // 3. التحديث
            int result = AppointmentBookingBusinessLayer.AvailabilityBusiness.UpdateAvailability(AvailabilityDTO);

            // 4. معالجة النتيجة
            switch (result)
            {
                case 1:
                    return Ok("Availability updated successfully.");
                case -1:
                    return NotFound($"Availability with ID {AvailabilityID} not found.");
                case -2:
                    return BadRequest("Invalid DayOfWeek.");
                case -3:
                    return BadRequest("StartTime must be earlier than EndTime.");
                default:
                    return StatusCode(500, "An error occurred while updating availability.");
            }
        }



        //
        [HttpDelete("DeleteAvailability", Name = "DeleteAvailability")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteAvailability(int AvailabilityID)
        {
            if (AvailabilityID < 1)
            {
                return BadRequest($"Not accepted ID {AvailabilityID}");
            }

            // 1. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            if (!isAdmin)
            {
                int existingProviderID = 0;

                // إذا لم نجد السجل، نرجع NotFound
                if (existingProviderID == 0)
                {
                    return NotFound($"Availability with ID {AvailabilityID} not found.");
                }

                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(existingProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403
                }
            }

            // 2. تنفيذ الحذف
            if (AppointmentBookingBusinessLayer.AvailabilityBusiness.DeleteAvailability(AvailabilityID))
            {
                return Ok($"Availability with ID {AvailabilityID} has been deleted.");
            }
            else
            {
                return NotFound($"Availability with ID {AvailabilityID} not found. no rows deleted!");
            }
        }
    }
}

