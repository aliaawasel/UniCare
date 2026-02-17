using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;

namespace UniCare.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerAddressController : ControllerBase
    {
        private readonly ICustomerAddressService _service;

        public CustomerAddressController(ICustomerAddressService service)
        {
            _service = service;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpGet]
        [Authorize(Policy = "Customer")]
        public async Task<IActionResult> GetAll()
        {
            var addresses = await _service.GetAllAsync(GetUserId());
            return Ok(addresses);
        }
        [HttpGet("GetUserAddresses")]
        [Authorize]

        public async Task<IActionResult> GetUserAddresses(string userId)
        {
            var addresses = await _service.GetAllAsync(userId);
            return Ok(addresses);
        }

        [HttpPost]
        [Authorize(Policy = "Customer")]
        public async Task<IActionResult> Add([FromBody] CustomerAddressDto dto)
        {
            var address = await _service.AddAsync(GetUserId(), dto);
            return Ok(address);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Customer")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(GetUserId(), id);
            if (!success) return NotFound(new { message = "Address not found" });
            return Ok(new { message = "Address deleted successfully" });
        }
    }

}
