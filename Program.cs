using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negamax_tictactoe
{
    internal class Program
    {
        class TicTacToe
        {
            public static char[,] board = {
                                    {' ',' ',' '},
                                    {' ',' ',' '},
                                    {' ',' ', ' '} };
            public char[,] Board { get; set; }

            public void PrintBoard()
            {
                Console.Clear();
                Console.WriteLine("-------");
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("|{0}|{1}|{2}|", board[i, 0], board[i, 1], board[i, 2]);
                    Console.WriteLine("-------");
                }
            }

            public void ShowInstuctions()
            {
                Console.WriteLine("\nIzabrati vrednost od 1 do 9 kako je prikazano na slici dole:\n\n");

                Console.WriteLine("\t\t\t 1 | 2 | 3 \n");
                Console.WriteLine("\t\t\t-----------\n");
                Console.WriteLine("\t\t\t 4 | 5 | 6 \n");
                Console.WriteLine("\t\t\t-----------\n");
                Console.WriteLine("\t\t\t 7 | 8 | 9 \n\n");
            }

            static char player = 'X';
            static char comp = 'O';

            public char Player { get; set; }

            static bool Remi()
            {
                foreach (char c in board)
                    if (c != player && c != comp) return false;
                if (!isWinner(player) && !isWinner(comp)) return true;
                return false;
            }

            static bool isWinner(char c)
            {
                for (int i = 0; i < 3; i++)
                {
                    if ((board[i, 0] == c && board[i, 1] == c && board[i, 2] == c) || (board[0, i] == c &&
                        board[1, i] == c && board[2, i] == c)) return true;
                }
                if ((board[0, 0] == c && board[1, 1] == c && board[2, 2] == c)
                    || (board[0, 2] == c && board[1, 1] == c && board[2, 0] == c)) return true;
                return false; //uradi ovo na drugaciji nacin //->ovo je najoptimalnije jer mu je slozenost manja sa jednom for petljom.
            }

            static bool isTerminal()
            {
                return isWinner(player) || isWinner(comp) || Remi();
            }

           
            public static int NegaMax(char currentPlayer)
            {
                char opponent = (currentPlayer == player) ? comp : player;
                
                if (Remi()) return 0;
                if (isWinner(currentPlayer)) return 1;

                int best = -10000;
                
                for(int i=0;i<3;i++)
                    for(int j=0;j<3;j++)
                        if (board[i,j]==' ')
                        {
                            board[i, j] = currentPlayer;

                            int move = -NegaMax(opponent);

                            board[i, j] = ' ';

                            if (move > best)
                                best = move;
                        }
                return best;
            }
            public int FindBestMove()
            {
                int x = -1, y = -1;

                int best = -10000;

                for(int i=0;i<3;i++)
                    for(int j=0;j<3;j++)
                        if (board[i,j] != 'O' && board[i,j] != 'X')
                        {
                            board[i, j] = comp;

                            int move = -NegaMax(player);

                            board[i, j] = ' ';
                            if(move>best)
                            {
                                best = move;
                                x = i;
                                y = j;
                            }
                        }

                return x * 3 + y;
            }
            public void Play(int turn)
            {
                int x = -1, y = -1;
                PrintBoard();
                ShowInstuctions();

                while (!isTerminal())
                {
                    int n;
                    int move;
                    if (turn == 0)
                    {
                        //ovo znaci da igra kompjuter:
                        n = Math.Abs(FindBestMove());
                        x = n / 3;
                        y = n % 3;

                        board[x, y] = comp;
                       
                        PrintBoard();
                        ShowInstuctions();
                        turn = 1;
                    }
                    else
                    {
                        //ovo znaci da igra covek/igrac:
                        if (int.TryParse(Console.ReadLine(), out move) && move >= 1 && move <= 9)
                        {
                            x = (move - 1) / 3;
                            y = (move - 1) % 3;

                            if (board[x, y] == ' ')
                            {
                                board[x, y] = player;
                               
                                turn = 0;
                            }
                            else
                            {
                                Console.WriteLine("polje je vec popunjeno, probati drugo: \n");
                                PrintBoard();
                                ShowInstuctions();
                            }
                        }
                        else if (move < 1 || move > 9) Console.WriteLine("uneli ste nevalidan potez, probati opet uz uputstva:\n");
                    }

                }
                PrintBoard();
                if (isWinner(player)) Console.WriteLine("pobedili ste!");
                else if (isWinner(comp)) Console.WriteLine("izgubili ste!");
                else if (Remi()) Console.WriteLine("nereseno je!");
            }
        }

        static void Main(string[] args)
        {
            TicTacToe xo = new TicTacToe();
           xo.ShowInstuctions();
           xo.Play(1);
        }
    }
}
