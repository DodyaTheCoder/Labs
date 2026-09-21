using BuisnessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace labaAis1 {
    public class Program {
        static void Main(string[] args) {
            Logic logica = new Logic();
            
            while (logica.IsGaming()) {
                Console.SetCursorPosition(0, 0);
                int[] frame = logica.GetFrame();
                foreach (int sym in frame) {
                    if (Console.CursorLeft >= 21) {
                        int a = 21-Console.CursorLeft;
                        Console.WriteLine("|");
                        Console.CursorLeft += a;
                    }

                    if (sym == 0) Console.Write(" ");
                    else if (sym == 1) Console.Write("•");
                    else if (sym == 2) Console.Write("🍎");
                    else if (sym == 3) Console.Write("●");
                }
            }
        }
    }
}
