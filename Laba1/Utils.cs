using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба1
{
    internal class Utils
    {
        public static Dictionary<Type, string[]> GraphCards = new Dictionary<Type, string[]> {
            {typeof(Attacko), GameCards.AttackCard},
            {typeof(Defa), GameCards.DefenseCard},
            {typeof(Amogus), GameCards.AmogusCard},
            {typeof(Dodge), GameCards.DodgeCard},
            {typeof(Sparta), GameCards.SpartaCard},
            {typeof(CivilWar), GameCards.CivilWarCard},
        };

        public static void DrawCenteredPicture(string[] lines, ConsoleColor col) {
            for (int i = 0; i < lines.Length; i++) {
                int x = (Console.WindowWidth-lines[i].Length)/2;
                int y =  (Console.WindowHeight-lines.Length)/2 + i;
                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = col;
                Console.WriteLine(lines[i]);
            }
            Console.BackgroundColor = ConsoleColor.Black;
        }

        public static void DrawCenteredPicture(string line, ConsoleColor col, ConsoleColor forcol = ConsoleColor.White, ConsoleColor after = ConsoleColor.Black)
        {
            int x = (Console.WindowWidth - line.Length) / 2;
            int y = (Console.WindowHeight - 1) / 2;
            Console.SetCursorPosition(x, y);
            Console.BackgroundColor = col;
            Console.ForegroundColor = forcol;
            Console.WriteLine(line);


            Console.BackgroundColor = after;
        }

        public static void DrawCenteredPicture(string[] lines, ConsoleColor col, ConsoleColor forcol = ConsoleColor.White, ConsoleColor after = ConsoleColor.Black)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                int x = (Console.WindowWidth - lines[i].Length) / 2;
                int y = (Console.WindowHeight - lines.Length) / 2 + i;
                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = col;
                Console.ForegroundColor = forcol;
                Console.WriteLine(lines[i]);
            }
            Console.BackgroundColor = after;
        }

        public static void DrawAtWindowCoords(string[] lines, ConsoleColor col, double mulx, float muly, ConsoleColor colFor = ConsoleColor.White) {
            for (int i = 0; i < lines.Length; i++) {
                int x = (int) (Console.WindowWidth/mulx - lines[i].Length/2)-1;
                int y = (int) (Console.WindowHeight/muly - lines.Length/2 + i)-1;

                Console.SetCursorPosition(x, y);
                Console.BackgroundColor = col;
                Console.ForegroundColor = colFor;
                Console.WriteLine(lines[i]);
            }
        }

        public static void DrawAtWindowCoords(string line, ConsoleColor col, double mulx, float muly, ConsoleColor colFor = ConsoleColor.White)
        {
            int x = (int)(Console.WindowWidth / mulx - line.Length / 2) - 1;
            int y = (int)(Console.WindowHeight / muly - 1 / 2) - 1;

            Console.SetCursorPosition(x, y);
            Console.BackgroundColor = col;
            Console.ForegroundColor = colFor;
            Console.WriteLine(line);
        }

        public static void DrawAtWindowCoords(string line, ConsoleColor col, int mulx, float muly, bool isA, ConsoleColor colFor = ConsoleColor.White) {
            int x = mulx;
            int y = (int)(Console.WindowHeight / muly - 1 / 2) - 1;

            Console.SetCursorPosition(x, y);
            Console.BackgroundColor = col;
            Console.ForegroundColor = colFor;
            Console.WriteLine(line);
        }

        public static void SetupAnimation(AnimationType Atype, Type Ctype, int animtick) {
            if (Atype == AnimationType.SLIDESIDE) {
                Console.Clear();
                DrawAtWindowCoords(GraphCards[Ctype], ConsoleColor.Black, 2f + 3f*animtick/100, 2);
                GameLogic.IsAnniming = animtick <= 100;
            }
        }

        public static string[] korablikL =
        {
            "█  ",
            "█  ",
            "=███",
            "█  ",
            "█  ",
        };

        public static string[] korablikR =
        {
            " █ ",
            " █ ",
            "███=",
            " █ ",
            " █ "
        };
    }
}
