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

        public void GoEat(object sender, RoutedEventArgs e) {
            EatWindow newwinda = new EatWindow();
            newwinda.ShowDialog();
        }

        public void GoSkipDay(object sender, RoutedEventArgs e) {
            CheckForNextDay(16);
        }
    
        public void GoCraft(object sender, RoutedEventArgs e) { 
            CraftWindow newwinda = new CraftWindow();
            newwinda.ShowDialog();
        }

        public void GoFindSmfg(object sender, RoutedEventArgs e) { 
            FindWindow newwinda = new FindWindow();
            newwinda.ShowDialog();
        }
    
        public void EndGame(bool IsW) {
            if (IsW) {
                MessageBox.Show("Вы выжили!");
            } else {
                MessageBox.Show("Вы померли...");
            }
            Environment.Exit(52);
        }

        public void ChangeHoursLeft(int newhours) {
            HoursLText.Text = "Доступные Часы: " + newhours;
            HoursLBar.Value = newhours;
            GameArgs.HoursLeft = newhours;
        }

        public void ChangeSaturation(int newsaturation) {
            if (newsaturation >= GameArgs.MaxSaturation) newsaturation = GameArgs.MaxSaturation;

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
            ChangeSaturation(GameArgs.MaxSaturation);
        }
    }
}
