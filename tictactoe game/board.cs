using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TICTacToeGame
{
    class Board
    {
        public char[] cells = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        public void Display()
        {
            Console.WriteLine();
            Console.WriteLine(" " + cells[0] + " | " + cells[1] + " | " + cells[2]);
            Console.WriteLine("---+---+---");
            Console.WriteLine(" " + cells[3] + " | " + cells[4] + " | " + cells[5]);
            Console.WriteLine("---+---+---");
            Console.WriteLine(" " + cells[6] + " | " + cells[7] + " | " + cells[8]);
            Console.WriteLine();
        }

        public void Reset()
        {
            for (int i = 0; i < 9; i++)
            {
                cells[i] = (char)(i + 49);
            }
        }
    }

}