using System;

namespace Method
{
    class Program
    {
        static void Main(string[] args)
        {
            //Method ===> Performs a section of code, whenever its called 'Invoked'
            //           benefit ==> Alows us reuse code w/o writing it multiple times

            //Without Method
            Console.WriteLine("I Don't have a method for showing this 3x");
            Console.WriteLine("I Don't have a method for showing this 3x");
            Console.WriteLine("I Don't have a method for showing this 3x");

            Console.WriteLine("I Don't have a method for showing this 3x");
            Console.WriteLine("I Don't have a method for showing this 3x");
            Console.WriteLine("I Don't have a method for showing this 3x");

            Console.WriteLine("I Don't have a method for showing this 3x");
            Console.WriteLine("I Don't have a method for showing this 3x");
            Console.WriteLine("I Don't have a method for showing this 3x");

            //With Method
            //Calling the Method

            singTheCode();
            singTheCode();
            singTheCode();



            Console.ReadKey();
        }

        static void singTheCode()
        {

            Console.WriteLine("I have a method for showing this 3x");
            Console.WriteLine("I have a method for showing this 3x");
            Console.WriteLine("I have a method for showing this 3x");

        }
    }
}