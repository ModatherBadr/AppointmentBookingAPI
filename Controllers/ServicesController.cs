using Microsoft.AspNetCore.Mvc;
using AppointmentBookingBusinessLayer;
using AppointmentBookingDataAccessLayer;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace AppointmentBookingAPI.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    [Route("api/Services")]

    public class ServicesController : ControllerBase
    {
        [HttpGet("GetAllServices", Name = "GetAllServices")]
        [Authorize(Roles = "Provider,Admin,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ServiceDTO>> GetAllUsers()
        {
            List<ServiceDTO> ServicesList = AppointmentBookingBusinessLayer.ServiceBusiness.GetAllServices();

            if (ServicesList.Count == 0)
            {
                return NotFound("NO Services Found");
            }
            return Ok(ServicesList);
        }



        // 
        [HttpGet("GetServiceById", Name = "GetServiceById")]
        [Authorize(Roles = "Provider,Admin,Customer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ServiceDTO> GetServiceById(int ServiceID)
        {
            if (ServiceID < 1)
            {
                return BadRequest($"Not accepted ID {ServiceID}");
            }

            AppointmentBookingBusinessLayer.ServiceBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ServiceBusiness.Find(ServiceID);

            if (AppointmentBooking == null)
            {
                return NotFound($"Service with ID {ServiceID} not found.");
            }

            //here we get only the DTO object to send it back.
            ServiceDTO SDTO = AppointmentBooking.SDTO;

            //we return the DTO not the Service object.
            return Ok(SDTO);
        }



        //
        [HttpPost("AddNewService", Name = "AddNewService")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ServiceDTO> AddNewService(ServiceDTO AddNewService)
        {
            if (AddNewService == null || string.IsNullOrEmpty(AddNewService.ServiceName) || string.IsNullOrEmpty(AddNewService.Description))
            {
                return BadRequest("Invalid Service data.");
            }

            AppointmentBookingBusinessLayer.ServiceBusiness AppointmentBooking = new AppointmentBookingBusinessLayer.ServiceBusiness(new ServiceDTO(AddNewService.ServiceID, AddNewService.ServiceName, AddNewService.Description , AddNewService.DurationMinutes , AddNewService.Price , AddNewService.IsActive));
            AppointmentBooking.Save();

            AddNewService.ServiceID = AppointmentBooking.ServiceID;
            return CreatedAtRoute("GetServiceById", new { ServiceID = AddNewService.ServiceID }, AddNewService);
        }



        //
        [HttpPut("UpdateService", Name = "UpdateService")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> UpdateService(int ServiceID, ServiceDTO UpdateService)
        {
            if (ServiceID < 1 || UpdateService == null || string.IsNullOrEmpty(UpdateService.ServiceName) || string.IsNullOrEmpty(UpdateService.Description))
            {
                return BadRequest("Invalid Service data.");
            }

            AppointmentBookingBusinessLayer.ServiceBusiness AppointmentBooking = AppointmentBookingBusinessLayer.ServiceBusiness.Find(ServiceID);

            if (AppointmentBooking == null)
            {
                return NotFound($"Service with ID {ServiceID} not found.");
            }

            AppointmentBooking.ServiceName = UpdateService.ServiceName;
            AppointmentBooking.Description = UpdateService.Description;
            AppointmentBooking.DurationMinutes = UpdateService.DurationMinutes;
            AppointmentBooking.Price = UpdateService.Price;
            AppointmentBooking.IsActive = UpdateService.IsActive;
            AppointmentBooking.Save();

            return Ok(AppointmentBooking.SDTO);
        }



        //
        [HttpDelete("DeleteService", Name = "DeleteService")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteService(int ServiceID)
        {
            if (ServiceID < 1)
            {
                return BadRequest($"Not accepted ID {ServiceID}");
            }

            if (AppointmentBookingBusinessLayer.ServiceBusiness.DeleteService(ServiceID))

                return Ok($"Service with ID {ServiceID} has been NotActive.");
            else
                return NotFound($"Service with ID {ServiceID} not found. no rows been NotActive!");
        }
    }
}

