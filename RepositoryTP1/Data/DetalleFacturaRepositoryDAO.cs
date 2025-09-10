using Microsoft.Data.SqlClient;

using RepositoryTP1.Domain;

using System.Data;

namespace RepositoryTP1.Data
{
    internal class DetalleFacturaRepositoryDAO : IDetalleFacturaRepository
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;

        public DetalleFacturaRepositoryDAO(SqlConnection connection, SqlTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public void Save(int idFactura, DetalleDeFactura detalleDeFactura)
        {
            SqlCommand cmd = new SqlCommand("SP_GRABAR_DETALLE_FACTURA", _connection, _transaction);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@facturaId", idFactura);
            cmd.Parameters.AddWithValue("@articuloId", detalleDeFactura.ArticuloId);
            cmd.Parameters.AddWithValue("@cantidad", detalleDeFactura.Cantidad);
            cmd.Parameters.AddWithValue("@precio", detalleDeFactura.Precio);
            cmd.ExecuteNonQuery();
        }
    }
}
