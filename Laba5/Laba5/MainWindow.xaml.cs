using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
            Init();
        }

        private void ParentGrid_SizeChanged(object sender, SizeChangedEventArgs e) {
            RenderArgs.MainWidth = (int)e.NewSize.Width;
            RenderArgs.MainHeight = (int)e.NewSize.Height;
        }

        public void GoEat(object sender, RoutedEventArgs e) { }

        public void GoSkipDay(object sender, RoutedEventArgs e) {
            CheckForNextDay(16);
        }
    
        public void GoCraft(object sender, RoutedEventArgs e) { ChangeSaturation(GameArgs.Saturation-10); }

        public void GoFindSmfg(object sender, RoutedEventArgs e) { 
            FindWindow newwinda = new FindWindow();
            newwinda.ShowDialog();
        }
    
        public void EndGame(bool IsW) { 

        }

        public void ChangeHoursLeft(int newhours) {
            HoursLText.Text = "Доступные Часы: " + newhours;
            HoursLBar.Value = newhours;
            GameArgs.HoursLeft = newhours;
        }

        public void ChangeSaturation(int newsaturation) {
            SatText.Text = "Сытость: " + newsaturation;
            SatBar.Value = newsaturation;
            GameArgs.Saturation = newsaturation;

            if (GameArgs.Saturation <= 0) {
                EndGame(false);
            }
        }

        public void CheckForNextDay(int hoursm) { 
            if (hoursm >= GameArgs.HoursLeft) {
                ChangeHoursLeft(16);
                ChangeSaturation(GameArgs.Saturation - GameArgs.SaturationMinus);
            } else {
                ChangeHoursLeft(16 - hoursm);
            }
        }

        public void Init() {
            ChangeHoursLeft(16);
            ChangeSaturation(75);
        }
    }
}
