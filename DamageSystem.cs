using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Prog2_Project
{
    public static class DamageSystem
    {
        public static GameState GameState {get; set;} = GameState.Menu;

        public static float Damage(float damage, ElementType? attackElement, Combatant attacker, Combatant target)
        {
            if(attacker is not Hero && target is not Hero)
            {
                return -1;
            }

            if (attacker.Critable)
            {
                damage = attacker.Crit.CriticalAttack(damage);  
            }

            if(target.AppliedElement == ElementType.Pyro && attackElement == ElementType.Hydro)
            {
                return ForwardReaction(ref damage, target);
            }
            else if(target.AppliedElement == ElementType.Hydro && attackElement == ElementType.Pyro)
            {
                return ReverseReaction(ref damage, target);
            }
            else if(target.AppliedElement == ElementType.Cryo && attackElement == ElementType.Pyro)
            {
                return ForwardReaction(ref damage, target);
            }
            else if(target.AppliedElement == ElementType.Pyro && attackElement == ElementType.Cryo)
            {
                return ReverseReaction(ref damage, target);
            }
            else if((target.AppliedElement == ElementType.Cryo && attackElement == ElementType.Hydro) || (target.AppliedElement == ElementType.Hydro && attackElement == ElementType.Cryo))
            {
                Freeze(attacker, target);
                return damage;
            }
            else if(target.AppliedElement == null && attackElement != null)
            {
                target.AppliedElement = attackElement;
                return damage;
            }
            else
            {
                return damage;
            }
        }

        private static void Freeze(Combatant attacker, Combatant target)
        {
            target.AppliedElement = ElementType.Cryo;
            if (attacker is Hero && GameState == GameState.PlayerTurn)
            {
                GameState = GameState.PlayerTurn;
            }
            else if (target is Hero && GameState == GameState.EnemyTurn)
            {
                GameState = GameState.EnemyTurn;
            }
        }

        private static float ForwardReaction(ref float damage, Combatant target)
        {
            damage *= 2;
            target.AppliedElement = null;
            return damage;
        }
        private static float ReverseReaction(ref float damage, Combatant target)
        {
            damage *= 1.5f;
            target.AppliedElement = null;
            return damage;
        }
    }
}
