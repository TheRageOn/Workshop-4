using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating two Student objects
        Student s1 = new Student();
        Student s2 = new Student();

        // Assigning instance field values for first object
        s1.name = "Rijan";
        s1.age = 20;
        s1.address = "Biratnagar";

        // Assigning instance field values for second object
        s2.name = "Ram";
        s2.age = 21;
        s2.address = "Kathmandu";

        // Displaying field values of both objects
        Console.WriteLine("---- Student 1 ----");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        Console.WriteLine("\n---- Student 2 ----");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        // Printing static field
        Console.WriteLine("\nSchool Name (Static Field): " + Student.schoolName);
    }
}
