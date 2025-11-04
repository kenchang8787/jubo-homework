using Jubo.Services;
using Microsoft.AspNetCore.Mvc;

namespace Jubo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController(IPatientService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await service.GetAsync(id);
            return p is null ? NotFound() : Ok(p);
        }

        [HttpGet("{id:int}/orders")]
        public async Task<IActionResult> GetOrders(int id)
            => Ok(await service.GetOrdersAsync(id));
    }
}
