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
    [Route("api/ProviderServices")]


    public class ProviderServicesController : ControllerBase
    {

        [HttpGet("GetProviderServices", Name = "GetProviderServices")]
        [Authorize(Roles = "Customer,Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] 
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ProviderServicesDTO>> GetProviderServices(int ProviderID)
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

            // إذا لم يكن أدمن، يجب أن نتأكد أن هذا المزود يخص المستخدم الذي يسأل
            if (!isAdmin)
            {
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403 - ممنوع رؤية خدمات مزود آخر
                }
            }

            // 2. جلب الخدمات
            List<ProviderServicesDTO> ProviderServiceList = AppointmentBookingBusinessLayer.ProviderServicesBusiness.GetProviderServices(ProviderID);

            // 3. التحقق من النتيجة
            if (ProviderServiceList == null || ProviderServiceList.Count == 0)
            {
                return NotFound($"No ProviderService Found for Provider with ID {ProviderID}.");
            }

            // 4. إرجاع النتيجة
            return Ok(ProviderServiceList);
        }



        //
        [HttpGet("GetServicesProvider", Name = "GetServicesProvider")]
        [Authorize(Roles = "Customer,Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ServiceProviderDTO>> GetServicesProvider(int ProviderID)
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

            // إذا لم يكن أدمن، يجب أن نتأكد أن هذا المزود يخص المستخدم الذي يسأل
            if (!isAdmin)
            {
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403 - ممنوع رؤية خدمات مزود آخر
                }
            }

            // 2. جلب الخدمات
            List<ServiceProviderDTO> ServiceProviderList = AppointmentBookingBusinessLayer.ServicesProviderBusiness.GetServicesProvider(ProviderID);

            // 3. التحقق من النتيجة
            if (ServiceProviderList == null || ServiceProviderList.Count == 0)
            {
                return NotFound($"No ServiceProvider Found for Provider with ID {ProviderID}.");
            }

            // 4. إرجاع النتيجة
            return Ok(ServiceProviderList);
        }



        //
        [HttpPost("AddServiceToProvider")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult AddServiceToProvider(int ProviderID, int ServiceID)
        {
            if (ProviderID < 1 || ServiceID < 1)
            {
                return BadRequest("Invalid ProviderID or ServiceID.");
            }

            // 1. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، يجب أن نتأكد أن هذا المزود يخص المستخدم الذي يسأل
            if (!isAdmin)
            {
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403 - ممنوع إضافة خدمة لمزود آخر
                }
            }

            // 2. إضافة الخدمة
            int Result = AppointmentBookingBusinessLayer.ProviderServicesBusiness.AddServiceToProvider(ProviderID, ServiceID);

            // 3. معالجة النتيجة
            switch (Result)
            {
                case 1:
                    return Ok("Service added successfully.");

                case -1:
                    return NotFound("Provider not found.");

                case -2:
                    return NotFound("Service not found or inactive.");

                case -3:
                    return Conflict("This service is already assigned to this provider.");

                default:
                    return StatusCode(500, "An error occurred.");
            }
        }



        //
        [HttpDelete("DeleteServiceFromProvider", Name = "DeleteServiceFromProvider")]
        [Authorize(Roles = "Provider,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteServiceFromProvider(int ProviderID, int ServiceID)
        {
            if (ProviderID < 1 || ServiceID < 1)
            {
                return BadRequest($"Not accepted ID");
            }

            // 1. التحقق من الصلاحيات (Ownership Logic)
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int authenticatedUserId))
            {
                return Forbid();
            }

            bool isAdmin = (userRole == "Admin");

            // إذا لم يكن أدمن، يجب أن نتأكد أن هذا المزود يخص المستخدم الذي يسأل
            if (!isAdmin)
            {
                var provider = AppointmentBookingBusinessLayer.ProviderBusiness.FindByProviderID(ProviderID);

                if (provider == null || provider.UserID != authenticatedUserId)
                {
                    return Forbid(); // 403 - ممنوع حذف خدمة من مزود آخر
                }
            }

            // 2. تنفيذ الحذف
            int result = AppointmentBookingBusinessLayer.ProviderServicesBusiness.DeleteServiceFromProvider(ProviderID, ServiceID);

            // 3. معالجة النتيجة
            if (result > 0)
            {
                return Ok($"Service with ID {ServiceID} has been successfully removed from Provider with ID {ProviderID}.");
            }
            else
            {
                // بما أن الاستعلام لم يجد صفوفاً ليحذفها، فهذا يعني أن الربط غير موجود
                return NotFound($"The combination of Provider ID {ProviderID} and Service ID {ServiceID} was not found.");
            }
        }

    }
}

