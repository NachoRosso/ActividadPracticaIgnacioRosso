namespace RepositoryTP1.Data
{
    internal interface IUnitOfWork : IDisposable
    {
        IFacturaRepository FacturaRepository { get; }
        IDetalleFacturaRepository DetalleFacturaRepository { get; }
        void SaveChanges();
    }
}
