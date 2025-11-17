using System;

namespace DemoApp
{
    public class ParameterDemo
    {
        // Method to increase the number by 10 using ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method to assign full name using out
        public void GetFullName(out string fullname)
        {
            fullname = "Rijan Karki"; // Replace with your full name
        }

        // Method to sum all numbers using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
