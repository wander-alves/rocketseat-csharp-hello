namespace ChallengeApp.src
{
    internal class CustomDate
    {
        public static void Get()
        {
            var fulldate = DateTime.Now;
            var customDate = DateTime.Now.ToString("dd/MM/yyyy");
            var time = fulldate.ToString("hh:mm");
            var fullMonth = DateTime.Now.ToString("MMM");
            Console.WriteLine(fulldate);
            Console.WriteLine(customDate);
            Console.WriteLine(time);
            Console.WriteLine(fullMonth);
        }
    }
}
