using System;
using System.Collections.Generic;

namespace FloristeriaBridget.Forms
{
    public class DatosOrdenCompra
    {
        public int                  IdOrdenCompra { get; set; }
        public DateTime             FechaOrden    { get; set; }
        public DateTime             FechaEntrega  { get; set; }
        public int                  IdResponsable { get; set; }
        public string               Responsable   { get; set; } = "";
        public int                  IdProveedor   { get; set; }
        public string               Proveedor     { get; set; } = "";
        public List<FilaProductoOC> Productos     { get; set; } = new List<FilaProductoOC>();

        public decimal Total
        {
            get
            {
                decimal t = 0;
                foreach (var p in Productos) t += p.Total;
                return t;
            }
        }
    }
}
