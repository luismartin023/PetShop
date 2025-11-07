using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShopNegocios
{
    internal class Dueño
    {
    }
}



namespace PetShop.Negocios
{
    public class Dueño : SerVivo
    {
        public string Telefono { get; set; }

        public int ID_Dueño { get; set; }

        public List<Perro> MascotasDelDueño { get; set; }

        public Dueño(string nombre, int edad, string telefono, int id_dueño)
            : base(nombre, edad)
        {
            this.Telefono = telefono;
            this.ID_Dueño = id_dueño;
            this.MascotasDelDueño = new List<Perro>(); 
        }

        public override string RealizarDiagnostico()
        {
            return $"El dueño {this.Nombre} está explicando los síntomas de su mascota.";
        }
    }
}