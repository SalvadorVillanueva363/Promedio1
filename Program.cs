using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game();
        }

        public static void Game()
        {
            int respuestaVida = 0;
            int respuestaDaño = 0;

            while (true)
            {
                Console.WriteLine("Cuanta vida tiene?");
                respuestaVida = int.Parse(Console.ReadLine());
                if (respuestaVida < 100) { break; }
                else { Console.WriteLine("NO PUEDES INSERTAR UN VALOR MAYOR A 100!!!!!!!"); }
            }

            while (true)
            {
                Console.WriteLine("Cuanto daño hace?");
                respuestaDaño = int.Parse(Console.ReadLine());
                if (respuestaDaño < 100) { break; }
                else { Console.WriteLine("NO PUEDES INSERTAR UN VALOR MAYOR A 100!!!!!!!"); }
            }
            Jugador jugador = new Jugador(respuestaVida, respuestaDaño);

            Console.WriteLine("Cuantos enemigos son?");
            int enemigosTotales = int.Parse(Console.ReadLine());
            int enemigosCreados = 0;

            List<Enemigo> enemigos = new List<Enemigo>();

            while (enemigosCreados < enemigosTotales)
            {
                Console.WriteLine($"Enemigo numero {enemigosCreados + 1}");

                int respuestaVidaEnemigo = 0;
                int respuestaDañoEnemigo = 0;

                Console.WriteLine("Cuanta vida tendra el enemigo?");
                respuestaVidaEnemigo = int.Parse(Console.ReadLine());

                Console.WriteLine("Cuanto daño hara el enemigo?");
                respuestaDañoEnemigo = int.Parse(Console.ReadLine());

                Enemigo enemigo = new Enemigo(respuestaVidaEnemigo, respuestaDañoEnemigo);
                enemigos.Add(enemigo);

                enemigosCreados++;
            }

            int QuienGano()
            {
                
                if(jugador.RetornarVida() == 0)
                {
                    return 1;
                }

                int EnemigosMuertos = 0;

                for (int i = 0; i < enemigos.Count; i++)
                {
                    if (enemigos[i].Vivo() == false)
                    {
                        EnemigosMuertos++;
                    }
                }

                if(EnemigosMuertos == enemigos.Count) { return 0; }

                return -1;
            }

            Console.WriteLine("Empieza el juego!!!");
            int turnoActual = 0;
            int turnoActualEnemigo = 0;

            while(true)
            {
                if (turnoActual == 0)
                {
                    while(true)
                    {
                        Console.WriteLine("A cual vas a atacar?");
                        int respuestaEleccion = int.Parse(Console.ReadLine());

                        Enemigo enemigoElegido = enemigos[respuestaEleccion];

                        if (enemigoElegido.Vivo())
                        {
                            enemigoElegido.perdervida(jugador.RetornarDaño());
                            turnoActual++;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Este enemigo esta muerto! Elige otro!");
                        }    
                    }
                }
                else
                {
                    jugador.perdervida(enemigos[turnoActualEnemigo].RetornarDaño());

                    Console.WriteLine($"El enemigo {turnoActualEnemigo} te ha atacado!");
                    Console.WriteLine($"Te queda {jugador.RetornarVida()} de vida!");

                    turnoActual = 0;
                    turnoActualEnemigo++;
                    if(turnoActualEnemigo >= enemigos.Count) { turnoActualEnemigo = 0; }
                }

                int ganador = QuienGano();

                if (ganador == 1)
                {
                    Console.WriteLine("Perdiste");
                    break;
                }
                else if (ganador == 0)
                {
                    Console.WriteLine("Ganaste");
                    break;
                }
            }

            Console.WriteLine("Deseas reiniciar?");
            Console.WriteLine("1) Si    2) No");

            int respuestaReinicio = int.Parse(Console.ReadLine());

            if (respuestaReinicio == 1)
            {
                Game();
            }
            else if (respuestaReinicio == 2)
            {
                Console.WriteLine("Fin del juego");
            }
        }
    }
}
