using System.ComponentModel.DataAnnotations.Schema;

namespace Performance.EN
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; }
    }

    public class StressResult
    {
        public string Tecnologia { get; set; }
        public int Iteraciones { get; set; }
        public long TiempoTotalMs { get; set; }
        public double PromedioMs => TiempoTotalMs / (double)Iteraciones;
    }


}
