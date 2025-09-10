using RepositoryTP1.Domain;

namespace RepositoryTP1.Data
{
    public interface IFacturaRepository
    {
        int Save(Factura factura);
    }
}
