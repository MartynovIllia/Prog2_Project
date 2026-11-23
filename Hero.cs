using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public class Hero : Entity
    {
        public Hero(string name, float maxHealth) : base(name, maxHealth)
        {
            health = maxHealth;
        }
    }
}
