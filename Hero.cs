namespace Prog2_Project
{
    public abstract class Hero : Combatant, IResistable
    {
        private float energy;
        private float normalAttackScaler;
        private float elementalSkillScaler;
        private float elementalBurstScaler;

        public float EnergyAmount
        {
            get{return energy;}
            set
            {
                energy = Math.Clamp(value, 0, 10);
            }
        }
        public float NormalAttackScaler
        {
            get{return normalAttackScaler;}
            set{normalAttackScaler = Math.Clamp(value, 0.01f, 1000f);}
        }
        public float ElementalSkillScaler
        {
            get{return elementalSkillScaler;}
            set{elementalSkillScaler = Math.Clamp(value, 0.01f, 1000f);}
        }
        public float ElementalBurstScaler
        {
            get{return elementalBurstScaler;}
            set{elementalBurstScaler = Math.Clamp(value, 0.01f, 1000f);}
        }
        public float Resistance{get; protected set;}
        public Hero(string name, float maxHealth, float baseAttack, Critical crit, float normalAttackScaler, float elementalSkillScaler, float elementalBurstScaler, float resistance) 
        : base(name, maxHealth, baseAttack, crit)
        {
            NormalAttackScaler = normalAttackScaler;
            ElementalSkillScaler = elementalSkillScaler;
            ElementalBurstScaler = elementalBurstScaler;
            Resistance = Math.Clamp(resistance, 0f, 0.99f);
            EnergyAmount = 5;
        }

        public bool CheckEnergy(AttackType attackType)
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
        public void Resist(float recievedDamage)
        {
            float reducedDamage = recievedDamage * (1f - Resistance);
            base.TakeDamage(reducedDamage);
            GameEngine.AddLog($"{Name} tog {reducedDamage:0} skada!");
        }
        public override void TakeDamage(float amount)
        {
            Resist(amount);
        }

        public override void Draw()
        {
            Console.WriteLine($"{Health}/{maxHealth} hp");
            Console.WriteLine($"{EnergyAmount}/10 energy");
            Console.WriteLine($"{AppliedElement} is applied");
        }

        public abstract void NormalAttack(Combatant target);
        public abstract void ElementalSkill(Combatant target);
        public abstract void ElementalBurst(Combatant target);

    }
}
