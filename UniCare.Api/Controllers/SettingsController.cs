using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;

namespace UniCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ISettingsService _service;

        public SettingsController(ISettingsService service)
        {
            _service = service;
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<Setting>> Get()
        {
            var settings = await _service.GetSettingsAsync();
            return Ok(settings);
        }
        [Authorize(Policy = "Admin")]
        [HttpPut]
        public async Task<ActionResult<Setting>> Update(SettingsDto dto)
        {
            if (dto.MaintinanceImagesNum <= 0)
                return BadRequest("Number of images must be greater than zero.");

            var updated = await _service.UpdateSettingsAsync(dto);
            return Ok(updated);
        }
    }

}
