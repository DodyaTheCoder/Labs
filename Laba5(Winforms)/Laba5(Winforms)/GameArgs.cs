using Laba5_Winforms_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Laba5
{
    public enum Items { IronOre, Silicium, CopperOre, Sand, Plant, IronIngot, PureSi, CopperIngot, Glass, Food, IronPlate, Comp, CuWire, Opt, Elec, Motor, Computer, Screen, Engine, RepairShip }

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

        public static List<Reccipe> Recipes = new List<Reccipe>() {
            new(Items.Plant, 2, ( Items.Sand, 1 ), ( Items.Plant, 1 )),
            new(Items.IronIngot, 1, ( Items.IronOre, 1 )),
            new(Items.CopperIngot, 1, ( Items.CopperOre, 2 )),
            new(Items.PureSi, 1, ( Items.Silicium, 4 )),
            new(Items.Glass, 1, ( Items.Sand, 5 )),
            new(Items.Food, 1, ( Items.Plant, 3 )),

            new(Items.IronPlate, 1, ( Items.IronIngot, 2 )),
            new(Items.Comp, 3, ( Items.IronIngot, 2 )),
            new(Items.CuWire, 4, ( Items.CopperIngot, 1 )),
            new(Items.Opt, 6, ( Items.PureSi, 1 )),

            new(Items.Elec, 1, ( Items.PureSi, 1 ), ( Items.CuWire, 2 ), ( Items.Opt, 1 )),
            new(Items.Motor, 1, ( Items.IronPlate, 1 ), ( Items.Comp, 2 ), ( Items.CuWire, 3 ), ( Items.Elec, 1 )),
            new(Items.Computer, 1, ( Items.IronPlate, 3 ), ( Items.Comp, 2 ), ( Items.CuWire, 5 ), ( Items.Opt, 2 ), ( Items.Elec, 4 )),
            new(Items.Screen, 1, ( Items.Glass, 2 ), ( Items.IronPlate, 1 ), ( Items.Comp, 1 ), ( Items.CuWire, 2 ), ( Items.Opt, 1 ), ( Items.Elec, 1 )),
            new(Items.Engine, 1, ( Items.IronPlate, 5 ), ( Items.Comp, 8 ), ( Items.CuWire, 2 ), ( Items.Opt, 1 ), ( Items.Elec, 1 ), ( Items.Motor, 4 )),
            new(Items.RepairShip, 1, ( Items.IronPlate, 5 ), ( Items.Comp, 8 ), ( Items.CuWire, 6 ), ( Items.Opt, 5 ), ( Items.Computer, 1 ), ( Items.Elec, 4 ), ( Items.Screen, 2 ), ( Items.Engine, 1 )),
        };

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
            { Items.Food, "Еда" },
            { Items.IronPlate, "Железная Пластина" },
            { Items.Comp, "Комплект Металлических компонентов" },
            { Items.CuWire, "Медный Провод" },
            { Items.Opt, "Оптическое Волокно" },
            { Items.Elec, "Электроника" },
            { Items.Motor, "Мотор" },
            { Items.Computer, "Системный Блок Компьютера" },
            { Items.Screen, "Экран Вывода" },
            { Items.Engine, "Двигатель" },
            { Items.RepairShip, "Починить Кораблик" }
        };
    }
}
