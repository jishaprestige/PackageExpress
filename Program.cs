using System;
using System.Globalization;

namespace PackageExpress
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Display the required welcome message as the first line.
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // 2. Ask for the package weight.
            decimal weight;
            Console.WriteLine("Please enter the package weight:");
            if (!decimal.TryParse(Console.ReadLine(), out weight) || weight <= 0)
            {
                Console.WriteLine("Please enter a valid package weight greater than zero.");
                return;
            }

            // 3. Stop if the package weight is greater than 50.
            if (weight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return;
            }

            // 4. Ask for the package width.
            decimal width;
            Console.WriteLine("Please enter the package width:");
            if (!decimal.TryParse(Console.ReadLine(), out width) || width <= 0)
            {
                Console.WriteLine("Please enter a valid package width greater than zero.");
                return;
            }

            // 5. Ask for the package height.
            decimal height;
            Console.WriteLine("Please enter the package height:");
            if (!decimal.TryParse(Console.ReadLine(), out height) || height <= 0)
            {
                Console.WriteLine("Please enter a valid package height greater than zero.");
                return;
            }

            // 6. Ask for the package length.
            decimal length;
            Console.WriteLine("Please enter the package length:");
            if (!decimal.TryParse(Console.ReadLine(), out length) || length <= 0)
            {
                Console.WriteLine("Please enter a valid package length greater than zero.");
                return;
            }

            // 7. Stop if the sum of the three dimensions is greater than 50.
            if (width + height + length > 50)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return;
            }

            // 8–9. Multiply the dimensions together, multiply by weight,
            // and divide by 100 to calculate the shipping quote.
            decimal quote = (height * width * length * weight) / 100;

            // 10. Display the quote with a dollar sign and two decimal places.
            Console.WriteLine(
                "Your estimated total for shipping this package is: $" +
                quote.ToString("0.00", CultureInfo.InvariantCulture)
            );

            // Display the closing message shown in the assignment example.
            Console.WriteLine("Thank you!");
        }
    }
}