using System;

namespace ShippingQuote
{
    class Program
    {
        static void Main()
        {
            int maxWeight = 50;
            int dimensionLimit = 50;

            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");
            Console.WriteLine("Please enter the package weight:");
            int packageWeight = Convert.ToInt32(Console.ReadLine());

            if (packageWeight > maxWeight)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return;
            }
            Console.WriteLine("Package weight is acceptable.");

            Console.WriteLine("Please enter the package width:");
            int packageWidth = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please enter the package height:");
            int packageHeight = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please enter the package length:");
            int packageLength = Convert.ToInt32(Console.ReadLine());

            if (packageWidth + packageHeight + packageLength > dimensionLimit)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return;
            }
            Console.WriteLine("Package dimensions are acceptable.");

            // Calculate shipping cost
            decimal shippingQuote = (packageWeight * packageWidth * packageHeight * packageLength) / 100m;

            Console.WriteLine($"Your estimated total for shipping this package is: ${shippingQuote}\nThank you!");
            Console.ReadLine();
        }
    }
}