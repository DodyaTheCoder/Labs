using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Laba4
{
    internal static class GameLogic
    {
        public static void MainCycle() {
            EnterHandler.EnterEvent += ChooseOption;
        cycling:
            if (GameData.Saturation <= 0) EndGame(true);
            Renderer.Clear();

            switch(GameData.GameStage) {
                case "Main":MainScreen(); break;
                case "Inventory":InventoryScreen(); break;
                case "Searching":SearchingScreen(); break;
                case "Crafting":CraftingScreen(); break;
            }
            Renderer.RenderHUD();
            if (GameData.Saturation <= 15) Renderer.RenderLowSMsg();
            HandleKeys();
            GameData.ButtCounter = 0;
            goto cycling;
        }

        public static void MainScreen() {
            Renderer.RenderMainMenu();
        }

        public static void InventoryScreen() {
            Renderer.RenderInventory();
        }

        public static void SearchingScreen() {
            Renderer.RenderSearching();
        }
        
        public static void CraftingScreen() {
            Renderer.RenderCrafting();
        }

        public static void HandleKeys() {
            ConsoleKey pressed = Console.ReadKey().Key;

            switch (pressed) {
                case ConsoleKey.Escape:Environment.Exit(52); break;
                case ConsoleKey.DownArrow:NextButt(); break;
                case ConsoleKey.UpArrow:PrevButt(); break;
                case ConsoleKey.Enter:EnterHandler.Invoke(); break;
                case ConsoleKey.Q:QHandler.Invoke(); GameData.ButtCounter=0; break;
            }
        }

        public static void NextButt() {
            if (GameData.ChoosedButton >= GameData.ButtCounter-1) GameData.ChoosedButton = 0;
            else GameData.ChoosedButton++;
        }

        public static void PrevButt() { 
            if (GameData.ChoosedButton <= 0) GameData.ChoosedButton = GameData.ButtCounter-1;
            else GameData.ChoosedButton--;
        }

        public static void EndGame(bool islose) { 
            string text = islose ? "вы умерли" : "вы выжили";
            Console.Clear();
            Console.SetCursorPosition(Console.WindowWidth/2 - text.Length/2, Console.WindowHeight/2);
            Console.WriteLine($"Игра окончена, {text}");
            Environment.Exit(52);
        }

        public static bool DecreaseHours(int amount) { 
            if (GameData.HoursLeft > amount) {
                GameData.HoursLeft -= amount;
                return true;
            }
            return false;
        }

        public static void ChooseOption() {
            switch (GameData.ChoosedButton) {
                case 0: GameData.GameStage = "Inventory"; EnterHandler.EnterEvent += GameData.PlayerItems.Count > 0 ? Eat : null; break;
                case 1: GameData.GameStage = "Crafting";  EnterHandler.EnterEvent += Craft; break;
                case 2: GameData.GameStage = "Searching"; EnterHandler.EnterEvent += GoFind; break;
                case 3: GameData.HoursLeft = 16; GameData.Saturation -= 15; break;
            }
            if (GameData.ChoosedButton != 3) QHandler.QEvent += GoToMain;
        }

        public static void Eat() {
            ItemStack choosed = GameData.PlayerItems[GameData.ChoosedButton];
            if (choosed.IsFood && DecreaseHours(1)) {
                GameData.Saturation += choosed.SaturationRes;

                if (choosed.Count >= 2) {
                    GameData.PlayerItems[GameData.ChoosedButton].Count -= 1;
                } else {
                    GameData.PlayerItems = GameData.PlayerItems.Where(item => item != choosed).ToList();
                    GameData.ChoosedButton = 0;
                }
            }
        }

        public static void GoFind() { 
            switch(GameData.ChoosedButton) {
                case 0:AddToPlayerInventory("Железная Руда", GameData.rnd.Next(2,7)); break;
                case 1: AddToPlayerInventory("Медная Руда", GameData.rnd.Next(1, 5)); break;
                case 2: AddToPlayerInventory("Кремниевый Кластер", GameData.rnd.Next(0, 4)); break;
                case 3: AddToPlayerInventory("Песок", GameData.rnd.Next(4, 10)); break;
                case 4: AddToPlayerInventory("Растение", GameData.rnd.Next(2, 8)); break;
            }
            GameData.HoursLeft = 16; GameData.Saturation -= 15;
            GoToMain();
        }

        public static void Craft() { 
            
        }

        public static void AddToPlayerInventory(string itemname, int amount, int saturation = 0) { 
            if (GameData.PlayerItems.All(item => item.Name != itemname)) GameData.PlayerItems.Add(new ItemStack(itemname, amount, saturation));
            else GameData.PlayerItems[GameData.PlayerItems.IndexOf(new ItemStack(itemname, amount, saturation))].Count += amount;
        }

        public static void GoToMain() {
            GameData.GameStage = "Main";
            EnterHandler.EnterEvent += ChooseOption;
        }

        public static void GoToCrafting() {
            GameData.GameStage = "Crafting";
            EnterHandler.EnterEvent += Craft;
        }
    }
}
