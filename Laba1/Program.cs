using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба1
{
    internal class Program
    {
        private static void PrintError(string message) {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Main()
        {
            //LoopList<int> list = new LoopList<int>(1);
            //list.addNext(3);
            //list.addNext(2);

            //list.NextItem();
            //list.PrevItem();
            //list.addPrev(0);
            //list.PrevItem();
            //list.NextItem(2);

            //Console.WriteLine(list.ToString());

            byte num;
            Console.CursorVisible = false;
            Console.OutputEncoding = Encoding.UTF8;
            exceptiona:
            Console.Write("Пожалуйста, введите количество карт от 1 до 10: ");
            try
            {
                num = Convert.ToByte(Console.ReadLine());

                if (num > 10 || num == 0) {
                    throw new OverflowException();
                }
            }
            catch (FormatException e)
            {
                PrintError("Видится мне...это не целое чиселко...");
                goto exceptiona;
            }
            catch (OverflowException e) {
                PrintError("Видится мне...написанное чиселко не от 1 до 10...");
                goto exceptiona;
            }

            Console.Write("Хотите видеть карты врага?(true/false): ");
            GameLogic.setData(new GameData(num, DrawPhase.GETTINCARDS, 100, 10, Convert.ToBoolean(Console.ReadLine())));

            Console.Clear();
            while (GameLogic.IsRunning) {
                GameLogic.Draw();
            }
        }
    }
}
