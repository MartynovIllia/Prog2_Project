namespace Prog2_Project
{
    public class IceFreezer : Hero
    {
        public ElementType SkillElement => ElementType.Hydro;
        public ElementType BurstElement => ElementType.Cryo;


        public IceFreezer(string name, float maxHealth, float baseAttack, Critical crit, float normalAttackScaler, float elementalSkillScaler, float elementalBurstScaler, float resistance) 
        : base(name, maxHealth, baseAttack, crit, normalAttackScaler, elementalSkillScaler, elementalBurstScaler, resistance){}

        public override void Update()
        {
            throw new NotImplementedException();
        }
        public override void Draw()
        {
            throw new NotImplementedException();
        }

        public override void NormalAttack(Combatant target)
        {
            target.TakeDamage(DamageSystem.Damage(baseAttack * NormalAttackScaler, null, this, target));
        }
        public override void ElementalSkill(Combatant target)
        {
            for(int i = 0; i <= 3; i++)
            {
                target.TakeDamage(DamageSystem.Damage(baseAttack * ElementalSkillScaler, SkillElement, this, target));
            }
            
        }
        public override void ElementalBurst(Combatant target)
        {
            for(int i = 0; i <= 5; i++)
            {
                target.TakeDamage(DamageSystem.Damage(baseAttack * ElementalBurstScaler, BurstElement, this, target));
            }
        }

    }
}