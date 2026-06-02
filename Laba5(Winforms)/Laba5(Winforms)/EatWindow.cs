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
    public partial class EatWindow : Form
    {
        public EatWindow()
        {
            InitializeComponent();
            Init();
        }

        public void Eat(object sender, EventArgs e)
        {
            Form1 mainwnd = Application.OpenForms.OfType<Form1>().First();
            mainwnd.ChangeSaturation(GameArgs.Saturation + GameArgs.FoodGain);
            mainwnd.CheckForNextDay(1);
            GameArgs.DeleteOutInv(Items.Food, 1);
            Init();
        }

        public void Init()
        {
            

            if (!GameArgs.Inventory.ContainsKey(Items.Food))
            {
                RatioText.Text = "У вас нет рационов";
                RatioButt.Visible = false;
            }
            else if (GameArgs.Saturation == GameArgs.MaxSaturation)
            {
                RatioText.Text = $"Рационов питания: {GameArgs.Inventory[Items.Food]} ВЫ СЫТЫ";
                RatioButt.Visible = false;
            }
            else
            {
                RatioText.Text = $"Рационов питания: {GameArgs.Inventory[Items.Food]}";
                RatioButt.Click += new EventHandler(Eat);
            }
        }
    }
}
