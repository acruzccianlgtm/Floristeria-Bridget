namespace FloristeriaBridget.Forms
{
    public class FilaProductoOC
    {
        public int     IdProducto     { get; set; }
        public string  Nombre         { get; set; } = "";
        public int     Cantidad       { get; set; } = 1;
        public string  Unidad         { get; set; } = "Unidad";
        public decimal PrecioUnitario { get; set; } = 0m;
        public decimal Total => Cantidad * PrecioUnitario;

        
    }
}
