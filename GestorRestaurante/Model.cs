using System.Collections.Generic;

namespace GestorRestaurante.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public override string ToString() => Nombre;
    }

    public class Platillo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public Categoria Categoria { get; set; }
        public decimal Precio { get; set; }
    }

    public class DetalleOrden
    {
        public Platillo Platillo { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio => Platillo?.Precio ?? 0;
        public decimal Subtotal => Precio * Cantidad;
    }

    public class Orden
    {
        public int Id { get; set; }
        public List<DetalleOrden> Detalles { get; } = new List<DetalleOrden>();
        public decimal Total
        {
            get
            {
                decimal t = 0;
                foreach (var d in Detalles) t += d.Subtotal;
                return t;
            }
        }
    }
}
