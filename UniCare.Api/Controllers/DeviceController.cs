using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;

namespace UniCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceController : ControllerBase
    {
        private readonly IDeviceService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public DeviceController(UserManager<ApplicationUser> userManager, IDeviceService service)
        {
            _userManager = userManager;
            _service = service;
        }
        [Authorize(Policy = "Customer")]
        [HttpGet("GetMyDevices")]
        public async Task<IActionResult> GetMyRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var myRequests = await _service.GetMyDevices(user.Id);
            return Ok(myRequests);
        }
        [Authorize(Policy = "Admin")]
        [HttpGet("GetAllDevices")]
        public async Task<IActionResult> GetAllRequests()
        {
            var Requests = await _service.GetAllDevices();
            return Ok(Requests);
        }

        [Authorize(Policy = "Customer")]
        [HttpPost("Save")]
        public async Task<IActionResult> Save([FromBody] DeviceDto obj)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            obj.CustomerId = user.Id; // assign user ID to VM

            ServiceResponse res;
            res = await _service.Add(obj);

            return Ok(res);
        }
        //[Authorize(Policy = "MaintenanceRequest")]
        //[HttpDelete("Delete/{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var res = await _service.Delete(id);
        //    return Ok(res);
        //}

        [HttpGet("{id:int}")]
        [Authorize(Policy = "Customer")]
        public async Task<IActionResult> Get(int id)
        {
            var request = await _service.Get(id);
            if (request == null)
                return NotFound();

            return Ok(request);
        }
    }
}
