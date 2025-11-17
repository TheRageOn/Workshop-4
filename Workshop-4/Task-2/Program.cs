namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an object of Calculator
            Calculator calc = new Calculator();

            // Call the PrintWelcome method
            calc.PrintWelcome();

            // Call Add method and print result
            int sum = calc.Add(5, 10);
            Console.WriteLine("Sum: " + sum);

            // Call Multiply method with both parameters
            int product1 = calc.Multiply(5, 3);
            Console.WriteLine("Product (5*3): " + product1);

            // Call Multiply method with only one parameter (num2 default = 1)
            int product2 = calc.Multiply(7);
            Console.WriteLine("Product (7*1): " + product2);

            Console.ReadLine(); // Keep console open
        }
    }
}
