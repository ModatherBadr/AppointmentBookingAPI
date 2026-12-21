using AppointmentBookingBusinessLayer;
using AppointmentBookingDataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/ProviderTimeOff")]

    public class ProviderTimeOffController : ControllerBase
    {
        [HttpGet("GetProviderTimeOff", Name = "GetProviderTimeOff")]
        [Authorize(Roles = "Provider,Admin,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProviderTimeOffDTO>> GetProviderTimeOff()
        {
            List<ProviderTimeOffDTO> ProviderTimeOffList = AppointmentBookingBusinessLayer.ProviderTimeOffBusiness.GetProviderTimeOff();

            if (ProviderTimeOffList.Count == 0)
            {
                return NotFound("NO ProviderTime Found");
            }
            return Ok(ProviderTimeOffList);
        }


        // 
        [HttpGet("GetTimeOffByID", Name = "GetTimeOffByID")]
        [Authorize(Roles = "Provider,Admin,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProviderTimeOffDTO> GetTimeOffByID(int TimeOffID)
        {

            if (TimeOffID < 1)
            {
                return BadRequest($"Not accepted ID {TimeOffID}");
            }

            AppointmentBookingBusinessLayer.ProviderTimeOffBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ProviderTimeOffBusiness.Find(TimeOffID);

            if (AppointmentBooking == null)
            {
                return NotFound($"ProviderTime with ID {TimeOffID} not found.");
            }

            //here we get only the DTO object to send it back.
            ProviderTimeOffDTO TDTO = AppointmentBooking.TDTO;

            //we return the DTO not the User object.
            return Ok(TDTO);
        }



        //
        [HttpPost("AddTimeOff", Name = "AddTimeOff")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        public ActionResult<ProviderTimeOffDTO> AddTimeOff([FromBody] ProviderTimeOffDTO AddNewAddTimeOff)
        {
            // 1. التحقق من صحة البيانات
            if (AddNewAddTimeOff == null || string.IsNullOrEmpty(AddNewAddTimeOff.Reason))
            {
                return BadRequest("Invalid ProviderTimeOff data.");
            }

            // 2. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            if (!isAdmin)
            {
                // إذا لم يكن أدمن، يجب أن يتأكد أن الـ ProviderID المرسل يخصه
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(AddNewAddTimeOff.ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403 - ممنوع إضافة إجازة لمزود آخر
                }
            }

            // 3. إنشاء الكائن والحفظ
            AppointmentBookingBusinessLayer.ProviderTimeOffBusiness AppointmentBooking = new AppointmentBookingBusinessLayer.ProviderTimeOffBusiness(
                new ProviderTimeOffDTO(
                    AddNewAddTimeOff.TimeOffID,
                    AddNewAddTimeOff.ProviderID, // تأكد من أن هذا الحقل موجود في الـ Constructor الخاص بك
                    AddNewAddTimeOff.StartDateTime, // تأكد من أسماء الحقول
                    AddNewAddTimeOff.EndDateTime,
                    AddNewAddTimeOff.Reason
                )
            );

            bool isSaved = AppointmentBooking.Save();

            if (!isSaved)
            {
                return BadRequest("Failed to save the time off.");
            }

            // 4. إرجاع النتيجة
            // ⚠️ تصحيح الراوت: يجب التوجيه إلى GetTimeOffById وليس GetProviderByProviderID
            return CreatedAtRoute("GetTimeOffByID", new { TimeOffID = AppointmentBooking.TimeOffID }, AddNewAddTimeOff);
        }



        //
        [HttpPut("UpdateTimeOff", Name = "UpdateTimeOff")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ProviderTimeOffDTO> UpdateTimeOff(int TimeOffID, [FromBody] ProviderTimeOffDTO UpdateTimeOff)
        {
            if (TimeOffID < 1 || UpdateTimeOff == null || string.IsNullOrEmpty(UpdateTimeOff.Reason))
            {
                return BadRequest("Invalid ProviderTimeOff data.");
            }

            // 1. جلب السجل الحالي من قاعدة البيانات
            AppointmentBookingBusinessLayer.ProviderTimeOffBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ProviderTimeOffBusiness.Find(TimeOffID);

            if (AppointmentBooking == null)
            {
                return NotFound($"ProviderTimeOff with ID {TimeOffID} not found.");
            }

            // 2. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            if (!isAdmin)
            {
                // يجب أن نتأكد أن المزود الحالي هو صاحب هذه الإجازة
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(AppointmentBooking.ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403
                }
            }

            // 3. تحديث الحقول (مع منع تغيير المزود)
            // ⚠️ لا نقوم بتحديث ProviderID أبداً من الـ Body
            AppointmentBooking.StartDateTime = UpdateTimeOff.StartDateTime;
            AppointmentBooking.EndDateTime = UpdateTimeOff.EndDateTime;
            AppointmentBooking.Reason = UpdateTimeOff.Reason;

            // 4. الحفظ والتحقق من النتيجة
            bool isSaved = AppointmentBooking.Save();

            if (!isSaved)
            {
                return BadRequest("Failed to update the time off.");
            }

            // 5. إرجاع النتيجة
            return Ok(AppointmentBooking.TDTO);
        }



        //
        [HttpDelete("DeleteTimeOff", Name = "DeleteTimeOff")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteTimeOff(int TimeOffID)
        {
            if (TimeOffID < 1)
            {
                return BadRequest($"Not accepted ID {TimeOffID}");
            }

            // 1. جلب السجل للتأكد من وجوده ومعرفة صاحبه
            var timeOff = AppointmentBookingBusinessLayer.ProviderTimeOffBusiness.Find(TimeOffID);

            if (timeOff == null)
            {
                return NotFound($"ProviderTimeOff with ID {TimeOffID} not found.");
            }

            // 2. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            if (!isAdmin)
            {
                // التحقق من أن الإجازة تخص هذا المزود
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(timeOff.ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403 - ممنوع حذف إجازة مزود آخر
                }
            }

            // 3. تنفيذ الحذف
            if (AppointmentBookingBusinessLayer.ProviderTimeOffBusiness.DeleteTimeOff(TimeOffID))
            {
                return Ok($"ProviderTimeOff with ID {TimeOffID} has been deleted.");
            }
            else
            {
                return StatusCode(500, "An error occurred while deleting the time off.");
            }
        }
    }
}

