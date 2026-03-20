using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TICTacToeGame
{
    class Game
    {
        Board board = new Board();
        char currentPlayer = 'X';
        int xWins = 0;
        int oWins = 0;

        public void Start()
        {
            while (true)
            {
                int turns = 0;
                board.Reset();

                while (true)
                {
                    Console.Clear();


                    Console.WriteLine("Scoreboard");
                    Console.WriteLine("Player X Wins: " + xWins);
                    Console.WriteLine("Player O Wins: " + oWins);
                    Console.WriteLine("-------------------");

                    board.Display();

                    Console.WriteLine("Player " + currentPlayer + " Turn");
                    Console.Write("Enter position (1-9): ");

                    int pos;
                    bool valid = int.TryParse(Console.ReadLine(), out pos);

                    if (!valid || pos < 1 || pos > 9)
                    {
                        Console.WriteLine("Invalid input! Enter number 1-9");
                        Console.ReadKey();
                        continue;
                    }

                    if (board.cells[pos - 1] == 'X' || board.cells[pos - 1] == 'O')
                    {
                        Console.WriteLine("Position already taken!");
                        Console.ReadKey();
                        continue;
                    }

                    board.cells[pos - 1] = currentPlayer;
                    turns++;


                    if (CheckWin())
                    {
                        Console.Clear();
                        board.Display();
                        Console.WriteLine("Player " + currentPlayer + " Wins!");

                        if (currentPlayer == 'X') xWins++;
                        else oWins++;

                        break;
                    }


                    if (turns == 9)
                    {
                        Console.Clear();
                        board.Display();
                        Console.WriteLine("Game Draw!");
                        break;
                    }


                    currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
                }


                Console.WriteLine("Play Again? (y/n)");
                char again = Convert.ToChar(Console.ReadLine().ToLower());

                if (again != 'y')
                    break;
            }
        }


        bool CheckWin()
        {
            char[] b = board.cells;


            if (b[0] == b[1] && b[1] == b[2]) return true;
            if (b[3] == b[4] && b[4] == b[5]) return true;
            if (b[6] == b[7] && b[7] == b[8]) return true;


            if (b[0] == b[3] && b[3] == b[6]) return true;
            if (b[1] == b[4] && b[4] == b[7]) return true;
            if (b[2] == b[5] && b[5] == b[8]) return true;


            if (b[0] == b[4] && b[4] == b[8]) return true;
            if (b[2] == b[4] && b[4] == b[6]) return true;

            return false;
        }
    }
}