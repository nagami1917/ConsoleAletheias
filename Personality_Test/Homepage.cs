using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personality_Test
{
  
    public class Homepage
    {
        private MoodCounter moodCounter;
        public Homepage(Personality.PersonalityType UserType)
        {
           

        }
        void Gotest()
        {
           Personality personality = new Personality();
            personality.Persontest();
        }
        public void HomePage()
        {
           
            Console.WriteLine("=== Home Page ===");
            Console.WriteLine("[1] Daily Mood Entry");
            Console.WriteLine("[2] Notes History");
            Console.WriteLine("[3] Mood Summary");
            Console.WriteLine("[4] Log Out");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                   new MoodCounter().DailyMoodEntry();
                    break;
                case "2":
                  new MoodCounter().viewNotes();
                    break;
                case "3":
                   new MoodCounter().ShowMoodSummary();
                    break;
                case "4":
                    Console.WriteLine("Logging out...");
                   new Login().LogIn();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Returning to Home Page.");
                    HomePage();
                    break;
            }
        }

    }
}
