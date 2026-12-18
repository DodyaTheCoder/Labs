using AISLaba2._01;
using Logica;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class ConsoleViewManager : IViewManager
    {
        public void DrawFrame(int[] frame)
        {
            Console.SetCursorPosition(0, 0);
            foreach (int sym in frame)
            {
                if (Console.CursorLeft >= GlobalInformation.gameWidth)
                {
                    int a = Console.CursorLeft - GlobalInformation.gameWidth;
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|\n");
                    Console.CursorLeft += a;
                }

                if (sym == 0) { Console.Write(" "); }
                else if (sym == 1) { Console.ForegroundColor = ConsoleColor.Red; Console.Write("a"); }
                else if (sym == 2) { Console.ForegroundColor = ConsoleColor.Green; Console.Write("•"); }
                else if (sym == 3) { Console.ForegroundColor = ConsoleColor.Green; Console.Write("●"); }
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("|\n" + new string('-', GlobalInformation.gameWidth));
        }

        public void HandleKeys(Dictionary<string, Action> keys)
        {

            if (Console.KeyAvailable)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        keys["up"].Invoke();
                        break;
                    case ConsoleKey.A:
                        keys["left"].Invoke();
                        break;
                    case ConsoleKey.S:
                        keys["down"].Invoke();
                        break;
                    case ConsoleKey.D:
                        keys["right"].Invoke();
                        break;
                    case ConsoleKey.Spacebar:
                        keys["space"].Invoke();
                        break;
                }
            }
        }
        public void Instantiate() {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;


            Console.CursorVisible = false;
        }
    }
}
