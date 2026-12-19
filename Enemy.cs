using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public abstract class Enemy : Combatant
    {

        private static readonly Random random = new Random();
        private static readonly ElementType?[] possibleElements =
        {
            ElementType.Pyro,
            ElementType.Hydro,
            ElementType.Cryo,
            null // Attack utan element
            
        };
        protected float damageScaler;

        public float DamageScaler
        {
            get{return damageScaler;}
            set
            {
                damageScaler = Math.Clamp(value, 0.01f, 1000f);
            }
        }
        
        public Enemy(string name, float maxHealth, float baseAttack, float damageScaler, bool critable) : base(name, maxHealth, baseAttack, critable)
        {
            DamageScaler = damageScaler;
        }

        public virtual void Attack(Combatant target)
        {
            ElementType? chosenElement = possibleElements[random.Next(possibleElements.Length)]; // Slumpmässig element eller null
            float damage = DamageSystem.Damage(baseAttack * damageScaler, chosenElement, this, target);
            target.TakeDamage(damage);
            string elementText;
            if(chosenElement.HasValue)
            {
                elementText = chosenElement.Value.ToString();
            }
            else
            {
                elementText = "Physical";
            } 
            Console.WriteLine($"{Name} attackerar {target.Name} och gör {damage} {elementText}skada!");
            
        }
    }
}
