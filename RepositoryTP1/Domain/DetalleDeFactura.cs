namespace RepositoryTP1.Domain
{
    public class DetalleDeFactura
    {
        public int ID { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public int ArticuloId { get; set; }
        public int FacturaId { get; set; }

        public Factura Factura { get; set; } = new();
        public Articulo Articulo { get; set; } = new();

        public decimal SubTotal()
        {
            return Cantidad * Precio; 
        }
    }
}
