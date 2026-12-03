using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectAdmin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserActivityLogsController : ControllerBase
    {
        private readonly IUserActivityLogService _service;

        public UserActivityLogsController(
            IUserActivityLogService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var log = await _service.GetByIdAsync(id);
            return log == null ? NotFound() : Ok(log);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateUserActivityLogDto dto)
        {
            try
            {
                var log = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = log.ActivityLogId },
                    log);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
