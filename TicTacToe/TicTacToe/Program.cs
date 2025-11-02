using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("____________________________________________________");
            Console.WriteLine("____________________Tic Tac Toe_____________________");
            Console.WriteLine("____________________________________________________");

            Spieler spieler1 = new Spieler("Spieler 1",'x');
            Spieler spieler2 = new Spieler("Spieler 2",'O');
            Spieler aktuellerSpieler = spieler1;

            Spielfeld spiel = new Spielfeld();
            bool draw = true;

            while (true) {
                spiel.zeigeSpielfeld();
                int rows, cols;

                Console.WriteLine(aktuellerSpieler.getName() + ", wähle als erstes die Spalte von (1-3): ");
                int.TryParse(Console.ReadLine(), out cols);

                Console.WriteLine("Jetzt die Zeile von (1-3): ");
                int.TryParse(Console.ReadLine(), out rows);

                if(!spiel.setzeSymbol(rows - 1, cols - 1, aktuellerSpieler.getSymbol()))
                {
                    Console.WriteLine("Ungültiger Zug, versuche es erneut!");
                    continue;
                }


                if (spiel.pruefeVerlust(aktuellerSpieler.getSymbol()))
                {
                    spiel.zeigeSpielfeld();
                    Console.WriteLine(aktuellerSpieler.getName() + " hat gewonnen");
                    draw = false;
                    break;
                }

                if(aktuellerSpieler == spieler1)
                {
                    aktuellerSpieler = spieler2;
                }else
                {
                    aktuellerSpieler = spieler1;
                }
            }
            if (draw)
            {
                Console.WriteLine("Kein Gewinner!");
            }
        }
    }
}
