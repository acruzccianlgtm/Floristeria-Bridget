namespace FloristeriaBridget.Forms
{
    public class FilaProducto
    {
        public string  Nombre        { get; set; } = "";
        public int     Cantidad      { get; set; } = 1;
        public decimal PrecioUnitario { get; set; } = 0m;
        public decimal Total => Cantidad * PrecioUnitario;
    }
}
