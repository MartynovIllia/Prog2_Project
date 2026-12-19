using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public abstract class Hero : Combatant
    {
        private float energy;

        public float EnergyAmount
        {
            get{return energy;}
            set
            {
                energy = Math.Clamp(value, 0, 10);
            }
        }
        public Hero(string name, float maxHealth, float baseAttack, bool critable) : base(name, maxHealth, baseAttack, critable)
        {
        }

        public bool UpdateEnergy(AttackType attackType)
        {
            if(DamageSystem.GameState == GameState.PlayerTurn)
            {
                EnergyAmount += 3;
                return false;
            }

            if(DamageSystem.GameState == GameState.Attacking)
            {
                if(EnergyAmount >= (int)attackType)
                {
                    EnergyAmount -= (int)attackType;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        public abstract void NormalAttack(Combatant target);
        public abstract void ElementalSkill(Combatant target, ElementType attackElement);
        public abstract void ElementalBurst(Combatant target, ElementType attackElement);

    }
}
