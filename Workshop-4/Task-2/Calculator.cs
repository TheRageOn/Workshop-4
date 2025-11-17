using System;

namespace CalculatorApp
{
    // Step 1: Create Calculator class
    public class Calculator
    {
        // Void method to print welcome message
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method to add two numbers
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method to multiply two numbers (num2 optional, default = 1)
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
