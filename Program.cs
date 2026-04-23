using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberBot
{
    class Program
    {
        static void Main(string[] args)
        {
            // setting up console window
            Console.Title = "Mfana Security Bot";
            Console.WindowWidth = 120;
            Console.WindowHeight = 45;
            //Code was guided by artificial intelligence 

            // making a new bot object
            Bot myBot = new Bot();
            myBot.Start();
        }
    }
}
