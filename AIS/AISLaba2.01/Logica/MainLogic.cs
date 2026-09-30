using BDAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class MainLogic {
        private EntityHandler _ehandler;
        private Access2Postgre _dbacc;

        public MainLogic() {
            _dbacc = new Access2Postgre();
            _dbacc.Insert(42, 52, 67, 69);

            _ehandler = new EntityHandler();
            _ehandler.Instaniate();
        }

        /// <summary>
        /// Возвращает следующий кадр игры в виде буффера
        /// </summary>
        /// <returns>Возвращает буффер</returns>
        public int[] GetFrame() {
            _ehandler.UpdateDirEntities();
            _ehandler.UpdateTicking();
            _ehandler.UpdateCollision();
            _ehandler.WriteEntities2Buffer();

            return GlobalInformation.FrameBuffer;
        }
    }
}
