using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface ITickng {
        /// <summary>
        /// Вызывается в момент каждого тика
        /// </summary>
        void Tick();
    }
}
