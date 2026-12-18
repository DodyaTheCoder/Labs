using AISLaba2._01;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Presenter
{
    public class WpfViewManager : IViewManager
    {
        private Window gameWindow;
        private Canvas gameCanvas;

        private static Dictionary<string, bool> pressed = new Dictionary<string, bool>()
        {
            { "W", false },
            { "D", false },
            { "S", false },
            { "A", false },
            { "Space", false }
        };

        public void Instantiate()
        {
            gameCanvas = new Canvas
            {
                Background = Brushes.White
            };

            gameWindow = new Window
            {
                Title = "Game",
                Content = gameCanvas,
                Width = GlobalInformation.gameWidth * 50 + 16,
                Height = GlobalInformation.gameHeight * 50 + 39,
                ResizeMode = ResizeMode.NoResize
            };

            gameWindow.Closed += (s, e) => GlobalInformation.gaming = false;
            gameWindow.KeyDown += SetDownedKeys;
            gameWindow.Show();
        }

        /// <summary>
        /// Записывание нажатых кнопок
        /// </summary>
        private static void SetDownedKeys(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.W:
                    pressed["W"] = true;
                    break;
                case Key.A:
                    pressed["A"] = true;
                    break;
                case Key.S:
                    pressed["S"] = true;
                    break;
                case Key.D:
                    pressed["D"] = true;
                    break;
                case Key.Space:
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
            gameCanvas.Children.Clear();

            for (int i = 0; i < frame.Length; i++)
            {
                if (frame[i] == 2) DrawSquare(Brushes.Green, i % GlobalInformation.gameHeight, i / GlobalInformation.gameHeight, 20, 20);
                if (frame[i] == 1) DrawSquare(Brushes.Red, i % 20, i / 20, 30, 30);
                if (frame[i] == 3) DrawSquare(Brushes.Green, i % 20, i / 20, 40, 40);
            }

            DoEvents();
        }

        /// <summary>
        /// Рисует прямоугольник wxh пикселей в точке (50*x, 50*y)
        /// </summary>
        private void DrawSquare(Brush brush, int x, int y, int w, int h)
        {
            var rect = new Rectangle
            {
                Fill = brush,
                Width = w,
                Height = h
            };

            Canvas.SetLeft(rect, 50 * x + 25 - w / 2.0);
            Canvas.SetTop(rect, 50 * y + 25 - h / 2.0);

            gameCanvas.Children.Add(rect);
        }

        /// <summary>
        /// Аналог Application.DoEvents() для WPF
        /// </summary>
        private static void DoEvents()
        {
            DispatcherFrame frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,
                new DispatcherOperationCallback(ExitFrame), frame);
            Dispatcher.PushFrame(frame);
        }

        private static object ExitFrame(object f)
        {
            ((DispatcherFrame)f).Continue = false;
            return null;
        }
    }
}
