using Jubo.Models;
using Jubo.Services;
using Microsoft.AspNetCore.Mvc;

namespace Jubo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController(IOrderService service) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
        {
            var created = await service.CreateAsync(dto.PatientId, dto.Message);
            return CreatedAtAction(nameof(GetByPatient), new { patientId = created.PatientId }, created);
        }

        // 提供一個查詢用的 endpoint（可選）
        [HttpGet("by-patient/{patientId:int}")]
        public IActionResult GetByPatient(int patientId) => Ok(); // 前端主要走 /patients/{id}/orders

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderUpdateDto dto)
            => (await service.UpdateAsync(id, dto.Message)) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
            => (await service.DeleteAsync(id)) ? NoContent() : NotFound();
    }
}
