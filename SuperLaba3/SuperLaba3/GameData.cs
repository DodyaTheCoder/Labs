using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperLaba3
{
    internal static class GameData
    {
        public static bool IsGaming { get; set; } = true;
        public static Hero SelectedHero { get; set; }
        public static Hero SelectedEnemy {  get; set; }
        public static byte Heronum { get; set; }
        public static ushort MaxHP { get; set; }
        public static ushort BaseDamage { get; set; }
        public static Hero[] Heroes { get; set; }
        public static Hero[] Enemies { get; set; }
        public static bool IsSelectingEnemy { get; set; } = false;
        public static int NextCharMsgPos { get; set; } = 0;
        public static bool IsSelectingForShielding { get; set; } = false;
        public static Random rnda = new Random();

        public static void DeleteCharacter(int index, bool isally) { 
            if (isally) {
                for (int i = index; i < Heroes.Length - 1; i++) {
                    Heroes[i] = Heroes[i + 1];
                    Heroes[i].ListPos -= 1;
                }
                Hero[] newher = Heroes;
                Array.Resize(ref newher, newher.Length - 1);
                if (newher.Length == Heroes.Length) throw new Exception();
                Heroes = newher;
            } else { 
                for (int i = index; i < Enemies.Length - 1; i++) {
                    Enemies[i] = Enemies[i + 1];
                    Enemies[i].ListPos -= 1;
                }
                Hero[] newher = Enemies;
                Array.Resize(ref newher, newher.Length - 1);
                if (newher.Length == Enemies.Length) throw new Exception();
                Enemies = newher;
            }
        }
    }
}
