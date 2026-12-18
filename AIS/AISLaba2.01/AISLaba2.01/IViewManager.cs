using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AISLaba2._01
{
    public interface IViewManager
    {
        /// <summary>
        /// Выводит кадр на экран
        /// </summary>
        /// <param name="frame">Массив интов отвечающий за то, что находится в каждом тайле игры</param>
        void DrawFrame(int[] frame);
        /// <summary>
        /// Проверяет нажатие кнопок
        /// </summary>
        void HandleKeys(Dictionary<string, Action> keys);
        /// <summary>
        /// Выполняет подготовку вьюхи, если необходимо
        /// </summary>
        void Instantiate();
    }
}
