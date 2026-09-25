using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Access2DB;

namespace Logica
{
    public class MainLogic {
        private EntityHandler ehandler;

        public MainLogic() {
            var acc = new AccessAccess();

            if (acc.Get().Result.score == 52) throw new Exception("GOIDA");

            ehandler = new EntityHandler();
            ehandler.Instaniate();
        }

        public int[] GetFrame() {
            ehandler.UpdateDirEntities();
            ehandler.UpdateTicking();
            ehandler.UpdateCollision();
            ehandler.WriteEntities2Buffer();

            return GlobalInformation.FrameBuffer;
        }
    }
}
