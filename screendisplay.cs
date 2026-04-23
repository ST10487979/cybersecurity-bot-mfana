using System;
using System.Threading;

namespace CyberBot
{
    class ScreenDisplay
    {
        // shows the ascii art logo (took me ages to make this lol)
        public void ShowLogo()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string logo = @"
     ╔═══════════════════════════════════╗
     ║ MFANA SECURITY BOT                ║
     ║ keeping south african mfanas safe ║
     ╚═══════════════════════════════════╝

     ███    ███  ███████  █████   ███    ██   █████
     ████  ████ ██      ██   ██  ████   ██  ██   ██
     ██ ████ ██ █████   ███████  ██ ██  ██  ███████
     ██  ██  ██ ██      ██   ██  ██  ██ ██  ██   ██
     ██      ██ ██      ██   ██  ██   ████  ██   ██
        
         
     ██████   ██████  ████████
     ██   ██ ██    ██    ██
     ██████  ██    ██    ██  
     ██   ██ ██    ██    ██   
     ██████   ██████     ██  
         
    [ YAZZ MFO - STAY SAFE ONLINE MFANA ]
";
            Console.WriteLine(logo);
            Console.ResetColor();
            Thread.Sleep(1500);
            //Code was guided by artificial intelligence
        }

        // welcome message after user gives name
        public void WelcomeMessage(string name)
        {
            Console.Clear(); // clearing the screen to start fresh
            ShowLogo(); // show logo again

            Console.ForegroundColor = ConsoleColor.Cyan;//Code was guided by artificial intelligence
            Console.WriteLine($" YO {name.ToUpper()} WELCOME TO MFANA BOT");
            Console.ResetColor();

            SlowText("Yohhh! Im Mfana Bot, your South African cyber security bru.", 40);
            SlowText("Im here to help you stay safe online, sharp sharp mfana.", 40);
            Console.WriteLine();
            SlowText("Things you can ask me:", 40);
            Console.ForegroundColor = ConsoleColor.Cyan;//Code was guided by artificial intelligence
            Console.WriteLine(":Passwords");
            Console.WriteLine(":Phishing scams (dont get caught slippin)");
            Console.WriteLine(":Safe browsing (keep it 100)");
            Console.WriteLine(":Malware and viruses");
            Console.ResetColor();
            Console.WriteLine();
            SlowText("Just type your question and ill help you out.", 40);
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("==========================================================");
            Console.ResetColor();
        }

        // makes text appear slowly
        private void SlowText(string message, int delay)
        {
            foreach (char letter in message)
            {
                Console.Write(letter);
                Thread.Sleep(delay);//Code was guided by artificial intelligence
            }
            Console.WriteLine();
        }
    }
}