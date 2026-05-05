using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.ComponentModel;
using System.Reflection;
using System.Security.AccessControl;
using System.Media;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace Лаба1
{
    enum DrawPhase { GETTINCARDS, BATTLEFIELD, INVENTORY, END };
    enum AnimationType { SLIDEUP, SLIDESIDE };

    internal class GameLogic
    {
        private static int OldWidth;
        private static int OldHeight;
        public static bool IsAnniming = false;
        public static bool IsRunning { get; private set; } = true;
        private static GameData data;
        private static int gametick = 0;
        public static LoopList<GameCard> PlayerCards = new LoopList<GameCard>();
        public static LoopList<GameCard> EnemyCards = new LoopList<GameCard>();
        private static bool fighting;
        private static byte invCur = 0;
        private static bool ShouldRenderInv = true;
        private static string appPath = AppDomain.CurrentDomain.BaseDirectory;
        private static bool isEnemyShielded = false;
        private static bool isPlayerShielded = false;
        private static bool isEnemyDodging = false;
        private static bool isPlayerDodging = false;
        

        public static void setData(GameData data) {
            GameLogic.data = data;
            OldWidth = Console.WindowWidth;
            OldHeight = Console.WindowHeight;
        }
        public static void Draw() {
            if (Console.WindowHeight != OldHeight || Console.WindowWidth != OldWidth) {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.Clear();
                OldHeight = Console.WindowHeight;
                OldWidth = Console.WindowWidth;
            }

            switch (data.drawPhase) { 
                case DrawPhase.GETTINCARDS:
                    DrawGettingCrads();
                    break;
                case DrawPhase.BATTLEFIELD:
                    DrawBattleField();
                    break;
                case DrawPhase.INVENTORY:
                    DrawInventory();
                    break;
                case DrawPhase.END:
                    DrawEnd();
                    break;

            }
        }

        private static void DrawGettingCrads() {
            gametick++;
            Utils.DrawCenteredPicture(GameCards.UndefinedCard, ConsoleColor.Magenta);
            if (!IsAnniming) {
                if (Console.ReadKey().Key == ConsoleKey.Spacebar && PlayerCards.Length < data.numcards) {
                    IsAnniming = true;
                    Random rnd = new Random();
                    //(CardType)rnd.Next(6)
                    PlayerCards.addNext(GameCards.cards[rnd.Next(6)]);
                    PlayerCards.NextItem();
                    EnemyCards.addNext(GameCards.cards[rnd.Next(6)]);
                    EnemyCards.NextItem();
                } else if (PlayerCards.Length == data.numcards) { 
                    data.drawPhase = DrawPhase.BATTLEFIELD;
                    PlayerCards.NextItem();
                }
            } else {
                if (Console.KeyAvailable) {
                    if (Console.ReadKey().Key == ConsoleKey.Spacebar) gametick = 101;
                }
                Utils.SetupAnimation(AnimationType.SLIDESIDE, PlayerCards.getValue().GetType(), gametick);
                gametick = IsAnniming ? gametick : 0;
            }

            Utils.DrawCenteredPicture(GameCards.UndefinedCard, ConsoleColor.Magenta);
            if (data.drawPhase != DrawPhase.GETTINCARDS) {
                Console.BackgroundColor = ConsoleColor.White;
                Console.Clear(); 
            }
            Thread.Sleep(20);
        }

        private static void DrawBattleField() {
            if (!IsAnniming)
            {
                drawHpandkorabliki();
                IsAnniming = true;
            }

            if (!fighting && Console.ReadKey().Key == ConsoleKey.E) {
                data.drawPhase = DrawPhase.INVENTORY;
                Console.Clear();
                Console.SetCursorPosition(0, 0);
            } else if (fighting) {
                Random rnd = new Random();
                PlayerCards.NextItem(invCur);
                EnemyCards.NextItem(rnd.Next(EnemyCards.Length));
                string name = PlayerCards.getValue().ToString();
                string ename = EnemyCards.getValue().ToString();

                if (name == "Защита") isPlayerShielded = true;
                if (ename == "Защита") isEnemyShielded = true;
               
                
                Utils.DrawAtWindowCoords($"Вы использовали {name}!", ConsoleColor.White, 2, 4, ConsoleColor.Black);
                Thread.Sleep(1000);
                Utils.DrawAtWindowCoords($"Враг использовал {ename}!", ConsoleColor.White, 2, 3f/2f, ConsoleColor.Black);
                Thread.Sleep(1000);
                drawKorabliki();

                GameCard Players = PlayerCards.getValue();
                GameCard Enemys = EnemyCards.getValue();
                if (name == "Манёвр уклонения") {isPlayerDodging = true; PlayerCards.RemoveCurrent(); }
                if (ename == "Манёвр уклонения") {isEnemyDodging = true; EnemyCards.RemoveCurrent();}

                if (((IComparable)Players).Compare(Enemys) == 1) {
                    Utils.DrawAtWindowCoords("Вы переиграли противника!", ConsoleColor.White, 2, 2, ConsoleColor.Green);
                    PlayerCards.PrevItem(invCur);
                    try {
                        
                        PlayerCards.addPrev(Enemys);
                        PlayerCards.PrevItem();
                        EnemyCards.RemoveCurrent();
                    } catch (Exception e) {
                        data.drawPhase = DrawPhase.END;
                    }
                } else if (((IComparable)Players).Compare(Enemys) == -1) {
                    Utils.DrawAtWindowCoords("Противник переиграл вас!", ConsoleColor.White, 2, 2, ConsoleColor.Red);
                    EnemyCards.addPrev(Players);
                    try
                    {
                        PlayerCards.RemoveCurrent();
                        PlayerCards.PrevItem(invCur);
                        PlayerCards.NextItem();
                    } catch (Exception ex) {
                        data.drawPhase = DrawPhase.END;
                    }
                } else {
                    Utils.DrawAtWindowCoords("Вы сыграли в ничью!", ConsoleColor.White, 2, 2, ConsoleColor.Black);
                    PlayerCards.PrevItem(invCur);
                }

                Thread.Sleep(3000);

                fighting = false;
                invCur = 0;

                Console.Clear();
                drawHpandkorabliki();

                DoFire(Players, Enemys);
                Console.Clear();
                IsAnniming = false;
            }
        }

        private static void DrawInventory() {
            if (ShouldRenderInv) {
                for (int i = 0; i < PlayerCards.Length; i++) {
                    string name = PlayerCards.getValue().ToString();
                    if (invCur == i) {
                        Console.SetCursorPosition(0, i);
                        Console.Write('>');
                        Utils.DrawCenteredPicture(Utils.GraphCards[PlayerCards.getValue().GetType()], ConsoleColor.White, ConsoleColor.Black, ConsoleColor.White);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.BackgroundColor = ConsoleColor.White;
                    }
                    Console.SetCursorPosition(1, i);
                    Console.WriteLine(name);
                    Console.ForegroundColor = ConsoleColor.Black;
                    PlayerCards.NextItem();
                }
                if (data.shouldRenderEnemyInv) { 
                    for (int i = 0; i < EnemyCards.Length; i++) {
                        string ename = EnemyCards.getValue().ToString();
                        Console.SetCursorPosition(50, i);
                        Console.Write(ename);
                        Console.ForegroundColor = ConsoleColor.Black;
                        EnemyCards.NextItem();
                    }
                }

                Console.SetCursorPosition(1, 0);
                ShouldRenderInv = false;
            }
            if (Console.KeyAvailable) {
                ConsoleKey keya = Console.ReadKey().Key;
                if (keya == ConsoleKey.UpArrow && invCur > 0) {
                    Console.Clear();
                    invCur--;
                } else if (keya == ConsoleKey.DownArrow && invCur < PlayerCards.Length - 1) {
                    Console.Clear();
                    invCur++;
                } else if (keya == ConsoleKey.E) {
                    data.drawPhase = DrawPhase.BATTLEFIELD;
                    Console.Clear();
                    Console.SetCursorPosition(0, 0);
                    IsAnniming = false;
                } else if (keya == ConsoleKey.Enter) {
                    data.drawPhase = DrawPhase.BATTLEFIELD;
                    Console.Clear();
                    Console.SetCursorPosition(0, 0);
                    IsAnniming = false;
                    fighting = true;
                }
                ShouldRenderInv = true;
            }
        }

        private static void DrawEnd() { 
            if (data.EnemyHp <= 0 || EnemyCards.Length <= 0) {
                Utils.DrawCenteredPicture("Вы победили!", ConsoleColor.White, ConsoleColor.Black, ConsoleColor.White);
            } else {
                Utils.DrawCenteredPicture("Вы проиграли!", ConsoleColor.White, ConsoleColor.Black, ConsoleColor.White);
            }

                IsRunning = false;
        }

        private static void DoFire(GameCard Players, GameCard Enemys) {
            sbyte result = ((IComparable)Players).Compare(Enemys);
            float mulp = 1;
            float mule = 1;

            if (Players is Defa || Enemys is Defa) {
                SoundPlayer player = new SoundPlayer(Path.Combine(appPath, "nudavai.wav"));
                bool davai = false;
                napadai:
                if ((Players is Defa && Enemys is Defa) || davai) {
                    drawKorabliki();
                    player.Play();
                    Utils.DrawAtWindowCoords("Ну давай, давай, нападай!", ConsoleColor.White, 4f / 3f, 4, ConsoleColor.Black);
                    Thread.Sleep(1750);
                    Utils.DrawAtWindowCoords("Ну давай, давай, нападай!", ConsoleColor.White, 4f, 4, ConsoleColor.Black);
                    if (Console.KeyAvailable)
                    {
                        if (Console.ReadKey().Key == ConsoleKey.S)
                        {
                            isEnemyShielded = false;
                            isPlayerShielded = false;
                            player.Stop();
                        } else {
                            Thread.Sleep(8250);
                        }
                    } else {
                        Thread.Sleep(8250);
                    }

                    if (Console.KeyAvailable)
                    {
                        if (Console.ReadKey().Key == ConsoleKey.S)
                        {
                            isEnemyShielded = false;
                            isPlayerShielded = false;
                            player.Stop();
                        }
                    }
                    else {
                        goto napadai;
                    }
                } else {
                    davai = true;
                    if (Players is CivilWar || Enemys is CivilWar) goto napadai;
                    player.Play();
                    Utils.DrawAtWindowCoords("Ну давай, давай, нападай!", ConsoleColor.White, Players is Defa ? 4 : 4f/3f, 4, ConsoleColor.Black);
                    Thread.Sleep(1750);
                    player.Stop();
                    if (Players is Amogus || Enemys is Amogus) {
                        AttackWithPowerandSender(2, Players is Amogus);
                    } else if (Players is Attacko || Enemys is Attacko) {
                        AttackWithPowerandSender(0, Players is Attacko);
                    } else if (Players is Sparta || Enemys is Sparta) {
                        AttackWithPowerandSender(0, Players is Sparta);
                    }
                    isEnemyShielded = false;
                    isPlayerShielded = false;
                }
            } else if ((Players is CivilWar || Enemys is CivilWar) && (Players is Amogus || Enemys is Amogus)) { 
                if (Players is Amogus) {
                    data.PlayerHp -= data.BaseAttack * 3;
                } else { 
                    data.EnemyHp -= data.BaseAttack * 3;
                }
                if (data.EnemyHp <= 0 || data.PlayerHp <= 0) data.drawPhase = DrawPhase.END;
            } else if (Players is Dodge || Enemys is Dodge) {
                if (Players is Dodge) mule = 0;
                if (Enemys is Dodge) mulp = 0;
            } 

            if (!(Players is Defa) && !(Enemys is Defa))
            {
                if (Players is Sparta) mule *= 0.5f;
                if (Enemys is Sparta) mulp *= 0.5f;

                if (Players is Sparta) AttackWithPowerandSender(mulp*1.5f, true);
                if (Enemys is Sparta) AttackWithPowerandSender(mule*1.5f, false);
                if (Players is Attacko) AttackWithPowerandSender(mulp*3, true);
                if (Enemys is Attacko) AttackWithPowerandSender(mule*3, false);
            }
            isPlayerDodging = false;
            isEnemyDodging = false;
        }

        private static void AttackWithPowerandSender(float power, bool isPlayerSender) {
            
            if (data.drawPhase == DrawPhase.END) return; 
            bool flying = true;
            float mulx = isPlayerSender ? 4f : 4f / 3f;
            int shippos = (int)(Console.WindowWidth / (!isPlayerSender ? 4f : 4f / 3f)) - 1;
            int bulpos = (int)(Console.WindowWidth / (isPlayerSender ? 4f : 4f/3f)) - 1;
            while (flying) {
                if (isPlayerSender ? bulpos+1 < shippos : bulpos-1 > shippos) {
                    Utils.DrawAtWindowCoords("-", ConsoleColor.White, bulpos, 2, false, ConsoleColor.Black);
                    drawKorabliki();
                    bulpos += isPlayerSender ? 1 : -1;
                } else {
                    flying = false;
                    if (isPlayerSender) {
                        data.EnemyHp -= data.BaseAttack * power;
                    } else { 
                        data.PlayerHp -= data.BaseAttack * power;
                    }
                    if (data.EnemyHp <= 0 || data.PlayerHp <= 0) data.drawPhase = DrawPhase.END;
                }
                Thread.Sleep(20);
            }
            Console.Clear();
            drawHpandkorabliki();
        }

        private static void drawKorabliki() {
            Utils.DrawAtWindowCoords(Utils.korablikR, ConsoleColor.White, 4f / 3f, isEnemyDodging ? 3f : 2, isEnemyShielded ? ConsoleColor.Blue : ConsoleColor.Black);
            Utils.DrawAtWindowCoords(Utils.korablikL, ConsoleColor.White, 4f, isPlayerDodging ? 3f : 2, isPlayerShielded ? ConsoleColor.Blue : ConsoleColor.Black);
        }

        private static void drawHpandkorabliki() {
            try
            {
                string playerHpBar = string.Concat(Enumerable.Repeat("-", (int)(10f * data.PlayerHp / data.MaxHp)));
                string enemyHpBar = string.Concat(Enumerable.Repeat("-", (int)(10f * data.EnemyHp / data.MaxHp)));
                int px = (int)(Console.WindowWidth/4f) + 4 - (int)(10f * data.PlayerHp / data.MaxHp);
                int ex = (int)(Console.WindowWidth*3f/4f) - 7;

                Utils.DrawAtWindowCoords(string.Concat(Enumerable.Repeat("-", 10)), ConsoleColor.Gray, 4f / 3f, 3f / 2f, ConsoleColor.Gray);
                Utils.DrawAtWindowCoords(string.Concat(Enumerable.Repeat("-", 10)), ConsoleColor.Gray, 4f, 3f / 2f, ConsoleColor.Gray);
                Utils.DrawAtWindowCoords(enemyHpBar, ConsoleColor.Red, ex, 3f / 2f, true, ConsoleColor.Red);
                Utils.DrawAtWindowCoords(playerHpBar, ConsoleColor.Red, px, 3f / 2f, true, ConsoleColor.Red);
                Utils.DrawAtWindowCoords(data.EnemyHp.ToString() + "/" + data.MaxHp, ConsoleColor.White, 4f / 3f, 5f / 4f, ConsoleColor.Black);
                Utils.DrawAtWindowCoords(data.PlayerHp.ToString() + "/" + data.MaxHp, ConsoleColor.White, 4f, 5f / 4f, ConsoleColor.Black);
                drawKorabliki();
            }
            catch (Exception e) { }
        }
    }
}
