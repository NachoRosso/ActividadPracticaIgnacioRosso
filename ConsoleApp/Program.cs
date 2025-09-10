using RepositoryTP1;
using RepositoryTP1.Domain;
using RepositoryTP1.Services;

//ArticuloService articuloService = new ArticuloService();
//var listado = articuloService.GetArticulos();

//foreach (var articulo in listado)
//{
//    Console.WriteLine(@$"
//    Nro: {articulo.ID}
//    Nombre del Articulo: {articulo.Nombre}
//    Precio Unitario $:{articulo.PrecioUnitario} 
//        ");
//}

List<DetalleDeFactura> deFacturaList = new List<DetalleDeFactura>
{
    new DetalleDeFactura() { FacturaId = 1, ArticuloId = 1, Precio = 154712, Cantidad = 3 },
    new DetalleDeFactura() { FacturaId = 1, ArticuloId = 2, Precio = 152897, Cantidad = 2 },
};

Factura factura = new Factura()
{
    NroFactura = "001",
    FormaDePagoId = 1,
    DetallesDeFacturas = deFacturaList
};

FacturaService facturaService = new FacturaService();
facturaService.RegistrarFactura(factura);
Console.WriteLine("Se Registro");