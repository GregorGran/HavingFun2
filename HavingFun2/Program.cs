using System;

namespace HavingFun2
{
    class Program
    {
        static void Main(string[] args) 
        {
            string[] quotes =
        {
            "nigdy się nie poddawaj.",
            "małe kroki prowadzą do wielkich rzeczy.",
            "rób dziś to, czego innym się nie chce.",
            "rób TryHackMe 10 godzin dziennie i będzie fajnie",
            "dobrze ci idzie",
            "jestem z ciebie dumny...",
            "konsekwencja jest ważniejsza niż motywacja.",
            "każdy dzień to nowa szansa."
        };
            Random rand = new Random();
            int index = rand.Next(quotes.Length);
            Console.WriteLine($"Pamiętaj, {quotes[index]}");
        }
    }
}