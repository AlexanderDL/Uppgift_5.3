using System;

namespace Uppgift_5._3
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] frågor =
            {
                "Vad heter Sveriges huvudstad?",
                "Hur många ben har en spindel?",
                "Vilken planet bor vi på?",
                "Vad heter Sveriges kung?"
            };

            string[] svar =
            {
                "Stockholm",
                "8",
                "Jorden",
                "Carl Gustaf"
            };

            Console.WriteLine("Välj en fråga mellan 1 och 4:");
            int val = int.Parse(Console.ReadLine());

            Console.WriteLine(frågor[val - 1]);

            string användarSvar = Console.ReadLine();

            if (användarSvar.ToLower() == svar[val - 1].ToLower())
            {
                Console.WriteLine("Rätt svar!");
            }
            else
            {
                Console.WriteLine("Fel svar!");
            }
        }
    }
}