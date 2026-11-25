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
        /// Подписывает метод отрисовки на событие отрисовки
        /// </summary>
        /// <param name="drawmeth">метод, который будет подписан</param>
        void SubscribeDraw(Action<int[]> drawmeth);
        /// <summary>
        /// Подписывает метод считывания нажатий на событие считывания нажатий
        /// </summary>
        /// <param name="han">метод, который будет подписан</param>
        void SubscribeHandleKeys(Action<Dictionary<string, Action>> han);
        
        /// <summary>
        /// начинает основной цикл игры
        /// </summary>
        void StartGame();
    }
}
