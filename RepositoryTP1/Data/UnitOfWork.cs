using Microsoft.Data.SqlClient;

using RepositoryTP1.Data;

namespace RepositoryTP1.Data
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private SqlTransaction _transaction;
        public IFacturaRepository FacturaRepository { get; }
        public IDetalleFacturaRepository DetalleFacturaRepository {  get; }

        public UnitOfWork(string cnnString)
        {
            _connection = new SqlConnection(cnnString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();

            FacturaRepository = new FacturaRepositoryDAO(_connection, _transaction);
            DetalleFacturaRepository = new DetalleFacturaRepositoryDAO(_connection, _transaction);
        }


        public void Dispose()
        {
            if (_transaction is not null)
            {
                _transaction.Dispose();
            }

            if (_connection is not null)
            {
                _connection.Close();
                _connection.Dispose();
            }

        }

        public void SaveChanges()
        {
            try
            {
                _transaction.Commit();
            }
            catch (Exception ex)
            {
                _transaction.Rollback();
                throw new Exception($"Error al guardar los cambios en la base de datos", ex);
            }

        }
    }
}
