using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks; 

namespace ConsoleApp1
{
    internal class Program {

        static void Main(string[] args) {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.CursorVisible = false;
            MainLogic logica = new MainLogic();

            logica.SubscribeHandleKeys(HandleKeys);
            logica.SubscribeDraw(DrawFrame);

            logica.StartGame();
        }

        /// <summary>
        /// Выводит кадр на экран
        /// </summary>
        /// <param name="frame">Массив интов отвечающий за то, что находится в каждом тайле игры</param>
        private static void DrawFrame(int[] frame) {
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

        /// <summary>
        /// Проверяет нажатие кнопок в консоли
        /// </summary>
        private static void HandleKeys(MainLogic logica) {
            InputHandler han = logica.GetInputHandler();

            if (Console.KeyAvailable) { 
                switch (Console.ReadKey(true).Key) {
                    case ConsoleKey.W:
                        han.key["up"].Invoke();
                        break;
                    case ConsoleKey.A:
                        han.key["left"].Invoke();
                        break;
                    case ConsoleKey.S:
                        han.key["down"].Invoke();
                        break;
                    case ConsoleKey.D:
                        han.key["right"].Invoke();
                        break;
                    case ConsoleKey.Spacebar:
                        han.key["space"].Invoke();
                        break;
                }
            }
        }
    }
}
