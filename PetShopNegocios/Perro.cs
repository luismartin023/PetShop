using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopNegocios
{
    internal class Perro
    {
    }
}

namespace PetShop.Negocios
{
    public class Perro : SerVivo
    {
        public string Raza { get; set; }
        public double Peso { get; set; }

        public Perro(string nombre, int edad, string raza, double peso)
            : base(nombre, edad) 
        {
            this.Raza = raza;
            this.Peso = peso;
        }

        public override string RealizarDiagnostico()
        {
            return $"El perro {this.Nombre} (Raza: {this.Raza}) está siendo diagnosticado.";
        }

        public override string CalcularDosis()
        {
          
            double dosisCalculada = 1.5 * this.Peso;
            return $"La dosis para {this.Nombre} (Peso: {this.Peso}kg) es de {dosisCalculada} mg.";
        }
    }
}