using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopNegocios
{
    internal class Veterinario
    {
    }
}

namespace PetShop.Negocios
{
    public class Veterinario : SerVivo
    {
        public string Especialidad { get; set; }

        public int Id_Veterinario { get; set; }

        public Veterinario(string nombre, int edad, string especialidad)
            : base(nombre, edad)
        {
            this.Especialidad = especialidad;
        }

        public override string RealizarDiagnostico()
        {
            return $"El Dr. {this.Nombre} ({this.Especialidad}) está comenzando el chequeo.";
        }
    }
}