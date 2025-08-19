using Microsoft.AspNetCore.Mvc;
using HygieneMonitoringApi.Models;
using HygieneMonitoringApi.Services;

namespace HygieneMonitoringApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZonesController : ControllerBase
    {
        private readonly ZoneService _zoneService;
        private readonly ILogger<ZonesController> _logger;

        public ZonesController(ZoneService zoneService, ILogger<ZonesController> logger)
        {
            _zoneService = zoneService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zone>>> GetZones()
        {
            _logger.LogInformation("Requête GET: /api/Zones");
            var zones = await _zoneService.GetAllZones();
            return Ok(zones);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Zone>> GetZone(int id)
        {
            _logger.LogInformation($"Requête GET: /api/Zones/{id}");
            var zone = await _zoneService.GetZoneById(id);
            if (zone == null)
            {
                return NotFound();
            }
            return Ok(zone);
        }

        [HttpPost]
        public async Task<ActionResult<Zone>> PostZone(Zone zone)
        {
            _logger.LogInformation($"Requête POST: /api/Zones - Création de la zone : {zone.Name}");
            var createdZone = await _zoneService.CreateZone(zone);
            return CreatedAtAction(nameof(GetZone), new { id = createdZone.Id }, createdZone);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutZone(int id, Zone zone)
        {
            _logger.LogInformation($"Requête PUT: /api/Zones/{id} - Mise à jour de la zone : {zone.Name}");
            var success = await _zoneService.UpdateZone(id, zone);
            if (!success)
            {
                return NotFound();
            }
            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZone(int id)
        {
            _logger.LogInformation($"Requête DELETE: /api/Zones/{id}");
            var success = await _zoneService.DeleteZone(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }        
    }
}