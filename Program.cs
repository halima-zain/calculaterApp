using System.Numerics;

class CalculaterGame
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the calclater game!");
        bool continueCalculation = true;
        while (continueCalculation == true)
        {
            try
            {
                Console.WriteLine("Choose an operation");
                Console.WriteLine("1. Addition (+)");
                Console.WriteLine("2. Subtraction (-)");
                Console.WriteLine("3.Multiplication (*)");
                Console.WriteLine("4. Division (/)");
                Console.WriteLine("5. custom (square and addition)");
                Console.Write("Choose an operator (1-5)");
                int choice = int.Parse(Console.ReadLine());

                Console.WriteLine("Choose your first number ");
                double number1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Choose your second number ");
                double number2 = double.Parse(Console.ReadLine());
                double result = 0;
                switch (choice)
                {
                    case 1:
                        result = number1 + number2;
                        Console.WriteLine($"The result: {number1} + {number2} = {result}");
                        break;

                    case 2:
                        result = number1 - number2;
                        Console.WriteLine($"The result is: {number1} - {number2} = {result}");
                        break;

                    case 3:
                        result = number1 * number2;
                        Console.WriteLine($"The result is: {number1} * {number2} = {result}");
                        break;

                    case 4:
                        if (number2 == 0)
                        {
                            Console.WriteLine("Invalid input, division by zero is not allowed. try again");
                        }
                        else
                        {
                            result = number1 / number2;
                            Console.WriteLine($"The result is: {number1} / {number2} = {result}");
                        }
                        break;

                    case 5:
                        result = Math.Pow(number1,2) + number2;
                        Console.WriteLine($"The result is: {number1 }^2 + {number2} = {result}");
                        break;

                    default:
                        Console.WriteLine("Your choice is invalid. enter a number 1-4");
                        break;
                }

                Console.WriteLine("Do you want to continue? (y/n)");
                string response = Console.ReadLine()?.ToLower();
                if (response != "y")
                {
                    Console.WriteLine("okay, thank you for playing!");
                    continueCalculation = false;
                }
            }
            catch
            {
                Console.WriteLine("invalid input. please enter numeric values");
            }
        }
    }


}
