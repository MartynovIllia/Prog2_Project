using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public class Combatant : Entity
    {
        private float health;
        protected float maxHealth;
        protected float baseAttack;
        protected bool critable;
        protected Critical crit;


        public float Health
        {
            get{return health;}
            protected set{health = Math.Clamp(value, 0, maxHealth);}
        }
        public bool IsAlive => Health > 0;
        public ElementType? AppliedElement
        {
            get;
            set;
        }
        public Critical Crit
        {
            get{return crit;}
            set{crit = value;}
        }
        public bool Critable
        {
            get{return critable;}
        }



        public Combatant(string name, float maxHealth, float baseAttack, bool critable) : base(name)
        {
            this.maxHealth = maxHealth;
            Health = maxHealth;
            this.baseAttack = baseAttack;
            this.critable = critable;
        }

        public void TakeDamage(float amount)
        {
            if(amount > 0)
            {
                Health -= amount;
            }
        }
    }
}