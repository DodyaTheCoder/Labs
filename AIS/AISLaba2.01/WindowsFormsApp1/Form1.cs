using Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public MainLogic logic { get; set; }
        private Timer gTimer;
        private InputHandler han;

        public Form1()
        {
            InitializeComponent();
            ClientSize = new Size(GlobalInformation.gameWidth*50, GlobalInformation.gameHeight*50);
            logic = new MainLogic();
            han = new InputHandler();

            DoubleBuffered = true;

            gTimer = new Timer();
            gTimer.Interval = 250;
            gTimer.Tick += GTimer_Tick;
            gTimer.Start();

            Paint += Form1_Paint;
            KeyDown += Form1_KeyDown;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (GlobalInformation.gaming == false) { Close(); }
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            int[] frame = logic.GetFrame();
            for (int i = 0; i < frame.Length; i++)
            {
                if (frame[i] == 2) DrawSquare(Color.Green, g, i % GlobalInformation.gameHeight, i / GlobalInformation.gameHeight, 20, 20);
                if (frame[i] == 1) DrawSquare(Color.Red, g, i % 20, i / 20, 30, 30);
                if (frame[i] == 3) DrawSquare(Color.Green, g, i % 20, i / 20, 40, 40);
            }
        }

        private void DrawSquare(Color col, Graphics g, int x, int y, int w, int h)
        {
            using (Brush b = new SolidBrush(col))
            {
                g.FillRectangle(b, 50 * x + 25 - w / 2, 50 * y + 25 - h / 2, w, h);
            }
        }

        private void GTimer_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                    han.key["up"].Invoke();
                    break;
                case Keys.A:
                    han.key["left"].Invoke();
                    break;
                case Keys.S:
                    han.key["down"].Invoke();
                    break;
                case Keys.D:
                    han.key["right"].Invoke();
                    break;
                case Keys.Space:
                    han.key["space"].Invoke();
                    break;
            }
        }
    }
}
