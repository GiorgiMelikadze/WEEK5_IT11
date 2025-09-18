using System.Transactions;

namespace WEEK5_IT11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Exercise 1:

            //double numberToDivide;

            //Console.WriteLine("Enter a number");
            //string inputNumber = Console.ReadLine();

            //double.TryParse(inputNumber, out numberToDivide);

            //if (numberToDivide % 5 == 0)
            //{
            //    Console.WriteLine("YES!");
            //}
            //else
            //{
            //    Console.WriteLine("NO!");
            //}

            //Console.ReadKey();


            //// Exercise 2:

            //double firstNumber;
            //double secondNumber;
            //char operation;
            //double result;
            //string errorMessage;

            //Console.WriteLine("Enter your first number");
            //double.TryParse(Console.ReadLine(), out firstNumber);

            //Console.WriteLine("Enter your second number");
            //double.TryParse(Console.ReadLine(), out secondNumber);

            //Console.WriteLine("Pick an operation - type in one of the operators: +, -, *, /.");
            //char.TryParse(Console.ReadLine(), out operation);

            //if (operation == '+')
            //{
            //    result = firstNumber + secondNumber;
            //    Console.WriteLine(result);
            //}
            //else if (operation == '-')
            //{
            //    if (firstNumber > secondNumber)
            //    {
            //        result = firstNumber - secondNumber;
            //        Console.WriteLine(result);
            //    }
            //    else
            //    {
            //        result = secondNumber - firstNumber;
            //        Console.WriteLine(result);
            //    }
            //}
            //else if (operation == '*')
            //{
            //    result = firstNumber * secondNumber;
            //    Console.WriteLine(result);
            //}
            //else if (operation == '/')
            //{
            //    if (secondNumber != 0)
            //    {
            //        result = firstNumber / secondNumber;
            //        Console.WriteLine(result);
            //    }
            //    else
            //    {
            //        errorMessage = "Not allowed to divide by zero!";
            //        Console.WriteLine(errorMessage);
            //    } 
            //}
            //else
            //{
            //    errorMessage = "Incorrect input! Pick the right operator: +, -, *, /.";
            //    Console.WriteLine(errorMessage);
            //}

            //Console.ReadKey();


            //// Exercise 3:

            //double x = 5;
            //double y = 12;

            //Console.WriteLine("Enter the 'x' value");
            //double.TryParse(Console.ReadLine(), out x);
            //Console.WriteLine($"x = {x}");

            //Console.WriteLine("Enter the 'y' value");
            //double.TryParse(Console.ReadLine(), out y);
            //Console.WriteLine($"x = {y}");

            //Console.WriteLine("______________________________________");
            //Console.WriteLine("Now we swap the values of 'x' and 'y':");

            //x = y - x;
            //y = y - x;
            //x = y + x;

            //Console.WriteLine($"x = {x}; y = {y}");

            //Console.ReadKey();


            //// Exercise 4:

            //double inputNumber;
            //double.TryParse(Console.ReadLine(), out inputNumber);

            //for (int i = 1; i < 10; i++)
            //{
            //    Console.WriteLine($"{inputNumber} * {i} = {inputNumber * i}");
            //}

            //Console.ReadKey();


            // Exercise 5:

            //double inputNumber;
            //double.TryParse(Console.ReadLine(), out inputNumber);

            //for (int i = 1; i < inputNumber; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i * i);                    
            //    }
            //}

            //Console.ReadKey();
        }
    }
}
