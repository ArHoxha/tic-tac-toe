using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Spieler
    {
        private string name;
        private char symbol;

        public Spieler(string name, char symbol)
        {
            this.name = name;
            this.symbol = symbol;
        }

        public String getName() {  return name; }
        public char getSymbol() {  return symbol; }
    }
}
