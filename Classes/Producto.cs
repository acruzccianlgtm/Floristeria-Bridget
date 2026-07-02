using System;

namespace FloristeriaBridget.Classes
{
    public class Producto
    {
        public int      IdProducto      { get; set; }
        public string   NombreProducto  { get; set; }
        public string   Categoria       { get; set; }
        public int      IdCategoria     { get; set; }
        public int      IdProveedor     { get; set; }   
        public int      Stock           { get; set; }
        public decimal  PrecioUnitario  { get; set; }
        public decimal  PrecioHistorico { get; set; }
        public DateTime FechaIngreso    { get; set; }
        public int      Cantidad        { get; set; }
        public string   Proveedor       { get; set; }
        public bool     Activo          { get; set; }   

        public Producto() { }

        public Producto(int id, string nombre, string categoria, int idCategoria,
                        int stock, decimal precio, decimal precioHisto,
                        DateTime fecha, int cantidad, string proveedor = "",
                        int idProveedor = 0, bool activo = true)
        {
            IdProducto      = id;
            NombreProducto  = nombre;
            Categoria       = categoria;
            IdCategoria     = idCategoria;
            IdProveedor     = idProveedor;
            Stock           = stock;
            PrecioUnitario  = precio;
            PrecioHistorico = precioHisto;
            FechaIngreso    = fecha;
            Cantidad        = cantidad;
            Proveedor       = proveedor;
            Activo          = activo;
        }
    }
}
