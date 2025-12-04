using Microsoft.VisualBasic.FileIO;
using Personality_Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.Mime.MediaTypeNames;

namespace Personality_Test
{


    public class Personality
    {

        public enum PersonalityType
        {
            ExtrovertedAnalyst,
            ExtrovertedDiplomat,
            IntrovertedAnalyst,
            IntrovertedDiplomat
        }
        public enum EmotionState
        {
            Depressed,
            Sad,
            Neutral,
            Happy,
            Amazing
        }
        enum MBTIDimension
        {
            E, I,  // Extraversion / Introversion
            S, N,  // Sensing / Intuition
            T, F,  // Thinking / Feeling
            J, P   // Judging / Perceiving
        }
        public PersonalityType userPersonal;
        public  PersonalityType Persontest()
        {
            return userPersonal;
        }
        public static readonly Dictionary<PersonalityType, Dictionary<EmotionState, string>> SupportMessages
          = new Dictionary<PersonalityType, Dictionary<EmotionState, string>>
      {
            {
                PersonalityType.ExtrovertedAnalyst,
                new Dictionary<EmotionState, string>
                {
                    { EmotionState.Depressed, "Hey, I know things feel really heavy right now..." },
                    { EmotionState.Sad, "I can see you're not okay, and that's valid. I'm here if you need me..." },
                    { EmotionState.Neutral, "Just checking in if there's anything on your mind..." },
                    { EmotionState.Happy, "I love seeing you in a good mood! What are you excited about?" },
                    { EmotionState.Amazing, "You're on fire today! I'm proud of you." }
                }
            },
            {
                PersonalityType.ExtrovertedDiplomat,
                new Dictionary<EmotionState, string>
                {
                    { EmotionState.Depressed, "I’m so sorry you're feeling this way. You deserve care and support." },
                    { EmotionState.Sad, "I can tell your heart feels heavy today. I’m here to listen." },
                    { EmotionState.Neutral, "Hey, how’s your heart today?" },
                    { EmotionState.Happy, "It makes me happy to see you smiling!" },
                    { EmotionState.Amazing, "You're glowing today! I'm so happy for you." }
                }
            },
            {
                PersonalityType.IntrovertedAnalyst,
                new Dictionary<EmotionState, string>
                {
                    { EmotionState.Depressed, "I'm really sorry you're going through something this heavy..." },
                    { EmotionState.Sad, "I noticed you're down. No pressure to talk, I'm here." },
                    { EmotionState.Neutral, "Hope your day is steady. I'm here if you need me." },
                    { EmotionState.Happy, "Glad to hear you're feeling good today." },
                    { EmotionState.Amazing, "It's great seeing you in such a good place." }
                }
            },
            {
                PersonalityType.IntrovertedDiplomat,
                new Dictionary<EmotionState, string>
                {
                    { EmotionState.Depressed, "You don’t have to face this pain alone. I'm here softly and patiently." },
                    { EmotionState.Sad, "I can sense something is weighing on you. Take your time." },
                    { EmotionState.Neutral, "Just checking on your heart today." },
                    { EmotionState.Happy, "Your calm happiness is really nice to feel." },
                    { EmotionState.Amazing, "You seem so light today — it's beautiful to see." }
                }
            }
      };
        class Option
        {
            public MBTIDimension Dimension { get; set; } // Which side of the MBTI dimension this answer represents
            public string Text { get; set; }             // Answer text
        }
        public void PersonalityTests()
        {
            string answer;
            bool isvalidanswer = false;
            Dictionary<PersonalityType,int> personalityScores = new Dictionary<PersonalityType, int>
            {
                { PersonalityType.ExtrovertedAnalyst, 0 },
                { PersonalityType.ExtrovertedDiplomat, 0 },
                { PersonalityType.IntrovertedAnalyst, 0 },
                { PersonalityType.IntrovertedDiplomat, 0 }
            };
         var questions = new List<(string question, string[] options)>
        {
        ("[1]How do you respond when meeting new people?",
         new string[] { 
             "a) Lead the conversation",
             "b) Make others comfortable", 
             "c) Observe first",
             "d) Respond softly and thoughtfully" }),
        ("[2]when solving a problem, what’s your natural method??",
         new string[] {
             "a) Break it down logically and create a strategy.",
             "b) Understand how people feel about it and collaborate.",
             "c) Analyze quietly and focus on details and accuracy.",
             "d) Reflect on meanings, values, and intuition." }),
        ("[3]Where do you prefer to spend most of your time??",
         new string[] {
             "a) Busy, productive environments where things get done",
             "b) Social places where I can connect with others",
             "c)In organized, quiet spaces where I can think.",
             "d) In peaceful, creative spaces where I can reflect." }),
         ("[4]What influences your decisions most?",
         new string[] {
             "a) Effectiveness and long-term goals.",
             "b) Harmony and how it affects people.",
             "c) Logic, correctness, and proof.",
             "d) Personal values, feelings, and inner meaning." }),
         ("[5] What type of task energizes you the most?",
         new string[] {
             "a) Leading, planning, or initiating a challenge.",
             "b) Encouraging others or working in a team.",
             "c) Working alone with structure and clarity.",
             "d) Helping quietly or working creatively in your own flow." }),
         ("[6] How do you prefer to approach new challenges??",
         new string[] {
             "a)Create a plan and take charge immediately.",
             "b) Work with others and keep everyone motivated.",
             "c) Study quietly first, then move step-by-step.",
             "d) Reflect internally and approach at your own pace." }),
          ("[7] Which statement sounds most like you?",
          new string[] {
             "a)I enjoy leading and improving systems.",
             "b) I enjoy connecting with people and uplifting them.",
             "c) I enjoy analyzing how things work.",
             "d) I enjoy understanding people’s emotions and inner" }),
          ("[8]When you're overwhelmed, what helps you regain balance?",
          new string[] {
             "a) Focusing on goals and regaining control.",
             "b) Talking to someone and seeking emotional connection.",
             "c) Organizing tasks or thinking logically.",
             "d)  Retreating into quiet reflection or creativity." }),
         ("[9]What type of conversations do you prefer?",
         new string[] {
             "a) A Debates, ideas, and productivity topics.",
             "b)  Personal stories, shared energy, and lively discussions.",
             "c) Technical, logical, or informational topics.",
             "d)  Deep emotional or imaginative conversations." }),
         ("[10}Which environment fits you best?",
         new string[] {
             "a) Fast-paced, competitive, driven to achieve results.",
             "b) Friendly, collaborative, full of social energy.",
             "c)  Calm, structured, focused on precision and tasks.",
             "d) Peaceful, reflective, emotionally comfortable." })
         };
            while (!isvalidanswer)
            {
                foreach (var (question, option) in questions)
                {
                    Console.WriteLine(question);
                    foreach (var opt in option)
                    {
                        Console.WriteLine(opt);
                    }
                    Console.Write("Your answer (a, b, c, d): ");
                    answer = Console.ReadLine().ToLower();
                    switch (answer)
                    {
                        case "a":
                            userPersonal = PersonalityType.ExtrovertedAnalyst;
                           
                            isvalidanswer = true;
                            break;
                        case "b":
                            userPersonal = PersonalityType.ExtrovertedDiplomat;
                            isvalidanswer = true;
                            break;
                        case "c":
                            userPersonal = PersonalityType.IntrovertedAnalyst;
                            isvalidanswer = true;
                            break;
                        case "d":
                            userPersonal = PersonalityType.IntrovertedDiplomat;
                            isvalidanswer = true;
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please select a, b, c, or d.");
                            break;
                    }
                    Console.WriteLine();
                }
                var maxPersonality = personalityScores.Aggregate((l, r) => l.Value > r.Value ? l : r).Key;
                
            }
            MoodCounter.UserPersonality = userPersonal;
            Console.WriteLine($"Your personality type is: {userPersonal}\n");
            new Homepage(userPersonal).HomePage();
        }
        void A()
        {
           
        }
        void B()
        {

        }
        void C()
        {

        }
        void D()
        {

        }   


