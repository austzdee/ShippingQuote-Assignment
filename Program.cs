using System;

namespace ShippingQuote{
    class Program{
        static void Main(){
            int maxWeight = 50;
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");
            Console.WriteLine("Please enter the package weight:");
            int Packageweight = Convert.ToInt32(Console.ReadLine());

            // Check if the package weight exceeds the maximum limit, using tarnary operator

            string weightCheck = (Packageweight > maxWeight) ? "Package too heavy to be shipped via Package Express. Have a good day." : "Package weight is acceptable.";

            // if Packageweight > maxWeight terminate the program 
            if (Packageweight > maxWeight)
            {
                Console.WriteLine(weightCheck);
                return;
            }



            Console.WriteLine(weightCheck);

            // Package dimensions input

            Console.WriteLine("Please enter the package width:");
            int Packagewidth = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please enter the package height:");
            int Packageheight = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please enter the package length:");
            int Packagelength = Convert.ToInt32(Console.ReadLine());

            int dimension = 50;

            string dimensionCheck = (Packagewidth + Packageheight + Packagelength > dimension) ? "Package too big to be shipped via Package Express." : "Package dimensions are acceptable.";
            Console.WriteLine(dimensionCheck);

            // if the sum of dimensionCheck exceeds the dimension limit, terminate the program
            if (Packagewidth + Packageheight + Packagelength > dimension)
            {
                return;
            }


            // Calculate the shipping quote if both checks are passed by multiplying weight by dimensions and dividing by 100

            int shippingQuote = (Packageweight * Packagewidth * Packageheight * Packagelength) / 100;

            

            Console.WriteLine("Your estimated total for shipping this package is: $" + shippingQuote + "\nThank you!");

            

            Console.ReadLine();







        }
    }
}