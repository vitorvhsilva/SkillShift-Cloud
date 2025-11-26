using API.Domain.Entities;

namespace API.Domain.Interface
{
    public interface ITrilhaRepository
    {
        public Task<IEnumerable<Trilha>> PegarTodasAsTrilhas();
        public Task<Trilha> PegarTrilha(string IdTrilha);
        public Task SalvarTrilha(Trilha trilha);
        public Task updateTrilha(Trilha trilha);

        public Task DeleteTrilha(string IdTrilha);
    }
}
