using HygieneMonitoringApi.Data;
using HygieneMonitoringApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HygieneMonitoringApi.Services
{
    public class InfirmierService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InfirmierService> _logger;

        public InfirmierService(ApplicationDbContext context, ILogger<InfirmierService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Infirmier>> GetAllInfirmiers()
        {
            _logger.LogInformation("Récuperation de touts les infirmiers");
            return await _context.Infirmiers.ToListAsync();
        }

        public async Task<Infirmier?> GetInfirmierById(int id)
        {
            _logger.LogInformation($"Récuperation de l'infirmier avec l'ID {id}");
            return await _context.Infirmiers.FindAsync(id);
        }

        public async Task<Infirmier> CreateInfirmier(Infirmier infirmier)
        {
            _logger.LogInformation($"Création d'un nouveau infirmier: {infirmier.Name}");
            _context.Infirmiers.Add(infirmier);
            await _context.SaveChangesAsync();
            return infirmier;
        }

        public async Task<bool> UpdateInfirmier(int id, Infirmier infirmier)
        {
            if (id != infirmier.Id)
            {
                _logger.LogWarning($"Tentative de mise à jour de l'infirmier échouée : ID de la route ({id}) ne correspand pas à l'ID de la requête ({infirmier.Id}).");
                return false;
            }

            _context.Entry(infirmier).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Infirmier avec l'ID : {id} mis à jour avec succès.");
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await InfirmierExists(id))
                {
                    _logger.LogWarning($"Tentative de mise à jour de l'infirmière échouée : L'infirmière avec l'ID {id} n'existe pas.");
                    return false;
                }
                else
                {
                    throw;
                }
            }
        }

        public async Task<bool> DeleteInfirmier(int id)
        {
            _logger.LogInformation($"Suppression de l'infirmier de l'ID: {id}");
            var infirmier = await _context.Infirmiers.FindAsync(id);
            if (infirmier == null)
            {
                _logger.LogWarning($"Impossible de supprimer l'infirmier : L'infirmier avec l'ID {id} n'a pas été trouvé.");
                return false;
            }

            _context.Infirmiers.Remove(infirmier);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Infirmier avec l'ID: {id} supprimé avec succès.");
            return true;
        }

        private async Task<bool> InfirmierExists(int id)
        {
            return await _context.Infirmiers.AnyAsync(e => e.Id == id);
        }
    }
        
}