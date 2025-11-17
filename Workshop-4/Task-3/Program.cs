namespace DemoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create object of ParameterDemo
            ParameterDemo demo = new ParameterDemo();

            // --- Using ref ---
            int myNumber = 20;
            Console.WriteLine("Before Increase: " + myNumber);
            demo.Increase(ref myNumber); // Pass by reference
            Console.WriteLine("After Increase: " + myNumber);

            // --- Using out ---
            demo.GetFullName(out string fullName); // Assign full name
            Console.WriteLine("Full Name: " + fullName);

            // --- Using params ---
            int sum = demo.SumAll(5, 10, 15, 20);
            Console.WriteLine("Sum of all numbers: " + sum);

            Console.ReadLine(); // Keep console open
        }
    }
}
