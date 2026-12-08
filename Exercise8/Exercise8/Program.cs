using System;
using System.Security.Cryptography;

namespace Exercise8
{
    /// <summary>
    /// Exercise 8 solution
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Demonstrates rolling and using two dice
        /// </summary>
        /// <param name="args">command-line arguments</param>
        static void Main(string[] args)
        {
            // initialize random number generator
            RandomNumberGenerator.Initialize();
            Die die1 = new Die();
                
            Die die2 = new Die();

            die1.Roll();
            die2.Roll();

            Console.WriteLine("sum " + (die1.TopSide + die2.TopSide));   
            


            // create two dice

            // tell the dice to roll themselves

            // print the top sides and the sum of the dice
        }
    }
}
