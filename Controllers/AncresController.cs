using Microsoft.AspNetCore.Mvc;
using HygieneMonitoringApi.Models;
using HygieneMonitoringApi.Services;

namespace HygieneMonitoringApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AncresController : ControllerBase
    {
        private readonly AncreService _ancreService;
        private readonly ILogger<AncresController> _logger;

        public AncresController(AncreService ancreService, ILogger<AncresController> logger)
        {
            _ancreService = ancreService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ancre>>> GetAncres()
        {
            _logger.LogInformation("Requête GET: /api/Ancres");
            var ancres = await _ancreService.GetAllAncres();
            return Ok(ancres);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Ancre>> GetAncre(int id)
        {
            _logger.LogInformation($"Requête GET: /api/Ancres/{id}");
            var ancre = await _ancreService.GetAncreById(id);
            if (ancre == null)
            {
                return NotFound();
            }
            return Ok(ancre);
        }

        [HttpPost]
        public async Task<ActionResult<Ancre>> PostAncre(Ancre ancre)
        {
            _logger.LogInformation($"Requête POST: /api/Ancres - Création de l'ancre : {ancre.Name}");
            var createdAncre = await _ancreService.CreateAncre(ancre);
            return CreatedAtAction(nameof(GetAncre), new { id = createdAncre.Id }, createdAncre);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAncre(int id, Ancre ancre)
        {
            _logger.LogInformation($"Requête PUT: /api/Ancres/{id} - Mise à jour de l'ancre : {ancre.Name}");
            var success = await _ancreService.UpdateAncre(id, ancre);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAncre(int id)
        {
            _logger.LogInformation($"Requête DELETE: /api/Ancres/{id}");
            var success = await _ancreService.DeleteAncre(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent(); 
        }
    }
}