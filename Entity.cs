using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public abstract class Entity
    {

        protected string name = "";
        protected float health;
        protected float maxHealth;

        public Entity(string name, float maxHealth)
        {
            this.name = name;
            this.maxHealth = maxHealth;
            health = maxHealth;
        }
    }
}