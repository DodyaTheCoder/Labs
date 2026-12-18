using AISLaba2._01;
using Logica;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class WinFormsViewManager : IViewManager
    {
        private Form gameForm;
        private static Dictionary<string, bool> pressed = new Dictionary<string, bool>() {
            { "W", false },
            { "D", false },
            { "S", false },
            { "A", false },
            { "Space", false }
        };
        public void Instantiate() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            gameForm = new Form();
            gameForm.Show();
            gameForm.FormClosed += (s, e) => GlobalInformation.gaming = false;
            gameForm.KeyDown += SetDownedKeys;
            gameForm.Size = new Size(GlobalInformation.gameWidth * 50, GlobalInformation.gameHeight * 50);

        }

        /// <summary>
        /// Записывание нажатых кнопок
        /// </summary>
        private static void SetDownedKeys(object s, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                    pressed["W"] = true;
                    break;
                case Keys.A:
                    pressed["A"] = true;
                    break;
                case Keys.S:
                    pressed["S"] = true;
                    break;
                case Keys.D:
                    pressed["D"] = true;
                    break;
                case Keys.Space:
                    pressed["Space"] = true;
                    break;
            }
        }

        
        public void HandleKeys(Dictionary<string, Action> keys)
        {

            if (pressed["W"]) { keys["up"].Invoke(); pressed["W"] = false; }
            if (pressed["S"]) { keys["down"].Invoke(); pressed["S"] = false; }
            if (pressed["D"]) { keys["right"].Invoke(); pressed["D"] = false; }
            if (pressed["A"]) { keys["left"].Invoke(); pressed["A"] = false; }
            if (pressed["Space"]) { keys["space"].Invoke(); pressed["Space"] = false; }
        }

        public void DrawFrame(int[] frame)
        {
            using (Graphics g = gameForm.CreateGraphics())
            {
                g.Clear(Color.White);
                for (int i = 0; i < frame.Length; i++)
                {
                    if (frame[i] == 2) DrawSquare(Color.Green, g, i % GlobalInformation.gameHeight, i / GlobalInformation.gameHeight, 20, 20);
                    if (frame[i] == 1) DrawSquare(Color.Red, g, i % 20, i / 20, 30, 30);
                    if (frame[i] == 3) DrawSquare(Color.Green, g, i % 20, i / 20, 40, 40);
                }
                Application.DoEvents();
            }
        }
        
        /// <summary>
        /// Рисует прямоугольник wxh пикселей в точке (50*x,50*y)
        /// </summary>
        /// <param name="col">Цвет прямоугольника</param>
        /// <param name="g">Графика, которая будет выводить прямоугольник на экран</param>
        /// <param name="x">координата x пиксель/50</param>
        /// <param name="y">координата y пиксель/50</param>
        /// <param name="w">ширина прямоугольника/2 в пикселях</param>
        /// <param name="h">высота прямоугольника/2 в пикселях</param>
        private static void DrawSquare(Color col, Graphics g, int x, int y, int w, int h)
        {
            using (Brush b = new SolidBrush(col))
            {
                g.FillRectangle(b, 50 * x + 25 - w / 2, 50 * y + 25 - h / 2, w, h);
            }
        }
    }
}
