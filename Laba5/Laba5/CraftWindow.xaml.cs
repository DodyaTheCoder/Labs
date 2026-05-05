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

            // 2. Обращаемся к StackPanel по имени (допустим, в XAML у него Name="MyStackPanel")
            // и добавляем кнопку в список его дочерних элементов
            Panelya.Children.Add(myButton);
        }
    }
}
