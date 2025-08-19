// FloorPlanController.cs
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using System;
using HygieneMonitoringApi.DTOs;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace HygieneMonitoringApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FloorPlanController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FloorPlanController> _logger;
        // Utilisez une variable statique pour stocker le chemin du plan actuel
        // C'est une solution simple pour le prototype, en production il faudrait utiliser une base de données
        private static string? _currentFloorPlanPath;

        public FloorPlanController(IWebHostEnvironment env, ILogger<FloorPlanController> logger)
        {
            _env = env;
            _logger = logger;
        }

        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFloorPlan([FromForm] UploadFloorPlanRequestDTO requestDTO)
        {
            if (requestDTO.File == null || requestDTO.File.Length == 0)
            {
                _logger.LogWarning("Aucun fichier n'a été téléchargé.");
                return BadRequest("Aucun fichier n'a été fourni.");
            }

            _logger.LogInformation($"Détails du fichier: Nom={requestDTO.File.FileName}, Taille={requestDTO.File.Length}, ContentType={requestDTO.File.ContentType}");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
                _logger.LogInformation($"Création du dossier d'upload: {uploadsFolder}");
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + requestDTO.File.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            try
            {
                using (var steam = new FileStream(filePath, FileMode.Create))
                {
                    await requestDTO.File.CopyToAsync(steam);
                }

                if (System.IO.File.Exists(filePath))
                {
                    var fileInfo = new FileInfo(filePath);
                    _logger.LogInformation($"Fichier '{uniqueFileName}' téléchargé avec succès. Taille: {fileInfo.Length} bytes. Chemin: '{filePath}'");
                }
                else
                {
                    _logger.LogError($"Le fichier n'a pas été créé au chemin: {filePath}");
                    return StatusCode(500, "Échec du téléchargement du fichier - fichier non créé");
                }

                var relativePath = Path.Combine("images", uniqueFileName).Replace("\\", "/");

                // Mettre à jour le chemin du plan actuel
                _currentFloorPlanPath = relativePath;
                _logger.LogInformation($"Nouveau chemin du plan d'étage actuel défini: {_currentFloorPlanPath}");

                _logger.LogInformation($"Retour du chemin relatif: {relativePath}");

                return Ok(new { path = relativePath });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du téléchargement du plan d'étage.");
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }
        
        // NOUVEL ENDPOINT POUR RÉCUPÉRER LE CHEMIN DU PLAN ACTUEL
        [HttpGet("Current")]
        public IActionResult GetCurrentFloorPlan()
        {
            if (string.IsNullOrEmpty(_currentFloorPlanPath))
            {
                // Si aucune image n'a été téléchargée, on peut chercher la plus récente
                var imagesFolder = Path.Combine(_env.WebRootPath, "images");
                if (Directory.Exists(imagesFolder))
                {
                    var latestFile = Directory.GetFiles(imagesFolder, "*.*", SearchOption.TopDirectoryOnly)
                                        .Where(file => file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                                                       file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                                                       file.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                                        .OrderByDescending(f => new FileInfo(f).CreationTime)
                                        .FirstOrDefault();
                    if (latestFile != null)
                    {
                        var fileName = Path.GetFileName(latestFile);
                        _currentFloorPlanPath = $"images/{fileName}";
                    }
                }
            }

            if (string.IsNullOrEmpty(_currentFloorPlanPath))
            {
                return NotFound("Aucun plan d'étage actuel n'a été trouvé.");
            }

            return Ok(new { path = _currentFloorPlanPath });
        }
    }
}