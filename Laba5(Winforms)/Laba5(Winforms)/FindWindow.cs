using Laba5;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Laba5_Winforms_
{
    public partial class FindWindow : Form
    {
        public FindWindow()
        {
            InitializeComponent();
        }

        public void FindIron(object sender, EventArgs e)
        {
            Form1 mainwnd = Application.OpenForms.OfType<Form1>().First();
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.IronOre, GameArgs.rnd.Next(2, 7));
            Close();
        }

        public void FindSi(object sender, EventArgs e)
        {
            Form1 mainwnd = Application.OpenForms.OfType<Form1>().First();
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.Silicium, GameArgs.rnd.Next(1, 5));
            Close();
        }

        public void FindCopper(object sender, EventArgs e)
        {
            Form1 mainwnd = Application.OpenForms.OfType<Form1>().First();
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.CopperOre, GameArgs.rnd.Next(0, 4));
            Close();
        }

        public void FindSand(object sender, EventArgs e)
        {
            Form1 mainwnd = Application.OpenForms.OfType<Form1>().First();
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.Sand, GameArgs.rnd.Next(4, 10));
            Close();
        }

        public void FindPlant(object sender, EventArgs e)
        {
            Form1 mainwnd = Application.OpenForms.OfType<Form1>().First();
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.Plant, GameArgs.rnd.Next(2, 8));
            Close();
        }
    }
}
