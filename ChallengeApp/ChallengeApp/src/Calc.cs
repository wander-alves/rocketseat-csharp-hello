using System.ComponentModel.DataAnnotations;

namespace ChallengeApp.src
{
    internal class Calc
    {
        public static void Sum(double a, double b)
        {
            var result = a + b;
            Write(result);
        }

        public static void Subtract(double a, double b)
        {
            var result = a - b;
            Write(result);
        }

        public static void Multiply(double a, double b)
        {
            var result = a * b;
            Write(result);
        }
        public static void Divide(double a, double b)
        {
            if(b == 0)
            {
                Write("O denominador deve ser diferente de zero.");
                return;
            }

            var result = a / b;
            Write(result);
        }

        public static void Medium(double[] values)
        {
            var length = values.Length;
            if(length == 0)
            {
                Console.Write("Invalid numbers list");
                return;
            }

            var sum = 0D;
            foreach(var value in values)
            {
                sum += value;
            }

            Console.WriteLine(sum / length);
        }

        static void Write(object content)
        {
            Console.WriteLine(content);
        }
    }
}
