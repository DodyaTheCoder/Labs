using System;
using System.Collections.Generic;
using System.Text;

namespace Laba4
{
    internal class ItemStack
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
        public bool IsFood { get; set; }
        public int SaturationRes { get; set; }

        public ItemStack(string name, int count, int saturationres = 0) { 
            Name = name;
            Count = count;
            IsFood = saturationres != 0;
            SaturationRes = saturationres;
        }

        public static bool operator ==(ItemStack left, ItemStack right) {
            return left.Name == right.Name;
        }

        public static bool operator !=(ItemStack left, ItemStack right) {
            return left.Name != right.Name;
        }

        public override bool Equals(object? obj)
        {
            if (obj != null && obj is ItemStack && (ItemStack)obj == this) return true;
            return false;
        }
    }
}
