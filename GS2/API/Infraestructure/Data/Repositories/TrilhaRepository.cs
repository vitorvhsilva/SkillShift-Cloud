using API.Domain.Entities;
using API.Domain.Interface;
using API.Infraestructure.Data.AppData;
using Microsoft.EntityFrameworkCore;

namespace API.Infraestructure.Data.Repositories
{
    public class TrilhaRepository : ITrilhaRepository
    {
        private readonly ApplicationDbContext _context;
        public TrilhaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DeleteTrilha(string IdTrilha)
        {
            await _context.Trilhas.Where(t => t.IdTrilha == IdTrilha).ExecuteDeleteAsync();
        }

        public async Task<IEnumerable<Trilha>> PegarTodasAsTrilhas()
        {
            return await _context.Trilhas.Include(t => t.ConteudosTrilha).ToListAsync();
        }

        public async Task<Trilha> PegarTrilha(string IdTrilha)
        {
            return await _context.Trilhas.Include(t => t.ConteudosTrilha).FirstOrDefaultAsync(t => t.IdTrilha == IdTrilha);
        }

        public async Task SalvarTrilha(Trilha trilha)
        {
            await _context.Trilhas.AddAsync(trilha);
            await _context.SaveChangesAsync();
        }

        public async Task updateTrilha(Trilha trilha)
        {
            _context.Trilhas.Update(trilha);
            await _context.SaveChangesAsync();
        }
    }
}
