using RepositoryTP1.Data;
using RepositoryTP1.Domain;

namespace RepositoryTP1.Services
{
    public class ArticuloService
    {
        private readonly IArticuloRepository _repository;

        public ArticuloService()
        {
            _repository = new ArticuloRepositoryADO();
        }

        public List<Articulo> GetArticulos()
        {
            return _repository.GetAllArticulos();
        }
    }
}
