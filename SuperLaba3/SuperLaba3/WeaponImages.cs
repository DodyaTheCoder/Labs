using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SuperLaba3
{
    internal class WeaponImages
    {
        public static string[] S_Sword = { "|",
                                           "=",
                                           "|",
                                           "",
                                           ""};

        public static string[] S_StaffG =
            { "&",
              "|"};
        public static string[] S_StaffB =
            { "@",
              "|"};

        public static string[] S_ShieldG =
            {")"};
        public static string[] S_ShieldB =
            {"{"};

        public static string[] GetWeaponImage(Hero her) {
            string[] returner = { };
            
            switch (her.APattern.WType) {
                case WeaponType.Sword: returner = S_Sword; break;
                case WeaponType.MagicStaff: returner = her.IsAlly ? S_StaffG : S_StaffB; break;
                case WeaponType.Shield: returner = her.IsAlly ? S_ShieldG : S_ShieldB; break;
            }
            return returner;
        }
    }
}
