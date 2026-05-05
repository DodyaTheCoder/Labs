using SuperLaba3.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SuperLaba3
{
    internal class GameLogic
    {

        public static void PrepState() {
            Console.CursorVisible = false;

            GameData.Heronum = Getting.GetValueWithMessage<byte>("Введите количество союзников/врагов", "нет.");
            GameData.MaxHP = Getting.GetValueWithMessage<ushort>("Введите максимальное здоровье врагов и героев", "нет.");
            GameData.BaseDamage = Getting.GetValueWithMessage<ushort>("Введите базовый урон", "нет.");

            GameData.Heroes = new Hero[GameData.Heronum];
            GameData.Enemies = new Hero[GameData.Heronum];


            for (byte i = 0; i < GameData.Heronum; i++)
            {
                string name = Getting.GetValueWithMessage<string>($"Введите имя {i + 1}-ого героя");
                Hero hero = new(name, GameData.MaxHP, Getting.GetWeaponType(name), true, i);
                hero.ResetPos();
                GameData.Heroes[i] = hero;
            }
            

            Random rnd = new();

            for (byte i = 0; i < GameData.Enemies.Length; i++)
            {
                int amountofweapons = Enum.GetValues(typeof(WeaponType)).Length;

                string name = Getting.GetValueWithMessage<string>($"Введите имя {i + 1}-ого врага");
                Hero enemy = new(name, GameData.MaxHP, new AttackPattern((WeaponType)rnd.Next(0, amountofweapons)), false, i);
                enemy.ResetPos();
                GameData.Enemies[i] = enemy;
            }

            GameData.SelectedHero = GameData.Heroes[0];
            GameData.SelectedEnemy = GameData.Enemies[0];
        }

        public static void FightState() {
            Console.Clear();
            while (GameData.IsGaming)
            {
                Renderer.RenderEveryone();
                CheckForKeysPost();
            }
        }


        public static void CheckForKeysPost() {
            ConsoleKey key = Console.ReadKey().Key;

            switch (key)
            {
                case ConsoleKey.N: RenderData.ShouldRenderName = !RenderData.ShouldRenderName; break;
                case ConsoleKey.Escape: GameData.IsGaming = false; break;
                case ConsoleKey.DownArrow: SetNextSelected(); break;
                case ConsoleKey.UpArrow: SetPrevSelected(); break;
                case ConsoleKey.LeftArrow: StartSelecting(false); break;
                case ConsoleKey.Enter: DoHeroAction(); break;
            }
        }

        public static void DoHeroAction() { 
            if (GameData.IsSelectingEnemy || GameData.IsSelectingForShielding) {
                GameData.SelectedHero.APattern.Attack(GameData.SelectedEnemy);

                Thread.Sleep(1000);
                ResetShields(false);
                GameData.NextCharMsgPos = 0;
                Thread.Sleep(2000);
                DoComputerAction();
            } else if (GameData.SelectedHero.APattern.WType == WeaponType.Shield) {
                GameData.SelectedEnemy = GameData.Heroes[0];
                GameData.IsSelectingForShielding = true;
            } else StartSelecting(true);
        }

        public static void DoComputerAction() {
            Renderer.RenderEveryone();
            Hero attacker;
            Hero victim;
            try { 
                attacker = GameData.Enemies[GameData.rnda.Next(0,GameData.Enemies.Length)];
            peredelivay:
                if (attacker.APattern.WType.Equals(WeaponType.Shield)) victim = GameData.Enemies[GameData.rnda.Next(0, GameData.Enemies.Length)];
                else victim = GameData.Heroes[GameData.rnda.Next(0, GameData.Heroes.Length)];
                if (victim == attacker && GameData.Enemies.Length > 1) goto peredelivay;

                attacker.APattern.Attack(victim);
                ResetShields(true);
                Renderer.RenderEveryone();
            } catch {
                EndGame();
            }
        
        }

        public static void ResetShields(bool isAllyShields) { 
            foreach (Hero chara in isAllyShields ? GameData.Heroes : GameData.Enemies) { 
                if (chara.IsShielded) { 
                    Renderer.RenderCharacter(chara.ShieldBro, true);
                    chara.ShieldBro.ResetPos();
                    chara.IsShielded = false;
                    Renderer.RenderCharacter(chara.ShieldBro);
                }
                if (chara.APattern.WType.Equals(WeaponType.Shield)) {
                    chara.Shieldin = false;
                }
            }
        }

        public static void StartSelecting(bool isEnemy) { 
            GameData.IsSelectingEnemy = isEnemy;
            if (isEnemy) {
                GameData.SelectedEnemy = GameData.Enemies[0];
            } else { 
                GameData.SelectedHero = GameData.Heroes[0];
            }
        }

        public static void SetNextSelected() { 
            Hero newa;

            if (GameData.IsSelectingEnemy && !GameData.IsSelectingForShielding) {

                if (GameData.SelectedEnemy.ListPos < GameData.Enemies.Length-1)
                    newa = GameData.Enemies[GameData.SelectedEnemy.ListPos + 1];
                else
                    newa = GameData.Enemies[0];

                GameData.SelectedEnemy = newa;
            } else { 

                if ((GameData.IsSelectingForShielding ? GameData.SelectedEnemy.ListPos : GameData.SelectedHero.ListPos) < GameData.Heroes.Length-1)
                    newa = GameData.Heroes[(GameData.IsSelectingForShielding ? GameData.SelectedEnemy.ListPos : GameData.SelectedHero.ListPos) + 1];
                else { 
                    newa = GameData.Heroes[0];
                }

                if (GameData.IsSelectingForShielding) GameData.SelectedEnemy = newa;  else GameData.SelectedHero = newa;
            }
            if (newa.Shieldin) SetNextSelected();
        }

        public static void SetPrevSelected() { 
            Hero newa;

            if (GameData.IsSelectingEnemy && !GameData.IsSelectingForShielding) {

                if (GameData.SelectedEnemy.ListPos > 0)
                    newa = GameData.Enemies[GameData.SelectedEnemy.ListPos - 1];
                else
                    newa = GameData.Enemies[GameData.Enemies.Length - 1];

                GameData.SelectedEnemy = newa;
            } else { 

                if ((GameData.IsSelectingForShielding ? GameData.SelectedEnemy.ListPos : GameData.SelectedHero.ListPos) > 0)
                    newa = GameData.Heroes[(GameData.IsSelectingForShielding ? GameData.SelectedEnemy.ListPos : GameData.SelectedHero.ListPos) - 1];
                else
                    newa = GameData.Heroes[GameData.Heroes.Length - 1];

                if (GameData.IsSelectingForShielding) GameData.SelectedEnemy = newa; else GameData.SelectedHero = newa;
            }
            if (newa.Shieldin) SetPrevSelected();
        }

        public static void EndGame() {
            GameData.IsGaming = false;
            Console.Clear();
            Renderer.RenderTextAt(Console.WindowWidth/2, Console.WindowHeight/2, ConsoleColor.White, ConsoleColor.Black, "Конец игры.");
        }
    }
}
