using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPOO
{
    public class Guerrero : Personaje
    {
        public Guerrero() : base("Guerrero", 120, 15, "Imagenes\\Guerrero.png") { }
        public override int Atacar()
        {
            return Ataque + 5; // El guerrero tiene un ataque especial que añade 5 puntos de daño
        }
    }
}
