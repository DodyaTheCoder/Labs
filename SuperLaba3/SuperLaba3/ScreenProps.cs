using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SuperLaba3
{
    internal static class ScreenProps
    {

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out int[] point);

        [StructLayout(LayoutKind.Sequential)]
        public struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetWindowRect(IntPtr hWnd, out Rect lpRect);

        public static int[] GetConsolePos()
        {
            IntPtr hWnd = GetConsoleWindow();

            if (GetWindowRect(hWnd, out Rect rect))
            {
                return new int[2] { rect.Left, rect.Top };
            }
            else
            {
                throw new Exception("ну иди нахуй");
            }
        }
    }
}
