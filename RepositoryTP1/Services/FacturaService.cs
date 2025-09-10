using RepositoryTP1.Data;
using RepositoryTP1.Domain;

namespace RepositoryTP1.Services
{
    public class FacturaService
    {
        private readonly IUnitOfWork _unitOfWork;
        public FacturaService()
        {
            _unitOfWork = new UnitOfWork(Properties.Resources.connectionString);
        }

        public void RegistrarFactura(Factura factura)
        {
            int idFactura = _unitOfWork.FacturaRepository.Save(factura);

            foreach (var detalle in factura.DetallesDeFacturas)
            {
                _unitOfWork.DetalleFacturaRepository.Save(idFactura, detalle);
            }

            _unitOfWork.SaveChanges();
        }
    }
}
