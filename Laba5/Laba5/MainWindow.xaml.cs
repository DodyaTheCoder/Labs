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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Laba5
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void GoingInventory(object sender, RoutedEventArgs e) { 
        }

        public void GoingFind(object sender, RoutedEventArgs e) { 
        }

        public void GoingSkip(object sender, RoutedEventArgs e) { 
        }

        public void GoingCraft(object sender, RoutedEventArgs e) { 
        }

        public void OnSizeChange(object sender, SizeChangedEventArgs e) {
            InvTranslate.Y = e.NewSize.Height - 4*InButt.ActualHeight;
            InvTranslate.X = e.NewSize.Width/2 - InButt.ActualWidth/2;

            FindTranslate.Y = 3*e.NewSize.Height/4 - FindButt.ActualHeight;
            FindTranslate.X = e.NewSize.Width/4 - FindButt.ActualWidth/2;

            SkipTranslate.Y = 3*e.NewSize.Height/4 - SkipButt.ActualHeight;
            SkipTranslate.X = e.NewSize.Width/2 - SkipButt.ActualWidth/2;

            CraftTranslate.Y = 3*e.NewSize.Height/4 - CraftButt.ActualHeight;
            CraftTranslate.X = e.NewSize.Width*3/4 - CraftButt.ActualWidth/2;
        }
    }
}
