namespace ChallengeApp.src
{
    internal class GetName
    {
        public static void SayHello()
        {
            Console.Write("Informe seu nome: ");
            var firstname = Read();
            Console.Write("Informe seu sobrenome: ");
            var lastname = Read();

            Console.WriteLine($"{firstname} {lastname}");
        }

        static string Read()
        {
            var input = Console.ReadLine();

            return input ?? "";
        }
    }
}
