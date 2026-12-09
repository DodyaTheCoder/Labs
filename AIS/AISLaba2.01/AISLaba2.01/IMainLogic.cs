using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adaptive
{
    public interface IMainLogic
    {
        
        /// <summary>
        /// Начинает основной цикл игры
        /// </summary>
        /// <param name="notyfier">Метод выполняющий отрисовку и считывание нажатий каждый кадр</param>
        void StartGame(Action<int[], Dictionary<string, Action>> notyfier);
    }
}
