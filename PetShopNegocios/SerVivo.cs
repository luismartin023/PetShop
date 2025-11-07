using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopNegocios
{
    public class SerVivo
    {
    }
}


namespace PetShop.Negocios
{
   
    public abstract class SerVivo
    {
        
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public SerVivo(string nombre, int edad)
        {
            this.Nombre = nombre;
            this.Edad = edad;
        }

        public string Saludar()
        {
            return $"Hola, mi nombre es {this.Nombre}";
        }

        public virtual string CalcularDosis()
        {
            return "Este ser vivo no requiere cálculo de dosis.";
        }

        public abstract string RealizarDiagnostico();
    }

}