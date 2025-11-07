using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopDatos
{
    internal class AccesoDatos
    {
    }
}

namespace PetShop.Datos
{
    public class AccesoDatos
    {
        private SqlConnection conexion;
     
        private string connectionString = "Server=.;Database=PETSHOP;Trusted_Connection=True;";

        public AccesoDatos()
        {
            conexion = new SqlConnection(connectionString);
        }

        public DataTable ObtenerDueños()
        {
            DataTable tabla = new DataTable(); 

            using (conexion)
            {
                SqlCommand cmd = new SqlCommand("sp_ObtenerDueños", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                conexion.Open();

               
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabla);
            }
            return tabla; 
        }

        public DataTable ObtenerMascotas()
        {
            DataTable tabla = new DataTable();
            using (var con = new SqlConnection(connectionString))
            {
                var cmd = new SqlCommand("sp_ObtenerMascotas", con) { CommandType = CommandType.StoredProcedure };
                con.Open();
                var adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabla);
            }
            return tabla;
        }

        
        public bool GuardarMascota(string nombre, string especie, string raza, int edad, double peso, int idCliente)
        {
            int filasAfectadas = 0;
            using (var con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_insertarMascota", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Especie", especie);
                cmd.Parameters.AddWithValue("@Raza", raza);
                cmd.Parameters.AddWithValue("@Edad", edad);
                cmd.Parameters.AddWithValue("@Peso", peso);
                cmd.Parameters.AddWithValue("@Id_Cliente", idCliente);

                con.Open();
                filasAfectadas = cmd.ExecuteNonQuery();
            }
            return filasAfectadas > 0;
        }

      
    }
}


