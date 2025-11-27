using Microsoft.AspNetCore.Mvc;
using NutriFlow.Dtos;
using NutriFlow.Services;

namespace NutriFlow.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();
            return Ok(ApiResponse<List<UserResponse>>.Ok(items, "Users retrieved"));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return Ok(ApiResponse<UserResponse>.Ok(item, "User retrieved"));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserRequest request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, ApiResponse<UserResponse>.Ok(created, "User created"));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserRequest request)
        {
            var updated = await _service.UpdateAsync(id, request);
            return Ok(ApiResponse<UserResponse>.Ok(updated, "User updated"));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "User deleted"));
        }
    }
}
