using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Laba5
{
    public enum Items { IronOre, Silicium, CopperOre, Sand, Plant, IronIngot, PureSi, CopperIngot, Glass, Food }

    internal static class GameArgs
    {
        public static Random rnd = new Random();

        public static int FoodGain { get; private set; } = 30;
        public static int MaxSaturation { get; set; } = 75;
        public static int SaturationMinus { get; set; } = 15;

        public static bool IsGaming = true;
        public static int HoursLeft { get; set; }
        public static int Saturation { get; set; }

        public static Dictionary<Items, int> Inventory = new Dictionary<Items, int>() {};

        public static void PutInInventory(Items item, int amount) {
            if (Inventory.ContainsKey(item)) { 
                Inventory[item] += amount;
            } else {
                Inventory.Add(item, amount);
            }
            MessageBox.Show($"Вы получили {Trans[item]} в размере: {amount}");
        }

        public static void DeleteOutInv(Items item, int amount) {
            if (Inventory[item] > amount) { 
                Inventory[item] -= amount;
            } else {
                Inventory.Remove(item);
            } 
        }

        public static Dictionary<Items, string> Trans = new Dictionary<Items, string>() { 
            { Items.IronOre, "Железная Руда" },
            { Items.Silicium, "Кремень" },
            { Items.CopperOre, "Медная Руда" },
            { Items.Sand, "Песок" },
            { Items.Plant, "Растение" },
            { Items.IronIngot, "Железный Слиток" },
            { Items.PureSi, "Чистый Кремний" },
            { Items.CopperIngot, "Медный Слиток" },
            { Items.Glass, "Стекло" },
            { Items.Food, "Еда" }
        };
    }
}
