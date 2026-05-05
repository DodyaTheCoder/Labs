using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SuperLaba3
{
    public enum WeaponType { Shield, MagicStaff, Sword }

    internal class Hero
    {
        public double MaxHealth { get; private set; }
        public double Health { get; set; }
        public AttackPattern APattern { get; private set; }
        public DeadReactionPattern DRPattern { get; private set; }
        public string Name { get; private set; }
        public bool IsAlly { get; private set; }
        public int ListPos { get; set; }
        public bool IsShielded { get; set; }
        public Hero ShieldBro { get; set; }
        public int[] RPos { get; set; } = new int[2];
        public bool Shieldin { get; set; }
        public int[] WeaponOffset { get; set; } = new int[2] { 0,0 };
        Random rnd = new Random();

        

        public Hero(string name, uint max, AttackPattern apattern, bool isally, int listpos) { 
            SubscribeEvents();
            Name = name;
            MaxHealth = max;
            Health = max;
            APattern = apattern;
            APattern.Owner = this;
            DRPattern = new(this);

            IsAlly = isally;
            ListPos = listpos;
            WeaponOffset[0] = isally ? 2 : -2;
        }

        public void ResetPos() {
            int vari = (Console.WindowHeight) - 1;
            double fig = IsAlly ? (double)(this.ListPos + 1) / (double)(GameData.Heroes.Length + 1) : (double)(this.ListPos + 1) / (double)(GameData.Enemies.Length + 1);
            int x = (int)((Console.WindowHeight + (2D / (double)(2 - (Console.WindowHeight - 1))) * Math.Pow(vari - 2 * vari * (fig), 2) + vari) / 1.5D);
            int y = (int)(vari * fig);
            if (fig > 1) throw new Exception();

            RPos[0] = IsAlly ? x : Console.WindowWidth - x;
            RPos[1] = y;
        }

        public void Hurt(Hero damager, double damage, int missprob = 0) {
            if (APattern.WType == WeaponType.Shield) damage *= 0.5;
            if (rnd.Next(0,101) >= missprob) { 
                if (Health <= damage) {
                    UnsubscribeEvents();

                    GameData.DeleteCharacter(ListPos, IsAlly);
                    Console.Clear();
                    Renderer.RenderEveryone();
                    EventHandler.InvokeDeath(this, damager);
                    GameData.IsSelectingEnemy = false;  
                    if (this == GameData.SelectedHero) GameLogic.SetNextSelected();
                } else{
                    Health -= damage;
                    Renderer.RenderCharacter(this, false, ConsoleColor.DarkYellow);
                }
            } else { 
                EventHandler.InvokeMissEvent(damager, this);
            }
        }

        public void Say(string msg) {
            Renderer.RenderCharacter(this, false, ConsoleColor.Magenta);
            Renderer.RenderMsgOf(this, msg);
        }

        public void OnDeath(Hero prey, Hero killer) { 
            DRPattern.OnDeath(prey, killer);
        }

        public void OnMiss(Hero misser, Hero attacked) {
            if (Renderer.RenderMsgWithCond(misser, attacked, this, "Снайпер", "", "...", "Ты реально снайпер?", "Ты реально снайпер?")) goto гы;
            if (Renderer.RenderMsgWithCond(misser, attacked, this, "Данте", "Вергилий", "...", "Тебе нужно больше тренироваться", "...")) goto гы;
            if (Renderer.RenderMsgWithCond(misser, attacked, this, "", "Инвалид", "...", "...", "Ты реально промазал по инвалиду?")) goto гы;
        гы:;
        }

        public void SubscribeEvents() {
            EventHandler.DeathEvent += OnDeath;
            EventHandler.MissEvent += OnMiss;
        }

        private void UnsubscribeEvents() {
            EventHandler.DeathEvent -= OnDeath;
            EventHandler.MissEvent -= OnMiss;
        }
    }
}
