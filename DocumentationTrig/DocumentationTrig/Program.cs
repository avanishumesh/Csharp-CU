namespace DocumentationTrig
{
    internal class Program
    {
        /// <summary>
        /// Documentation 
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            float cosine = MathF.Cos(45 * MathF.PI / 180);
            Console.WriteLine("Cosine of 45 degrees is: " + cosine);
        }
    }
}
