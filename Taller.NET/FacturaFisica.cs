namespace Taller.NET
{
    internal class FacturaFisica : Factura
    {
        public string NumeroFactura { get; set; }
        public string Cliente { get; set; }
        public int Total { get; set; }
    }
}