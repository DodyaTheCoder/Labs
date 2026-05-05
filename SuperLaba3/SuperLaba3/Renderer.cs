using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperLaba3
{
    internal class Renderer
    {
        public static void RenderTextAt(int x, int y, ConsoleColor foreCol, ConsoleColor BackColor, params string[] text) {
            Console.ForegroundColor = foreCol;
            Console.BackgroundColor = BackColor;

            for (int i = 0; i < text.Length; i++)
            {
                int lenax2 = text[i].Length / 2;
                Console.SetCursorPosition(x - lenax2, y - text.Length / 2 + i);
                Console.Write(text[i]);
            }
            Console.ResetColor();
        }

        public static void RenderTextAtUpped(int x, int y, ConsoleColor forecol, ConsoleColor backcolor, params string[] text) {
            Console.ForegroundColor = forecol;
            Console.BackgroundColor = backcolor;

            for (int i = 0; i < text.Length; i++)
            {
                int lenax2 = text[i].Length / 2;
                Console.SetCursorPosition(x - lenax2, y + i);
                Console.Write(text[i]);
            }
            Console.ResetColor();
        }

        public static void RenderTextNotCentered(int x, int y, ConsoleColor forecol, ConsoleColor backcol, bool isright, string text) {
            Console.ForegroundColor = forecol;
            Console.BackgroundColor = backcol;

            if (isright) x -= text.Length;

            Console.SetCursorPosition(x, y);
            Console.WriteLine(text);

            Console.ResetColor();
        }

        public static void RenderMsgOf(Hero talker, string msg) {
            RenderTextAt(Console.WindowWidth / 2, 2, ConsoleColor.White, ConsoleColor.Black, $"{talker.Name}: {msg}");
            if (Console.ReadKey().Key == ConsoleKey.Spacebar)
            Console.Clear();
            RenderEveryone();
        }

        public static bool RenderMsgWithCond(Hero doyer, Hero victim, Hero talker, string namefordoyer, string nameforvictim, string msgfordoyaer, string msgforvictim, string msgforother, bool isinvariant = false) {

            if (namefordoyer == "" || nameforvictim == "") { 
                if (namefordoyer == "") { 
                    if (victim.Name == nameforvictim) { 
                        talker.Say(talker == doyer ? msgfordoyaer : (talker == victim ? msgforvictim : msgforother));
                        return true;
                    }
                } else { 
                    if (doyer.Name == namefordoyer) { 
                        talker.Say(talker == doyer ? msgfordoyaer : (talker == victim ? msgforvictim : msgforother));
                        return true;
                    }
                }
            } else {
                if (isinvariant)
                {
                    if ((doyer.Name == namefordoyer && victim.Name == nameforvictim) || (doyer.Name == nameforvictim && victim.Name == namefordoyer))
                    {
                        talker.Say(talker == doyer ? msgfordoyaer : (talker == victim ? msgforvictim : msgforother));
                        return true;
                    }
                }
                else
                {
                    if (doyer.Name == namefordoyer && victim.Name == nameforvictim)
                    {
                        talker.Say(talker == doyer ? msgfordoyaer : (talker == victim ? msgforvictim : msgforother));
                        return true;
                    }
                }
            }
            return false;
        }

        public static void RenderGettingWeapons(int wep, int wepcount, string name)
        {
            RenderTextAt(Console.WindowWidth/2, 0, ConsoleColor.White, ConsoleColor.Black, $"Выберете оружие для {name}");

            for (int i = 0; i < wepcount; i++)
            {
                ConsoleColor color = ConsoleColor.White;
                if (wep == i) color = ConsoleColor.Green;
                string typename = string.Concat((WeaponType)i);

                RenderTextAt((Console.WindowWidth * (i+1)) / (wepcount+1), Console.WindowHeight / 2, color, ConsoleColor.Black, typename);
            }
        }

        public static void RenderEveryone() {
            foreach (Hero her in GameData.Heroes) {
                RenderCharacter(her);
            }

            foreach (Hero en in GameData.Enemies) {
                RenderCharacter(en);
            }
        }

        public static void RenderWeapon(Hero hero, int x, int y, ConsoleColor cola) {
            RenderTextAt(x, y, cola, ConsoleColor.Black, WeaponImages.GetWeaponImage(hero));
        }

        public static void ReRenderWeapon(Hero hero, int offx, int offy) {
            RenderTextAt(hero.RPos[0] + hero.WeaponOffset[0], hero.RPos[1] + hero.WeaponOffset[1], ConsoleColor.Black, ConsoleColor.Black, WeaponImages.GetWeaponImage(hero));

            hero.WeaponOffset[0] += offx;
            hero.WeaponOffset[1] += offy;
            RenderCharacter(hero);
        }

        public static void RenderHealth(Hero hero, int x, int y) {
            string mess = $"Здоровье {hero.Name}: {hero.Health}/{hero.MaxHealth}";
            RenderTextAt(x, y, ConsoleColor.Black, ConsoleColor.Black, new string(' ', Console.WindowWidth));
            RenderTextAt(x,y,ConsoleColor.White, ConsoleColor.Black, mess);
        }

        public static void RenderCharacter(Hero character, bool isclearin = false, ConsoleColor rendercol = ConsoleColor.Black) {
            bool isheroselected = !GameData.IsSelectingEnemy && character == GameData.SelectedHero;
            bool isenemyselected = GameData.IsSelectingEnemy && character == GameData.SelectedEnemy;
            bool isshieldedselecting = !GameData.IsSelectingEnemy && character == GameData.SelectedEnemy;
            ConsoleColor cola;

            if (character.IsAlly) {
                cola = isheroselected ? ConsoleColor.Green : (isshieldedselecting ? ConsoleColor.Cyan : ConsoleColor.White);
            } else {
                cola = isenemyselected ? ConsoleColor.Red : ConsoleColor.White;
            }
            cola = isclearin ? ConsoleColor.Black : cola;
            if (rendercol != ConsoleColor.Black) cola = rendercol;

            RenderTextAt(character.RPos[0], character.RPos[1], cola, cola, "  ");
            RenderWeapon(character, character.RPos[0] + character.WeaponOffset[0], character.RPos[1] + character.WeaponOffset[1], cola);
            if (RenderData.ShouldRenderName)
                RenderTextAt(character.RPos[0], character.RPos[1] - 1, cola, ConsoleColor.Black, character.Name);
            else { 
                RenderTextAt(character.RPos[0], character.RPos[1] - 1, ConsoleColor.Black, ConsoleColor.Black, new string(' ', character.Name.Length));
                RenderWeapon(character, character.RPos[0] + character.WeaponOffset[0], character.RPos[1] + character.WeaponOffset[1], cola);
            }

            if (isenemyselected || isheroselected) RenderHealth(character, Console.WindowWidth/2,0);
        }
    }
}
 