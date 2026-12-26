namespace Prog2_Project
{
    public static class DamageSystem
    {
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
                GameEngine.AddLog("VAPORIZE");
                return ForwardReaction(ref damage, target);
            }
            else if(target.AppliedElement == ElementType.Hydro && attackElement == ElementType.Pyro)
            {
                GameEngine.AddLog("VAPORIZE");
                return ReverseReaction(ref damage, target);
            }
            else if(target.AppliedElement == ElementType.Cryo && attackElement == ElementType.Pyro)
            {
                GameEngine.AddLog("MELT");
                return ForwardReaction(ref damage, target);
            }
            else if(target.AppliedElement == ElementType.Pyro && attackElement == ElementType.Cryo)
            {
                GameEngine.AddLog("MELT");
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
            GameEngine.SkipNextTurn = true;
            GameEngine.AddLog("FREEZE");
            Console.WriteLine($"❄️ {target.Name} blev fryst och missar nästa tur!");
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
