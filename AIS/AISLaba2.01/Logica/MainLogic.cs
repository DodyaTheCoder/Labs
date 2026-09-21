using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class MainLogic {
        private EntityHandler ehandler;

        public MainLogic() { 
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
