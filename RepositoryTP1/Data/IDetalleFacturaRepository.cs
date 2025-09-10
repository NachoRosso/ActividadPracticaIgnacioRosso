using Microsoft.Data.SqlClient;

using RepositoryTP1.Domain;

namespace RepositoryTP1.Data
{
    internal interface IDetalleFacturaRepository
    {
        void Save(int idFactura, DetalleDeFactura detalleDeFactura);
    }
}
