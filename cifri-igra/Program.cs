using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cifri_igra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Player 1, enter your 3 numbers: ");
            int[] pl1nums = Console.ReadLine().Split().Select(int.Parse).ToArray();
            if (pl1nums.Length != 3)
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("You have to enter 3 numbers only!!!");
                Console.WriteLine("Try again!"); 
                Console.ResetColor();
                Console.Write("Do you want to reset your numbers ->  ");
                string answer = Console.ReadLine().ToLower();
                if (answer == "yes")
                {
                    Console.Write("Player 1, enter your 3 numbers -> ");
                    pl1nums = Console.ReadLine().Split().Select(int.Parse).ToArray();
                    if(pl1nums.Length != 3)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("You automatically lose the game!!!");
                        Console.ResetColor();
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("Player 2 wins!!!");
                        Console.ResetColor();
                        return;
                    }
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("Player 2 wins!!!");
                    Console.ResetColor();
                    return;
                }                
            }

            Console.WriteLine();
            Console.WriteLine(new string('-', 50));

            Console.Write("Player 2, enter your 3 numbers: ");
            int[] pl2nums = Console.ReadLine().Split().Select(int.Parse).ToArray();
            if (pl2nums.Length != 3)
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("You have to enter 3 numbers only!!!");
                Console.WriteLine("Try again!");
                Console.ResetColor();
                Console.Write("Do you want to reset your numbers ->  ");
                string answer = Console.ReadLine().ToLower();
                if (answer == "yes")
                {
                    Console.Write("Player 2, enter your 3 numbers ->  ");
                    pl2nums = Console.ReadLine().Split().Select(int.Parse).ToArray();
                    if (pl2nums.Length != 3)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine("You automatically lose the game!!!");
                        Console.ResetColor();
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("Player 1 wins!!!");
                        Console.ResetColor();
                        return;
                    }
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine("Player 1 wins!!!");
                    Console.ResetColor();
                    return;
                }
            }

            bool isWinner1 = true;
            bool isWinner2 = true;

            if (pl1nums[0] + pl1nums[1] == pl1nums[2] || pl1nums[0] + pl1nums[2] == pl1nums[1] || pl1nums[1] + pl1nums[2] == pl1nums[0])
            {
                isWinner1 = false;
            }
            if (pl2nums[0] + pl2nums[1] == pl2nums[2] || pl2nums[0] + pl2nums[2] == pl2nums[1] || pl2nums[1] + pl2nums[2] == pl2nums[0])
            {
                isWinner2 = false;
            }

            Console.WriteLine();
            Console.WriteLine(new string('*', 50));

            if(isWinner1 == true && isWinner2 == false)
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("Player 1 wins!!!");
                Console.ResetColor();
            }
            else if(isWinner1 == false && isWinner2 == true)
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("Player 2 wins!!!");
                Console.ResetColor();
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("Tie!");
                Console.ResetColor();
            }

        }
    }
}
