using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Interface
{
    public interface IConteudoTrilhaRepository
    {
        public Task<IEnumerable<ConteudoTrilha>> PegarTodasOsConteudosTrilha(string IdTrilha);
        public Task<ConteudoTrilha> PegarConteudoTrilha(string IdConteudo);
        public Task SalvarConteudoTrilha(ConteudoTrilha conteudoTrilha);

        public Task updateConteudoTrilha(ConteudoTrilha conteudoTrilha);

        public Task DeleteConteudoTrilha(string IdTrilha);
    }
}
