using System.Text.RegularExpressions;

namespace ChallengeApp.src
{
    internal class CarPlate
    {
        public static void Validate(string content)
        {
            var pattern = "([a-zA-Z]{3})(-)?([0-9]{4})";
            var result = new Regex(pattern).IsMatch(content);
            Console.WriteLine(result);
        }
    }
}
