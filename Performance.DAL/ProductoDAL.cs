using MySqlConnector;
using System.Data;
using Performance.EN;

namespace Performance.DAL
{
    public class ProductoDAL
    {
        private readonly string _connectionString;

        public ProductoDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Producto> Listar()
        {
            var lista = new List<Producto>();

            using var cn = new MySqlConnection(_connectionString);
            using var cmd = new MySqlCommand("sp_listar_productos", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();
            using var dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Producto
                {
                    Id = dr.GetInt32("id"),
                    Nombre = dr.GetString("nombre"),
                    Precio = dr.GetDecimal("precio"),
                    FechaCreacion = dr.GetDateTime("fecha_creacion")
                });
            }
            return lista;
        }
    }
}
