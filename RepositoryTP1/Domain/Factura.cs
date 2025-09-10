namespace RepositoryTP1.Domain
{
    public class Factura
    {
        public int ID { get; set; }
        public string NroFactura { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public int FormaDePagoId { get; set; }
        public string Clientes { get; set; } = null!;

        public FormaDePago FormaDePago { get; set; } = new();
        public List<DetalleDeFactura> DetallesDeFacturas { get; set; } = new List<DetalleDeFactura>();

        public decimal Total()
        {
            decimal total = 0;
            foreach (var detalle in DetallesDeFacturas)
            {
                total += detalle.SubTotal();
            }

            return total;
        }
    }
}
