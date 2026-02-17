using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;

namespace UniCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly IRoleService _roleService;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(
            IUserService service,
            IRoleService roleService,
            UserManager<ApplicationUser> userManager)
        {
            _service = service;
            _roleService = roleService;
            _userManager = userManager;
        }

        [Authorize(Policy = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _service.GetAll();
            return Ok(users);
        }

        [Authorize(Policy = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _service.Get(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        //[Authorize(Policy = "Admin")]
        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] UserCreateDto model)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var result = await _service.Add(model);

        //    if (!result.Success)
        //        return BadRequest(result);

        //    return Ok(result);
        //}

        //// ✅ PUT: api/users/{id}
        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(string id, [FromBody] UserCreateDto model)
        //{
        //    if (string.IsNullOrEmpty(id))
        //        return BadRequest("User ID is required.");

        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    model.Id = id;
        //    var result = await _service.Update(model);

        //    if (!result.Success)
        //        return BadRequest(result);

        //    return Ok(result);
        //}
        //[Authorize(Policy = "Admin")]
        //// ✅ PUT: api/users/update-password
        //[HttpPut("update-password")]
        //public async Task<IActionResult> UpdatePasswordOrRole([FromBody] UserCreateDto model)
        //{
        //    if (string.IsNullOrEmpty(model.Id))
        //        return BadRequest("User ID is required.");

        //    var result = await _service.UpdateUserPasswordOrRole(model.Id, model.Password, model.RoleName);

        //    if (!result.Success)
        //        return BadRequest(result);

        //    return Ok(result);
        //}
        //[Authorize(Policy = "Admin")]

        // ✅ DELETE: api/users/{id}
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(string id)
        //{
        //    var result = await _service.Delete(id);

        //    if (!result.Success)
        //        return BadRequest(result);

        //    return Ok(result);
        //}
    }
}
