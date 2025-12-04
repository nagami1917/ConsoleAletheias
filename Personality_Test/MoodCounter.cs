using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static Personality_Test.Personality;

namespace Personality_Test
{

   public class MoodCounter
    {
       public static Personality.PersonalityType UserPersonality { get; set; }
        public static int DepressedCount = 0;
        public static int SadCount = 0;
        public static int NeutralCount = 0;
        public static int HappyCount = 0;
        public static int veryHappyCount = 0;
        
        public static List<string> Notes = new List<string>();
        public void DailyMoodEntry()
        {
            Console.WriteLine("=== Mood Entry ===");
            Console.WriteLine("1 = Depressed");
            Console.WriteLine("2 = Sad");
            Console.WriteLine("3 = Neutral");
            Console.WriteLine("4 = Happy");
            Console.WriteLine("5 = Amazing");
            Console.Write("Select mood today: ");

            string moodChoice = Console.ReadLine();
            Console.Write("Write a note about your mood: ");
            string note = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(note))
            {
                MoodCounter.Notes.Add(note);
            }

            switch (moodChoice)
            {
                case "1": MoodCounter.DepressedCount++; break;
                case "2": MoodCounter.SadCount++; break;
                case "3": MoodCounter.NeutralCount++; break;
                case "4": MoodCounter.HappyCount++; break;
                case "5": MoodCounter.veryHappyCount++; break;
                default: Console.WriteLine("Invalid mood selected."); break;
            }

            Console.WriteLine("Mood recorded!\n");
            new Homepage(UserPersonality).HomePage();

        }

        public void ShowMoodSummary()
        {
            int max = new[] {
                MoodCounter.DepressedCount,
                MoodCounter.SadCount,
                MoodCounter.NeutralCount,
                MoodCounter.HappyCount,
                MoodCounter.veryHappyCount
            }.Max();

            Personality.EmotionState topMood;

            if (max == MoodCounter.DepressedCount) topMood = Personality.EmotionState.Depressed;
            else if (max == MoodCounter.SadCount) topMood = Personality.EmotionState.Sad;
            else if (max == MoodCounter.NeutralCount) topMood = Personality.EmotionState.Neutral;
            else if (max == MoodCounter.HappyCount) topMood = Personality.EmotionState.Happy;
            else topMood = Personality.EmotionState.Amazing;
            // Print support message
            string message = Personality.SupportMessages[MoodCounter.UserPersonality][topMood];
            Console.WriteLine("\n=== Mood Summary ===");
            Console.WriteLine($"Dominant Mood: {topMood}");
            Console.WriteLine($"Support Message: {message}\n");
            new Homepage(UserPersonality).HomePage();
        }


        public void viewNotes()
        {
            Console.WriteLine(" n=== Your Notes ===");
            if (Notes.Count == 0)
            {
                Console.WriteLine("No Notes Found.");

            }
            else
            {
                for (int i = 0; i < Notes.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Notes[i]}");
                }
            }
            Console.WriteLine("Press anyKey to go back");
            Console.ReadKey();
           
        }
    }
}
