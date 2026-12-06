namespace IntegerDataTypes
{
    internal class Program
    {
        /// <summary>
        /// Integer Data Types
        /// </summary>
        /// <param name="args">command-line arguments</param>
        static void Main(string[] args)
        {
            //calculate minutes and seconds played

            //print minutes and seconds played
            const int SecondsInMinute = 60;

            int totalSecondsPlayed = 100;

            int minutesPlayed = totalSecondsPlayed / SecondsInMinute;
            int secondsPlayed = totalSecondsPlayed % SecondsInMinute;

            Console.WriteLine("Minutes played: " + minutesPlayed);
            Console.WriteLine("Seconds played: " + secondsPlayed);

            Console.WriteLine("Enter Altitude 1");
            int a1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Altitude 2");
            int a2 = int.Parse(Console.ReadLine());

            int diff = a1>a2?a1-a2:a2-a1;
            Console.WriteLine("Difference in altitude: " + diff);
        }
    }
}
