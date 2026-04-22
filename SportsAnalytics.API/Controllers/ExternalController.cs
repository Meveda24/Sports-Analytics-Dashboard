using Microsoft.AspNetCore.Mvc;
using SportsAnalytics.Core.Services;
using System.Threading.Tasks;

namespace SportsAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalController : ControllerBase
    {
        private readonly ExternalApiService _externalService;

        public ExternalController(ExternalApiService externalService)
        {
            _externalService = externalService;
        }

        // GET: api/external/test
        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var data = await _externalService.GetMatchesRawAsync();
                return Ok(data);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = "Bağlantı hatası", Error = ex.Message });
            }
        }

        // POST: api/external/sync
        [HttpPost("sync")]
        public async Task<IActionResult> SyncData([FromServices] DataSyncService syncService)
        {
            try
            {
                var count = await syncService.SyncMatchesAsync();
                return Ok(new { Message = "Veri eşitleme başarılı", SyncedCount = count });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = "Eşitleme hatası", Error = ex.Message });
            }
        }
    }
}
