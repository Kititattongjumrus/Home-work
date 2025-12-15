using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("what you score on the exam? (0-100) or type 'exit' to quit");
                    string scoreinput = Console.ReadLine();
                    if (string.Equals(scoreinput, "exit", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Exiting the program. Goodbye");
                        return;
                    }

                    int score = Convert.ToInt32(scoreinput);
                    int คะแนน = 100 - score;
                    /*
                     * A -> 100-80
                     * B+ -> 79-75
                     * B- -> 74-70
                     * C+ -> 69-65
                     * C -> 64-60
                     * D+ -> 59-55
                     * D -> 54-50
                     * F -> 49-0
                     */
                    if (score >= 80 && score <= 100)
                    {
                        Console.WriteLine("you got a");
                    }
                    else if (score >= 75 && score <= 79)
                    {
                        Console.WriteLine("you got b+");
                    }
                    else if (score >= 70 && score <= 74)
                    {
                        Console.WriteLine("you got b-");
                    }
                    else if (score >= 65 && score <= 69)
                    {
                        Console.WriteLine("you got c+");
                    }
                    else if (score >= 60 && score <= 64)
                    {
                        Console.WriteLine("you got c");
                    }
                    else if (score >= 55 && score <= 59)
                    {
                        Console.WriteLine("you got d+");
                    }
                    else if (score >= 50 && score <= 54)
                    {
                        Console.WriteLine("you got d");
                    }
                    else if (score >= 0 && score <= 49)
                    {
                        Console.WriteLine("you got f");
                    }

                    Console.WriteLine();
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 0 and 100 or type 'exit' to quit.");
                }
            }
        }
    }
}