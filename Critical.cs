using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public class Critical
    {
        private float critChance;
        private float critDamage;

        public float CritChance
        {
            get{return critChance;}
            set
            {
                if(value >= 5)
                {
                    critChance = value;
                }
                else
                {
                    critChance = 5;
                }
            }
        }
        public float CritDamage
        {
            get{return critDamage;}
            set
            {
                if(value >= 50)
                {
                    critDamage = value;
                }
                else
                {
                    critDamage = 50;
                }
            }
        }
        public Critical(float critChance, float critDamage)
        {
            if(critChance < 5)
            {
                this.critChance = 5;
            }
            else
            {
                this.critChance = critChance;  
            }

            if(critDamage < 50)
            {
                this.critDamage = 50;
            }
            else
            {
                this.critDamage = critDamage;
            }
        }

        public float CriticalAttack(float AttackDamage)
        {
            Random chance = new Random();
            if(critChance > chance.Next(0,101))
            {
                GameEngine.AddLog("CRIT");
                AttackDamage *= 1 + critDamage/100f;
            }
            return AttackDamage;
        }
    }
}
