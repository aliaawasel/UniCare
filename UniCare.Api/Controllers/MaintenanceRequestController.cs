using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UniCare.Domain.Entities;
using UniCare.Application.Interfaces;
using UniCare.Application.Dtos;
namespace UniCare.Api.Controllers
{
    [Route("api/MaintenanceRequest")]
    [ApiController]
    public class MaintenanceRequestController : ControllerBase
    {
        private readonly IMaintenanceRequestService _service;
        private readonly UserManager<ApplicationUser> _userManager;


        public MaintenanceRequestController(IMaintenanceRequestService service, UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _userManager = userManager;
        }
        [Authorize(Policy = "Customer")]
        [HttpGet("GetMyRequests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized(new { message = "User not authenticated" });

            var myRequests = await _service.GetMyRequests(user.Id);
            return Ok(myRequests);
        }

        [Authorize(Policy = "Admin")]
        [HttpGet("GetAllRequests")]
        public async Task<IActionResult> GetAllRequests()
        {
            var Requests = await _service.GetAllRequests();
            return Ok(Requests);
        }

        [Authorize]
        [HttpPost("Save")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Save([FromForm] MaintenanceRequestFormDto form)
        {
            if (string.IsNullOrEmpty(form.Request))
                return BadRequest(new { success = false, message = "Invalid Request Data" });

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized(new { success = false, message = "User not found" });

            // فك JSON للـ DTO الفعلي
            var obj = JsonSerializer.Deserialize<MaintenanceRequestDTO>(form.Request);

            if (obj == null)
                return BadRequest(new { success = false, message = "Invalid JSON data" });

            ServiceResponse res;


            obj.Device.CustomerId = user.Id;
            res = await _service.Add(obj, form.Images);



            return Ok(new { success = res.Success, message = res.Message });
        }
        [Authorize(Policy = "Customer")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _service.Delete(id);
            return Ok(res);
        }
        [Authorize]
        [HttpPut("UpdateStatus/{id:int}")]
        [Consumes("application/json")]
        public async Task<IActionResult> UpdateStatus(int id,[FromBody] int status)
        {
            var res = await _service.Update(id, status);
            return Ok(res);
        }

        [Authorize(Policy = "Admin")]
        [HttpGet("GetRequestHistory/{requestId}")]
        public async Task<IActionResult> GetRequestHistory(int requestId)
        {
            var RequestHistory = await _service.GetRequestHistory(requestId);
            return Ok(RequestHistory);
        }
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
