using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using HygieneMonitoringApi.Data;
using HygieneMonitoringApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HygieneMonitoringApi.Services
{
    public class AncreService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AncreService> _logger;

        public AncreService(ApplicationDbContext context, ILogger<AncreService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Ancre>> GetAllAncres()
        {
            _logger.LogInformation("Récupération de toutes les ancres.");
            return await _context.Ancres.ToListAsync();
        }

        public async Task<Ancre?> GetAncreById(int id)
        {
            _logger.LogInformation($"Récupération de l'ancre avec l'ID {id}.");
            return await _context.Ancres.FindAsync(id);
        }

        public async Task<Ancre> CreateAncre(Ancre ancre)
        {
            _logger.LogInformation($"Création d'une nouvelle ancre: {ancre.Name}");
            _context.Ancres.Add(ancre);
            await _context.SaveChangesAsync();
            return ancre;
        }

        public async Task<bool> UpdateAncre(int id, Ancre ancre)
        {
            if (id != ancre.Id)
            {
                _logger.LogWarning($"Tentative de mise à jour de l'ancre échouée : ID de la route ({id}) ne correspond pas à l'ID de la requête ({ancre.Id}).");
                return false;
            }

            _context.Entry(ancre).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Ancre avec l'ID : {id} mise à jour avec succès.");
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await AncreExists(id))
                {
                    _logger.LogWarning($"Tentative de mise à jour de l'ancre échouée : L'ancre avec l'ID {id} n'existe pas.");
                    return false;
                }
                else
                {
                    throw;
                }
            }
        }

        public async Task<bool> DeleteAncre(int id)
        {
            var ancre = await GetAncreById(id);
            if (ancre == null)
            {
                _logger.LogWarning($"Tentative de suppression de l'ancre échouée : L'ancre avec l'ID {id} n'existe pas.");
                return false;
            }

            _context.Ancres.Remove(ancre);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Ancre avec l'ID : {id} supprimée avec succès.");
            return true;
        }

        private async Task<bool> AncreExists(int id)
        {
            return await _context.Ancres.AnyAsync(e => e.Id == id);
        }
    }
}