using System;
using System.Collections.Generic;
using System.Text;

namespace SuperLaba3
{
    internal class AttackPattern
    {
        public Hero Owner { get; set; }
        public WeaponType WType { get; set; }
        public AttackPattern(WeaponType weptype) {
            WType = weptype;
        }

        public void Attack(Hero victim)
        {
            if (WType.Equals(WeaponType.MagicStaff))
            {
                Thread.Sleep(500);
                Renderer.ReRenderWeapon(Owner, 0, -1);
                Thread.Sleep(500);
                Renderer.ReRenderWeapon(Owner, 0, 1);

                victim.Hurt(Owner, GameData.BaseDamage, victim.IsShielded ? 75 : 50);
                Renderer.RenderHealth(victim, Console.WindowWidth / 2, 0);
            }
            else if (WType.Equals(WeaponType.Shield) && !victim.IsShielded)
            {
                victim.IsShielded = true;
                victim.ShieldBro = Owner;
                Owner.Shieldin = true;
                Renderer.RenderCharacter(Owner, true);
                Owner.RPos[0] = victim.RPos[0] + 2 * victim.WeaponOffset[0];
                Owner.RPos[1] = victim.RPos[1];
                Renderer.RenderCharacter(Owner);
                Renderer.RenderCharacter(victim);
                GameData.IsSelectingForShielding = false;
                GameData.SelectedEnemy = GameData.Enemies[0];
            }
            else if (WType.Equals(WeaponType.Sword))
            {
                Renderer.RenderCharacter(Owner, true);
                if (victim.IsShielded)
                {
                    Owner.RPos[0] = victim.ShieldBro.RPos[0] + 3 * victim.ShieldBro.WeaponOffset[0];
                    Owner.RPos[1] = victim.ShieldBro.RPos[1];
                }
                else
                {
                    Owner.RPos[0] = victim.RPos[0] + (victim.IsShielded ? 5 : 3) * victim.WeaponOffset[0];
                    Owner.RPos[1] = victim.RPos[1];
                }
                Renderer.RenderCharacter(Owner);

                Thread.Sleep(500);
                Renderer.ReRenderWeapon(Owner, 0, -1);
                Thread.Sleep(500);
                Renderer.ReRenderWeapon(Owner, 0, 1);
                if (victim.IsShielded) victim.ShieldBro.Hurt(Owner, GameData.BaseDamage, 0); else victim.Hurt(Owner, GameData.BaseDamage, 0);
                Renderer.RenderHealth(victim, Console.WindowWidth / 2, 0);
                Thread.Sleep(500);

                Renderer.RenderCharacter(Owner, true);
                Owner.ResetPos();
                Renderer.RenderCharacter(Owner);
            }
            GameData.IsSelectingEnemy = false;
        }
    }
}
