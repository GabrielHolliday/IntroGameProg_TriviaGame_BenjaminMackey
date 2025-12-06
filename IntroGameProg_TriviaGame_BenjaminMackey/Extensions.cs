using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroGameProg_TriviaGame_BenjaminMackey
{
    static class Extensions
    {

        static Random rand = new Random();
        public static List<string[]> Randomize(this List<string[]> input, int mixAmount)
        {
            if(input.Count <= 0) return input;

            for (int i = 0; i < input.Count * mixAmount; i++)
            {
                int pos1 = rand.Next(0,input.Count);
                int pos2 = rand.Next(pos1,input.Count);
                string[] tempHold = input[pos1];

                input[pos1] = input[pos2];
                input[pos2] = tempHold;
            }
            return input;
        }
        public static List<string[]> Randomize(this List<string[]> input)
        {
            if (input.Count <= 0) return input;

            for (int i = 0; i < input.Count * 3; i++)
            {
                int pos1 = rand.Next(0, input.Count);
                int pos2 = rand.Next(pos1, input.Count);
                string[] tempHold = input[pos1];

                input[pos1] = input[pos2];
                input[pos2] = tempHold;
            }
            return input;
        }
    }
}
