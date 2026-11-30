using System;

namespace WhiteBoxTestingDemo
{
    public class Classifier
    {
        public static string Classify(int a, int b)
        {
            if (a < 0 && b < 0)
                return "error";

            if (a > b)
                return "a";
            else if (a < b)
                return "b";

            return "equal";
        }

        public static void Main(string[] args)
        {
            Console.WriteLine(Classify(5, 2));
        }
    }
}
