using System;
using System.Collections.Generic;
using System.Text;

namespace Laba4
{
    internal class Recipe
    {
        public List<ItemStack> Ingredients = [];
        public ItemStack Result;
        public int WastedHours;

        public Recipe(List<ItemStack> dic, ItemStack result, int wastedhours) { 
            Ingredients = dic;
            Result = result;
            WastedHours = wastedhours;
        }               

        public bool IsEnoughMaterials() {
            if (Ingredients.All(item => GameData.PlayerItems.Contains(item) && GameData.PlayerItems[GameData.PlayerItems.IndexOf(item)].Count >= item.Count)) {
                return true;
            }
            return false;
        }
    }
}
