using AgriConnectAdmin.DTOs;
using AgriConnectAdmin.IServices;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnectAdmin.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemAnnouncementsController : ControllerBase
    {
        private readonly ISystemAnnouncementService _service;

        public SystemAnnouncementsController(
            ISystemAnnouncementService service)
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
            var announcement = await _service.GetByIdAsync(id);

            return announcement == null
                ? NotFound()
                : Ok(announcement);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateSystemAnnouncementDto dto)
        {
            try
            {
                var announcement =
                    await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = announcement.AnnouncementId },
                    announcement);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, UpdateSystemAnnouncementDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            return deleted ? NoContent() : NotFound();
        }
    }
}
