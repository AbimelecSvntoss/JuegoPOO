using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPOO
{
    public class Mago : Personaje
    {
        public Mago() : base("Mago", 80, 25, "Imagenes\\Mago.png") { }
        public override int Atacar()
        {
            return Ataque + 10; // El mago tiene un ataque especial que añade 10 puntos de daño

        }
    }
}
