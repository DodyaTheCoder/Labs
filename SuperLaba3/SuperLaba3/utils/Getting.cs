using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperLaba3.Utils
{
    internal class Getting
    {
        public static T GetValueWithMessage<T>(string message, string errmsg = "Вы аутист") {
        figa:
            Console.Write(message+": ");
            try
            {
                return (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
            } catch { Console.WriteLine(errmsg); goto figa; }
        }

        public static AttackPattern GetWeaponType(string name) {
            Console.Clear();
            int wep = 0;
            int amountofweapons = Enum.GetValues(typeof(WeaponType)).Length;
        again:
            Renderer.RenderGettingWeapons(wep, amountofweapons, name);
            ConsoleKey pressed = Console.ReadKey().Key;
            if (pressed == ConsoleKey.RightArrow) {

                if (wep+1 == amountofweapons) wep = 0;
                else wep += 1;

            } else if (pressed == ConsoleKey.LeftArrow) {

                if (wep == 0) wep = amountofweapons-1;
                else wep -= 1;

            } else if (pressed == ConsoleKey.Enter) {
                Console.Clear();
                return new AttackPattern((WeaponType)wep);
            }
            goto again;
        }
    }
}
