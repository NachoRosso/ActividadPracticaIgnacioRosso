using Microsoft.Data.SqlClient;

using RepositoryTP1.Domain;

using System.Data;


namespace RepositoryTP1.Data
{
    public class FacturaRepositoryDAO : IFacturaRepository
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;

        public FacturaRepositoryDAO(SqlConnection connection, SqlTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public int Save(Factura factura)
        {
            SqlCommand cmd = new SqlCommand("SP_GRABAR_FACTURA", _connection, _transaction);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nroFactura", factura.NroFactura);
            cmd.Parameters.AddWithValue("@formaDePagoId", factura.FormaDePagoId);

            SqlParameter param = new SqlParameter("@id", SqlDbType.Int);
            param.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(param);
            cmd.ExecuteNonQuery();

            return (int)param.Value;
        }
    }
}
