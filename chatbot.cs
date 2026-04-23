using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Media;

namespace CyberBot
{
    class Bot
    {
        // class variables
        private string username;
        private ScreenDisplay display;
        private ResponseHandler responses;

        // constructor - runs when bot is created
        public Bot()
        {
            display = new ScreenDisplay();
            responses = new ResponseHandler();
        }

        // main method that runs everything
        public void Start()
        {

            //shows the ascii logo
            display.ShowLogo();

            //gets user name and validates it
            GetUserName();

            //shows welcome message
            display.WelcomeMessage(username);

            // starts talking loop
            ConversationLoop();
        }//Code was guided by artificial intelligence

        // gets name from user and checks it's not empty
        private void GetUserName()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Yow mfana, whats your name?: ");
            Console.ResetColor();//Code was guided by artificial intelligence

            string input = Console.ReadLine();

            // keep asking until they give something
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Aweh bru? You didnt enter nothing. Try again mfana.");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Yow mfana, whats your name?: ");
                Console.ResetColor();
                input = Console.ReadLine();
            }

            // making first letter capital because it looks better
            if (char.IsLower(input[0]))
            {
                input = char.ToUpper(input[0]) + input.Substring(1);
            }

            username = input;
        }

        // main loop where user types and the bot responds
        private void ConversationLoop()
        {
            bool keepGoing = true;

            while (keepGoing)
            {
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write($"\n{username} says: ");
                Console.ResetColor();

                string userMessage = Console.ReadLine();

                // check if they pressed enter
                if (string.IsNullOrWhiteSpace(userMessage))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Mfana Bot: Yoh bru I didnt get that. Can you say something?");
                    Console.ResetColor();
                    continue;
                }

                // get response from the response handler
                string botReply = responses.GetReply(userMessage.ToLower(), username);

                // check if they want to exit
                if (botReply.Contains("goodbye") || botReply.Contains("bye"))
                {
                    keepGoing = false;
                }

                // show the response with typing effect
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Mfana Bot: ");
                Console.ResetColor();
                TypeEffect(botReply, 30);

                // line divider
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("====================================================");
                Console.ResetColor();
            }
        }

        // makes text appear one letter at a time 
        private void TypeEffect(string message, int speed)
        {
            for (int i = 0; i < message.Length; i++)
            {
                Console.Write(message[i]);
                Thread.Sleep(speed);
            }
            Console.WriteLine();
        }
    }
}

