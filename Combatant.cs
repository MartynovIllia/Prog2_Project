namespace Prog2_Project
{
    public abstract class Combatant : Entity
    {
        private float health;
        protected float maxHealth;
        protected float baseAttack;
        protected Critical? crit;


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
            get{return crit != null;}
        }

        public virtual void Update(){ }
        public virtual void Draw(){ } 



        public Combatant(string name, float maxHealth, float baseAttack, Critical? crit) : base(name)
        {
            this.maxHealth = maxHealth;
            Health = maxHealth;
            this.baseAttack = baseAttack;
            this.crit = crit;
        }

        public virtual void TakeDamage(float amount)
        {
            if(amount > 0)
            {
                Health -= amount;
                GameEngine.AddLog($"{Name} tog {amount:0} skada!");
            }
        }
    }
}