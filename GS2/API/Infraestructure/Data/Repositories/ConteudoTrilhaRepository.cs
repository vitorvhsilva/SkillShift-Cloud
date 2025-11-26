using API.Domain.Entities;
using API.Domain.Interface;
using API.Infraestructure.Data.AppData;
using Microsoft.EntityFrameworkCore;

namespace API.Infraestructure.Data.Repositories
{
    public class ConteudoTrilhaRepository : IConteudoTrilhaRepository
    {
        private readonly ApplicationDbContext _context;
        public ConteudoTrilhaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task DeleteConteudoTrilha(string IdTrilha)
        {
            await _context.ConteudosTrilha
                .Where(ct => ct.IdTrilha == IdTrilha)
                .ExecuteDeleteAsync();
        }

        public async Task<ConteudoTrilha> PegarConteudoTrilha(string IdConteudo)
        {
            return await _context.ConteudosTrilha.FirstOrDefaultAsync(ct => ct.IdConteudoTrilha == IdConteudo);
        }

        public async Task<IEnumerable<ConteudoTrilha>> PegarTodasOsConteudosTrilha(string IdTrilha)
        {
            return await _context.ConteudosTrilha.Where(ct => ct.IdTrilha == IdTrilha).ToListAsync();
        }

        public async Task SalvarConteudoTrilha(ConteudoTrilha conteudoTrilha)
        {
            await _context.ConteudosTrilha.AddAsync(conteudoTrilha);
            await _context.SaveChangesAsync();
        }

        public async Task updateConteudoTrilha(ConteudoTrilha conteudoTrilha)
        {
            _context.ConteudosTrilha.Update(conteudoTrilha);
            await _context.SaveChangesAsync();
        }
    }
}
