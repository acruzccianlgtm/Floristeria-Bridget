using System;
using System.Collections.Generic;

namespace FloristeriaBridget.Forms
{
    public class DatosFactura
    {
        public int               NumeroFactura  { get; set; }
        public string            Cliente        { get; set; } = "";
        public DateTime          Fecha          { get; set; }
        public string            MetodoPago     { get; set; } = "";
        public List<FilaProducto> Productos     { get; set; } = new List<FilaProducto>();
        public decimal           Subtotal       { get; set; }
        public decimal           PorcentajeDesc { get; set; }  
        public decimal           PorcentajeImp  { get; set; } 

        public decimal Descuento => Subtotal * PorcentajeDesc;
        public decimal Impuesto  => (Subtotal - Descuento) * PorcentajeImp;
        public decimal Total     => Subtotal - Descuento + Impuesto;
    }
}
