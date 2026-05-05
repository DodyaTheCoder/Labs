using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Laba5
{
    /// <summary>
    /// Логика взаимодействия для EatWindow.xaml
    /// </summary>
    public partial class EatWindow : Window
    {
        public EatWindow()
        {
            InitializeComponent();
            Init();
        }

        public void Eat(object sender, RoutedEventArgs e) { 
            var mainwnd = (MainWindow)Application.Current.MainWindow;
            mainwnd.ChangeSaturation(GameArgs.Saturation + GameArgs.FoodGain);
            mainwnd.CheckForNextDay(1);
            GameArgs.DeleteOutInv(Items.Food, 1);
            Init();
        }

        public void Init() { 
            if (!GameArgs.Inventory.ContainsKey(Items.Food)) {
                RatioText.Text = "У вас нет рационов";
                RatioImage.Visibility = Visibility.Collapsed;
                RatioButt.Visibility = Visibility.Collapsed;
            } else if (GameArgs.Saturation == GameArgs.MaxSaturation) {
                RatioText.Text = $"Рационов питания: {GameArgs.Inventory[Items.Food]} ВЫ СЫТЫ";
                RatioButt.Visibility = Visibility.Collapsed;
            } else { 
                RatioText.Text = $"Рационов питания: {GameArgs.Inventory[Items.Food]}";
            }
        }
    }
}
