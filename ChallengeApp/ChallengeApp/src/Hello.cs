namespace ChallengeApp.src
{
    internal class Hello
    {
        public static void SayHello()
        {
            Console.Write("Qual seu nome? ");
            var firstname = Read();

            Console.WriteLine($"Hi, {firstname}! Welcome to my app.");
        }

        static string Read()
        {
            var input = Console.ReadLine();

            return input ?? "";
        }
    }
}