        public void mbtiTest()
        {
            Console.Clear();
            Console.WriteLine("=== PERSONALITY TEST ===");
            Console.WriteLine("Answer each question with A, B, C, or D.\n");

            var questions = new List<(string Text, Dictionary<string, Option> Options)>
{
    (
        "Q1: How do you respond when meeting new people?",
        new Dictionary<string, Option>
        {
            {"a", new Option { Dimension = MBTIDimension.E, Text = "I lead the conversation" }},
            {"b", new Option { Dimension = MBTIDimension.E, Text = "I make others comfortable" }},
            {"c", new Option { Dimension = MBTIDimension.I, Text = "I observe first" }},
            {"d", new Option { Dimension = MBTIDimension.I, Text = "I respond thoughtfully" }}
        }
        ),


    (

        "Q2: How do you prefer to make decisions?",
        new Dictionary<string, Option>
        {
            {"a", new Option { Dimension = MBTIDimension.T, Text = "I rely on logic and analysis" }},
            {"b", new Option { Dimension = MBTIDimension.F, Text = "I rely on feelings and values" }},
            {"c", new Option { Dimension = MBTIDimension.T, Text = "I look at pros and cons" }},
            {"d", new Option { Dimension = MBTIDimension.F, Text = "I consider how it affects others" }}
        }
    ),
    (
        "Q3: ",
        new Dictionary<string, Option>
        {
            {"a", new Option { Dimension = MBTIDimension.S, Text = "I rely on facts" }},
            {"b", new Option { Dimension = MBTIDimension.N, Text = "I rely on ideas" }},
            {"c", new Option { Dimension = MBTIDimension.S, Text = "I follow proven steps" }},
            {"d", new Option { Dimension = MBTIDimension.N, Text = "I look for future possibilities " }}
        }
    ),
    (
        "Q4: How do you approach life’s plans?",
        new Dictionary<string, Option>
        {
            {"a", new Option { Dimension = MBTIDimension.J, Text = "I like to plan ahead" }},
            {"b", new Option { Dimension = MBTIDimension.P, Text = "I prefer to stay flexible" }},
            {"c", new Option { Dimension = MBTIDimension.J, Text = "I schedule things carefully" }},
            {"d", new Option { Dimension = MBTIDimension.P, Text = "I take things as they come" }}
        }
    )
};

            Dictionary<MBTIDimension, int> mbtiCounts = new Dictionary<MBTIDimension, int>
            {
              { MBTIDimension.E, 0 },
              { MBTIDimension.I, 0 },
              { MBTIDimension.S, 0 },
              { MBTIDimension.N, 0 },
              { MBTIDimension.T, 0 },
              { MBTIDimension.F, 0 },
              { MBTIDimension.J, 0 },
              { MBTIDimension.P, 0 }
        };
            foreach(var q in questions)
            {
                Console.WriteLine(q.Text);
                foreach (var opt in q.Options)
                {
                    Console.WriteLine($"  [{opt.Key.ToUpper()}] {opt.Value.Text}");
                }
                string answer;
                while (true)
                {
                    Console.Write("Your answer (A, B, C, D): ");
                    answer = Console.ReadLine().ToLower();
                    if (q.Options.ContainsKey(answer))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please select A, B, C, or D.");
                    }
                    Console.WriteLine();
                }
                string mbtiType = "";
                mbtiType += (mbtiCounts[MBTIDimension.E] >= mbtiCounts[MBTIDimension.I]) ? "E" : "I";
                mbtiType += (mbtiCounts[MBTIDimension.S] >= mbtiCounts[MBTIDimension.N]) ? "S" : "N";
                mbtiType += (mbtiCounts[MBTIDimension.T] >= mbtiCounts[MBTIDimension.F]) ? "T" : "F";
                mbtiType += (mbtiCounts[MBTIDimension.J] >= mbtiCounts[MBTIDimension.P]) ? "J" : "P";

                Console.WriteLine($"Your MBTI type is: {mbtiType}");
                new Homepage(userPersonal).HomePage();

            }

        }
















    }
}
