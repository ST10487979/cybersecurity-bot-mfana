using System;
using System.Collections.Generic;

namespace CyberBot
{
    class ResponseHandler
    {
        // dictionary to store keywords and their responses
        private Dictionary<string, string> responses;

        // constructor - loads all responses when object is created
        public ResponseHandler()
        {
            responses = new Dictionary<string, string>();
            LoadAllResponses();
        }

        // putting all the responses in the dictionary
        private void LoadAllResponses()
        {
            // general greetings
            responses.Add("hello", "Yow mfana! How can I help you with cyber security today?");
            responses.Add("hi", "Howsit mfana! Ready to learn about staying safe online?");
            responses.Add("hey", "Aweh mfana! Ask me about passwords or phishing or something.");
            responses.Add("yoh", "Yohhh! Whats good mfana? You need some security advice?");

            //type questions
            responses.Add("how are you", "Im lekker mfana! Just a bot trying to help South African mfanas stay safe online.");
            responses.Add("Who are you", "Im am Mfana Bot, your South African cyber security bru. Created by a local student to help you and many South Africa with cyber security.");

            //purpose
            responses.Add("purpose", "My job is to teach mfanas about cyber security. Especially here in SA because scams are getting really bad lately bru.");
            responses.Add("what do you do", "I answer questions about staying safe online. Ask me about passwords, phishing, safe browsing etc.");

            //questions can i ask
            responses.Add("what can i ask", "You can ask me things like:\n- How to make a strong password?\n- What is phishing?\n- How to know if a link is safe?\n- What is malware?\nJust type whatever mfana.");

            // password stuff
            responses.Add("password", "For strong passwords bru:\n- Use at least 12 characters\n- Mix uppercase and lowercase letters\n- Add numbers and symbols like !@#$\n- Dont use the same password everywhere\n- Use a password manager if you can");
            responses.Add("strong password", "A good password should be long and random mfana. Like 'Springbok!Rugby$2024' or something you can remember but others cant guess.");

            // phishing 
            responses.Add("phish", "Phishing is when scammers try to trick you into giving them your info mfana. In SA we see lots of fake 'SASSA' or 'bank' emails. Always check the senders email address and dont click weird links bru.");
            responses.Add("phishing", "Phishing emails often say things like 'Your account will be closed!' to make you panic. Dont fall for it mfana. Check the URL before clicking anything.");
            responses.Add("scam", "Scammers are getting really good at fake emails and WhatsApp messages. If something seems too good to be true or makes you worried, its probably a scam mfana. I've seen lots of Capitec and FNB scams lately bru.");

            // safe browsing
            responses.Add("brows", "Safe browsing tips mfana:\n- Look for the padlock icon in the address bar\n- Make sure the website starts with https://\n- Dont click popup ads\n- Keep your browser updated");
            responses.Add("link", "Before clicking a link, hover your mouse over it to see where it really goes bru. If it looks weird, dont click it mfana.");
            responses.Add("suspicious", "Suspicious links often have spelling mistakes or weird domain names mfana. Like standardbankk.co.za instead of standardbank.co.za. Always double check bru!");

            // malware and viruses
            responses.Add("malware", "Malware is bad software that can mess up your computer mfana. Use antivirus software and dont download stuff from sketchy websites bru.");
            responses.Add("virus", "Viruses can steal your files or break your computer mfana. Keep your antivirus updated and scan downloads before opening them.");

            // two factor auth
            responses.Add("2fa", "2FA or Two Factor Authentication adds an extra step when you log in mfana. Even if someone gets your password, they still need a code from your phone. Its really good to use bru.");
            responses.Add("two factor", "Definitely turn on 2FA for your email, banking, and social media accounts mfana. Its one of the best ways to protect yourself.");

            // public wifi
            responses.Add("public wifi", "Public wifi is risky mfana because hackers can see what youre doing. Avoid logging into bank accounts or email on coffee shop wifi or at the mall. Use a VPN if you can bru.");
            responses.Add("wifi", "Free wifi is tempting but not always safe mfana. If you have to use it, try to stick to websites that are encrypted (https).");

            // updates
            responses.Add("update", "Software updates fix security problems mfana. I know theyre annoying but you should install them when they come out. Seriously bru.");

            // thank you
            responses.Add("thank", "Youre welcome mfana! Happy to help. Stay safe out there and keep learning bru!");

            // exit commands
            responses.Add("bye", "Goodbye mfana! Remember to use strong passwords and be careful with emails! Hlokomela mfana! (thats 'stay safe' in Sesotho)");
            responses.Add("goodbye", "Bye mfana! Keep learning about cyber security - its important these days! Sharp sharp!");
            responses.Add("exit", "Exiting now mfana. Dont forget to update your software and use 2FA!");
            responses.Add("quit", "Okay quitting mfana. Be careful online bru!");
        }//Code was guided by artificial intelligence

        // gets response based on user 
        public string GetReply(string input, string name)
        {
            // check for name in input (personalization)
            if (input.Contains("my name is"))
            {
                return $"Yoh nice to meet you mfana! Ill call you {name} from now on. What do you want to know about cyber security bru?";
            }//Code was guided by artificial intelligence

            // loop through all keywords to find a match
            foreach (string keyword in responses.Keys)
            {
                if (input.Contains(keyword))
                {
                    string reply = responses[keyword];

                    // adding name to some responses
                    if (reply.Contains("goodbye") || reply.Contains("Bye") || reply.Contains("Goodbye"))
                    {
                        reply = reply.Replace("Goodbye", $"Goodbye {name}");
                        reply = reply.Replace("goodbye", $"goodbye {name}");
                        reply = reply.Replace("Bye", $"Bye {name}");
                    }//Code was guided by artificial intelligence

                    if (reply.Contains("Youre welcome"))
                    {
                        reply = reply.Replace("Youre welcome", $"Youre welcome {name}");
                    }//Code was guided by artificial intelligence

                    return reply;
                }
            }

            // if nothing matches, give default response
            return "Yoh I didnt really understand that mfana. ask me about passwords, phishing, or safe browsing? Those are my specialties bru!";//Code was guided by artificial intelligence
        }
    }
}
