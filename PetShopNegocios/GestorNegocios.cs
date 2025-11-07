using PetShop.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopNegocios
{
    internal class GestorNegocios
    {
    }
}
    

namespace PetShop.Negocios
{
    
    public class GestorNegocios
    {
        
        private AccesoDatos capaDatos;

        public GestorNegocios()
        {
            capaDatos = new AccesoDatos();
        }

      
        public List<Dueño> ObtenerListaDueños()
        {
          
            DataTable tablaDueños = capaDatos.ObtenerDueños();

         
            List<Dueño> lista = new List<Dueño>();

            foreach (DataRow fila in tablaDueños.Rows)
            {
                Dueño d = new Dueño(
                    fila["Nombre"].ToString(),
                    0,  
                    "", 
                    (int)fila["ID_Dueño"]
                );
                lista.Add(d);
            }

            
            return lista;
        }

        public bool RegistrarNuevaMascota(Perro perro, int idCliente)
        {
            
            return capaDatos.GuardarMascota(
                perro.Nombre,
                "Perro", 
                perro.Raza,
                perro.Edad,
                perro.Peso,
                idCliente
            );
        }
    }
}