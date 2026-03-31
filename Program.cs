using System;

namespace CyberBot
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Set console title
                try { Console.Title = "CyberAware Bot - Cybersecurity Awareness"; } catch { }

                Chatbot bot = new Chatbot();

                // 1. Voice Greeting
                Console.WriteLine("(System: Playing voice greeting...)\n");
                try
                {
                    using (var player = new System.Media.SoundPlayer("greeting.wav"))
                    {
                        player.PlaySync();
                    }
                }
                catch
                {
                    Console.WriteLine("(Note: greeting.wav not found - using text placeholder)\n");
                }

                // 2. Display ASCII Logo
                bot.DisplayLogo();

                // 3. Greet user
                bot.Greet();

                // 4. Start conversation
                bot.StartConversation();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}