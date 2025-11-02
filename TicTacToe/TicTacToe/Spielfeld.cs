using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    internal class Spielfeld
    {
        private char[,] felder;
        public Spielfeld() 
        {
            this.felder = new char[3, 3];
            feld();
        }

        public void feld()
        {
            for (int i = 0; i < felder.GetLength(0); i++)
            {
                for(int j = 0; j < felder.GetLength(1); j++)
                {
                    felder[i, j] = '-';
                }
            }
        }

        public void zeigeSpielfeld()
        {
            for (int i = 0; i < felder.GetLength(0); i++)
            {
                for (int j = 0; j < felder.GetLength(1); j++)
                {
                    Console.Write(felder[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        public bool setzeSymbol(int x, int y, char symbol)
        {
            if (x >= 0 
                && x < 3 
                && y >= 0 
                && y < 3 
                && felder[x, y] == '-' )
            {
                felder[x, y] = symbol;
                return true;
            }
            return false;
        }

        public bool pruefeVerlust(char symbol)
        {
            int rows = felder.GetLength(0);
            int cols = felder.GetLength(1);

            //Zeile
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols - 2; j++)
                {
                    if (felder[i,j] == symbol 
                        && felder[i, j + 1] == symbol 
                        && felder[i, j + 2] == symbol)
                    {
                        return true;
                    }
                }
            }

            //Spalte
            for (int j = 0; j < cols; j++)
            {
                for (int i = 0; i < rows - 2; i++)
                {
                    if (felder[i, j] == symbol 
                        && felder[i + 1, j] == symbol 
                        && felder[i + 2, j] == symbol)
                    {
                        return true;
                    }
                }
            }

            //Diagonale
            for (int i = 0; i < rows - 2; i++)
            {
                for (int j = 0; j < cols - 2; j++)
                {
                    if (felder[i, j] == symbol
                        && felder[i + 1, j + 1] == symbol
                        && felder[i + 2, j + 2] == symbol)
                    {
                        return true;
                    }
                }
            }

            //Reverse Diagonale
            for (int i = 0; i < rows - 2; i++)
            {
                for (int j = 2; j < cols; j++)
                {
                    if (felder[i, j] == symbol
                        && felder[i + 1, j - 1] == symbol
                        && felder[i + 2, j - 2] == symbol)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
