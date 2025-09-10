using RepositoryTP1.Domain;

namespace RepositoryTP1.Data
{
    public interface IArticuloRepository
    {
        List<Articulo> GetAllArticulos();
        Articulo GetArticulo(int id);
        bool Save(Articulo articulo);
    }
}
