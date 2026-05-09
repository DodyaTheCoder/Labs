using Laba5;

namespace Laba5_Winforms_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Init();
        }

        public void GoEat(object sender, EventArgs e)
        {
            EatWindow newwinda = new();
            newwinda.ShowDialog();
        }

        public void GoSkipDay(object sender, EventArgs e)
        {
            CheckForNextDay(16);
        }

        public void GoCraft(object sender, EventArgs e)
        {
            CraftWindow newwinda = new();
            newwinda.ShowDialog();
        }

        public void GoFindSmfg(object sender, EventArgs e)
        {
            FindWindow newwinda = new();
            newwinda.ShowDialog();
        }

        public void EndGame(bool IsW)
        {
            if (IsW)
            {
                MessageBox.Show("Вы выжили!");
            }
            else
            {
                MessageBox.Show("Вы померли...");
            }
            Environment.Exit(52);
        }

        public void ChangeHoursLeft(int newhours)
        {
            HoursLText.Text = "Доступные Часы: " + newhours;
            HoursLBar.Value = newhours;
            GameArgs.HoursLeft = newhours;
        }

        public void ChangeSaturation(int newsaturation)
        {
            if (newsaturation >= GameArgs.MaxSaturation) newsaturation = GameArgs.MaxSaturation;

            SatText.Text = "Сытость: " + newsaturation;
            SatBar.Value = newsaturation;
            GameArgs.Saturation = newsaturation;

            if (GameArgs.Saturation <= 0)
            {
                EndGame(false);
            }
        }

        public void CheckForNextDay(int hoursm)
        {
            if (hoursm >= GameArgs.HoursLeft)
            {
                ChangeHoursLeft(16);
                ChangeSaturation(GameArgs.Saturation - GameArgs.SaturationMinus);
            }
            else
            {
                ChangeHoursLeft(16 - hoursm);
            }
        }

        public void Init()
        {
            ChangeHoursLeft(16);
            ChangeSaturation(GameArgs.MaxSaturation);
        }
    }
}
