using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace IntroGameProg_TriviaGame_BenjaminMackey
{
    internal class Program
    {
        static List<string[]> questions = new List<string[]>();
        static string filePath = "QuestionFile.txt";
        static int playerScore = 0;
        static int turnCount;
        static int generalTypeSpeed = 20;

        static void SlowType(string toType, int delay, bool newLine)
        {
            if (newLine)  Console.Write("\n");
            char[] stuff = toType.ToCharArray();
            CatTalk();
            for (int i = 0; i < stuff.Length; i++)
            {
                Console.Write(stuff[i]);
                Thread.Sleep(delay);
            }
            CatIdle();
            
        }
        static void SlowType(string toType, int delay, bool newLine, bool endLineDown)
        {
            if (newLine) Console.Write("\n");
            char[] stuff = toType.ToCharArray();
            CatTalk();
            for (int i = 0; i < stuff.Length; i++)
            {
                Console.Write(stuff[i]);
                Thread.Sleep(delay);
                if (stuff[i] == '.' || stuff[i] == ',') Thread.Sleep(500);
            }
            if (endLineDown) Console.Write("\n");
            CatIdle();
        }

        static void buildQuestions()
        {
            string[] contents = File.ReadAllLines(filePath);
            for (int i = 0; i < contents.Length; i++)
            {
                string[] temp2 = contents[i].Split('|');
                questions.Add(temp2);
            }
            questions.Randomize(10);
        }

        //CAT ANIMATOR STUFF-------------------------------------------------------


        static (int, int) drawCatAt = (0, 7);
        //files
        static string catIdlePath = "CatAnims/Idle.txt";
        static string catIdleAnimation = "CatAnims/IdleExtended.txt";
        static string catTalkPath = "CatAnims/Talk.txt";

        static string catIdle;
        static string catTalk;
        static List<string> catIdleAnim = new List<string>();
        //

        static void BuildCatAnimations()
        {
            string[] temp = File.ReadAllLines(catIdlePath);
            for (int i = 0; i < temp.Length; i++)
            {
                catIdle += temp[i] + "             \n";
            }
            ///////////////////////////////////////////////////////
            temp = File.ReadAllLines(catTalkPath);
            for (int i = 0; i < temp.Length; i++)
            {
                catTalk += temp[i] + "             \n";
            }
            ///////////////////////////////////////////////////////
            temp = File.ReadAllLines(catIdleAnimation);
            for (int i = 0; i < temp.Length; i+=5)
            {
                string tempString = "";
                for (int j = 0; j < 5; j++)
                {
                    tempString += temp[i + j] + "               \n";

                }
                catIdleAnim.Add(tempString);
            }
        }

        static CatStates state = CatStates.Idle;
        private enum CatStates
        {
            Talking,
            Idle,
            IdleAnimated,
        }

        static void CatTalk()
        {
            state = CatStates.Talking;
            while (holdToken == true)
            {
                Console.SetCursorPosition(heldCursorPos.Item1, heldCursorPos.Item2);
                Thread.Sleep(10);
            }    
            heldCursorPos = (Console.CursorLeft, Console.CursorTop);
            Console.SetCursorPosition(drawCatAt.Item1, drawCatAt.Item2);
            Console.Write(catTalk);
            Console.SetCursorPosition(heldCursorPos.Item1, heldCursorPos.Item2);
        }

        static void CatIdle()
        {
            state = CatStates.Idle;
            while (holdToken == true)
            {
                Console.SetCursorPosition(heldCursorPos.Item1, heldCursorPos.Item2);
                Thread.Sleep(10);
            }
            heldCursorPos = (Console.CursorLeft, Console.CursorTop);
            Console.SetCursorPosition(drawCatAt.Item1, drawCatAt.Item2);
            Console.Write(catIdle);
            Console.SetCursorPosition(heldCursorPos.Item1, heldCursorPos.Item2);
        }

        static void CatAnim()
        {
            heldCursorPos = (Console.CursorLeft, Console.CursorTop);
            state = CatStates.IdleAnimated;
        }


        static bool holdToken = false;
        static int counter = 0;
        static (int, int) heldCursorPos = (0, 0);
        static async void AnimateCat()
        {
            while (true)
            {
                if (state == CatStates.IdleAnimated)
                {
                    holdToken = true;
                    await Task.Delay(250);
                    Console.SetCursorPosition(drawCatAt.Item1, drawCatAt.Item2);
                    Console.Write(catIdleAnim[counter]);
                    counter++;
                    if (counter >= catIdleAnim.Count) counter = 0;
                }
                else
                {
                    holdToken = false;
                    await Task.Delay(250);
                }
                
            }
            
        }
        //-------------------------------------------------------------------------

        static void DrawQuestion(int index, bool first)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            if (first) SlowType("Your First Question is: ", generalTypeSpeed, false);
            else SlowType("Your Next Question is: ", generalTypeSpeed, false);
            Thread.Sleep(500);
            SlowType(questions[index][1], generalTypeSpeed, false, true);
            
            Console.ForegroundColor = ConsoleColor.Green;
            Thread.Sleep(1000);
            Console.WriteLine("1." + questions[index][2]);
            Thread.Sleep(1000);
            Console.WriteLine("2." + questions[index][3]);
            Thread.Sleep(1000);
            Console.WriteLine("3." + questions[index][4]);
            Thread.Sleep(1000);
            Console.WriteLine("4." + questions[index][5]);
            Console.ForegroundColor = ConsoleColor.White;
            CatAnim();
        }

        static ConsoleKey GetInput()
        {
            ConsoleKey[] options = { ConsoleKey.D1, ConsoleKey.D2, ConsoleKey.D3, ConsoleKey.D4 };
            ConsoleKey key;
            while (true)
            {
                key = Console.ReadKey(true).Key;
                if (options.Contains(key)) break;
                
            }
            return key;
        }

        static bool CheckResult(int index, ConsoleKey key)
        {
            int lazyCoding = 0;
            switch(key)
            {
                case ConsoleKey.D1:
                    lazyCoding = 1;
                    break;
                case ConsoleKey.D2:
                    lazyCoding = 2;
                    break;
                case ConsoleKey.D3:
                    lazyCoding = 3;
                    break;
                case ConsoleKey.D4:
                    lazyCoding = 4;
                    break;

            }

            if (int.Parse(questions[index][0]) == lazyCoding)
            {
                playerScore += 1;
                return true;
            }

            else return false;
        }

        static void DrawResult(bool outcome, int index)
        {
            Console.Clear();
            
            CatIdle();
            Console.SetCursorPosition(0, 0);
            SlowType("DrumRoll Please...", 50, false);
            Thread.Sleep(1000);
            if (outcome)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Correct!");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nope... The correct answer was: " + questions[index][int.Parse(questions[index][0]) + 1]);
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(false);

        }

        static void Main(string[] args)
        {
            bool first = true;
            


            Console.OutputEncoding = Encoding.UTF8;
            
            
            Console.CursorVisible = false;
            buildQuestions();
            BuildCatAnimations();
            turnCount = questions.Count();



            AnimateCat();
            while (turnCount > 0)
            {
                DrawQuestion(turnCount - 1, first);
                ConsoleKey key = GetInput();
                DrawResult(CheckResult(turnCount - 1, key), turnCount - 1);
                first = false;
                turnCount -= 1;
            }

            SlowType("And thats all!", generalTypeSpeed, true);
            Thread.Sleep(1000);
            SlowType("You scored " + playerScore + "/" + questions.Count, generalTypeSpeed, true);
            if ((float)playerScore / (float)questions.Count >= 0.8)
            {
                SlowType("You passed, awesome!", generalTypeSpeed, true);
            }
            else
            {
                SlowType("You failed... booooo... you need at least 80 percent to pass...", generalTypeSpeed, true);
            }
            CatAnim();
            Console.ReadKey() ;
        }
    }
}
