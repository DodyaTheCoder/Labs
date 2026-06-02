using Laba5;
using System;
using System.Collections.Generic;
using System.Text;

namespace Laba5_Winforms_
{
    internal class Reccipe
    {
        public Items OutI;
        public int OutC;
        public Dictionary<Items, int> Ings = new Dictionary<Items, int>() { };

        public Reccipe(Items item, int cou, params (Items huck, int cunt)[] pairs) {
            foreach (var pair in pairs) {
                Ings.Add(pair.huck, pair.cunt);
            }
            OutI = item;
            OutC = cou;
        }    

        public bool IsCraftable() {
            foreach (var ing in Ings) { 
                if (!GameArgs.Inventory.ContainsKey(ing.Key) || GameArgs.Inventory[ing.Key] < ing.Value) {
                    return false;
                }
            }
            return true;
        }

        public void Craft(object sender, EventArgs e) {
            if (IsCraftable()) { 
                foreach (var ing in Ings) {
                    GameArgs.DeleteOutInv(ing.Key, ing.Value);
                }
                GameArgs.PutInInventory(OutI, OutC);
                var craftwnd = Application.OpenForms.OfType<CraftWindow>().First();
                craftwnd.Close();
            }
        }
    }
}
