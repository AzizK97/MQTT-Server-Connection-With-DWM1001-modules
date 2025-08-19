using Microsoft.AspNetCore.Mvc;
using HygieneMonitoringApi.Models;
using HygieneMonitoringApi.Services;


namespace HygieneMonitoringApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class InfirmierController : ControllerBase
    {
        private readonly InfirmierService _infirmierService;
        private readonly ILogger<InfirmierController> _logger;

        public InfirmierController(InfirmierService infirmierService, ILogger<InfirmierController> logger)
        {
            _infirmierService = infirmierService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Infirmier>>> GetInfirmiers()
        {
            _logger.LogInformation("Récupération de tous les infirmiers.");
            var infirmiers = await _infirmierService.GetAllInfirmiers();
            return Ok(infirmiers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Infirmier>> GetInfirmier(int id)
        {
            _logger.LogInformation($"Requête GET: /api/Infirmiers/{id}");
            var infirmier = await _infirmierService.GetInfirmierById(id);
            if (infirmier == null)
            {
                _logger.LogWarning($"Infirmier avec l'ID {id} non trouvé.");
                return NotFound();
            }

            return Ok(infirmier);
        }

        [HttpPost]
        public async Task<ActionResult<Infirmier>> PostInfirmier(Infirmier infirmier)
        {
            _logger.LogInformation($"Requête POST: /api/infirmiers - Création de l'infirmière : {infirmier.Name}");
            var createdInfirmier = await _infirmierService.CreateInfirmier(infirmier);
            return CreatedAtAction(nameof(GetInfirmier), new { id = createdInfirmier.Id }, createdInfirmier);

        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInfirmiere(int id, Infirmier infirmier)
        {
            _logger.LogInformation($"Requête PUT: /api/infirmiers/{id} - Mise à jour de l'infirmière : {infirmier.Name}");
            var success = await _infirmierService.UpdateInfirmier(id, infirmier);

            if (!success)
            {
                return NotFound(); 
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInfirmiere(int id)
        {
            _logger.LogInformation($"Requête DELETE: /api/infirmiers/{id}");
            var success = await _infirmierService.DeleteInfirmier(id);

            if (!success)
            {
                return NotFound(); 
            }

            return NoContent(); 
        }
    }
}