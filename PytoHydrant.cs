namespace Prog2_Project
{
    public class PyroHydrant : Hero
    {
        public ElementType SkillElement => ElementType.Pyro;
        public ElementType BurstElement => ElementType.Hydro;


        public PyroHydrant(string name, float maxHealth, float baseAttack, Critical crit, float normalAttackScaler, float elementalSkillScaler, float elementalBurstScaler, float resistance) 
        : base(name, maxHealth, baseAttack, crit, normalAttackScaler, elementalSkillScaler, elementalBurstScaler, resistance){}


        public override void NormalAttack(Combatant target)
        {
            target.TakeDamage(DamageSystem.Damage(baseAttack * NormalAttackScaler, null, this, target));
        }
        public override void ElementalSkill(Combatant target)
        {
            for(int i = 0; i <= 2; i++)
            {
                target.TakeDamage(DamageSystem.Damage(baseAttack * ElementalSkillScaler, SkillElement, this, target));
            }
            
        }
        public override void ElementalBurst(Combatant target)
        {
            target.TakeDamage(DamageSystem.Damage(baseAttack * ElementalBurstScaler, BurstElement, this, target));
        }

    }
}
