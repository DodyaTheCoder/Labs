using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperLaba3
{
    internal static class EventHandler
    {
        public delegate void Delya(Hero prey, Hero killer);
        public static event Delya DeathEvent;
        public static event Delya MissEvent;

        public static void InvokeDeath(Hero prey, Hero killer) { 
            DeathEvent.Invoke(prey, killer);
        }

        public static void InvokeMissEvent(Hero misser, Hero attacked) {
            MissEvent.Invoke(misser, attacked);
        }
    }
}
