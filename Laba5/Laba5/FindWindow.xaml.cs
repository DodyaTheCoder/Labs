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
    /// Логика взаимодействия для FindWindow.xaml
    /// </summary>
    public partial class FindWindow : Window
    {
        public FindWindow()
        {
            InitializeComponent();
        }

        public void FindIron(object sender, RoutedEventArgs e) {
            var mainwnd = (MainWindow)Application.Current.MainWindow;
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.IronOre, GameArgs.rnd.Next(2, 7));
            Close();
        }

        public void FindSi(object sender, RoutedEventArgs e) {
            var mainwnd = (MainWindow)Application.Current.MainWindow;
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.Silicium, GameArgs.rnd.Next(1, 5));
            Close();
        }

        public void FindCopper(object sender, RoutedEventArgs e) {
            var mainwnd = (MainWindow)Application.Current.MainWindow;
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.CopperOre, GameArgs.rnd.Next(0, 4));
            Close();
        }

        public void FindSand(object sender, RoutedEventArgs e) {
            var mainwnd = (MainWindow)Application.Current.MainWindow;
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.Sand, GameArgs.rnd.Next(4, 10));
            Close();
        }

        public void FindPlant(object sender, RoutedEventArgs e) {
            var mainwnd = (MainWindow)Application.Current.MainWindow;
            mainwnd.CheckForNextDay(16);
            GameArgs.PutInInventory(Items.Plant, GameArgs.rnd.Next(2, 8));
            Close();
        }
    }
}
