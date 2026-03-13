using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPOO
{
    public class Personaje
    {
        public string Nombre { get; set; }
        public int Vida { get; set; }
        public int Ataque { get; set; }
        public int VidaMaxima { get; set; } // Implementacion para resetear la vida a su valor original
        public string ImagenRuta { get; set; }

        public Personaje(string nombre, int vida, int ataque, string imagenRuta = "")
        {
            Nombre = nombre;
            Vida = vida;
            VidaMaxima = vida; // Guarda la vida original
            Ataque = ataque;
            ImagenRuta = imagenRuta;
        }

        public void Atacar(Personaje objetivo)
        {
            Console.WriteLine($"{Nombre} ataca a {objetivo.Nombre} con {Ataque} puntos de ataque.");
            objetivo.Vida -= Ataque;
            if (objetivo.Vida < 0)
                objetivo.Vida = 0;
            Console.WriteLine($"{objetivo.Nombre} tiene ahora {objetivo.Vida} puntos de vida.");
        }

        public virtual int Atacar()
        {
            throw new NotImplementedException();
        }
    }
}