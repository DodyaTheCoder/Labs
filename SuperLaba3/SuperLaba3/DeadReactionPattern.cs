using System;
using System.Collections.Generic;
using System.Text;

namespace SuperLaba3
{
    internal class DeadReactionPattern
    {
        public Hero Owner { get; set; }

        public DeadReactionPattern(Hero onw) { 
            Owner = onw;
        }
        public void OnDeath(Hero prey, Hero killer)
        {
            if (Renderer.RenderMsgWithCond(killer, prey, Owner, "Биба", "Боба", "Прошу прости меня...", "", "Как ты смел убить своего брата?!", true)) goto гы;
            if (Renderer.RenderMsgWithCond(killer, prey, Owner, "", "Инвалид", "...", "", "За что ты убил инвалида?")) goto гы;
            if (Renderer.RenderMsgWithCond(killer, prey, Owner, "самолёт", "башни Близнецы", "...", "...", "С новым 11-ым сентября получается", true)) goto гы;
        гы:;
        }
    }
}
