using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    class Jugador
    {
        int Vida;
        int Daño;

        public Jugador(int vida, int daño)
        {
            Vida = vida;
            Daño = daño;
        }

        public void perdervida(int dañoexterno)
        {
            Vida -= dañoexterno;
        }

        public int RetornarDaño()
        {
            return Daño;
        }

        public int RetornarVida()
        {
            return Vida;
        }
    }
}
