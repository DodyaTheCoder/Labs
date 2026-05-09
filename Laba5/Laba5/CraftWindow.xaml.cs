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
    /// Логика взаимодействия для CraftWindow.xaml
    /// </summary>
    public partial class CraftWindow : Window
    {
        public CraftWindow()
        {
            InitializeComponent();
            Button myButton = new Button();
            myButton.Content = "Нажми меня";
            myButton.Height = 30;
            myButton.Margin = new Thickness(5);


            Panelya.Children.Add(myButton);
        }
    }
}
