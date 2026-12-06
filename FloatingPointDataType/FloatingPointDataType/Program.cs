namespace FloatingPointDataType
{
    /// <summary>
    /// Demonstrates the use of floating-point data types in C#.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            int score = 1360;
            int totalSecondsPlayed = 10000;

            float pointsPerSecond = (float)score / totalSecondsPlayed;  

           Console.WriteLine("Points per Second:" + pointsPerSecond);
        }
    }
}
