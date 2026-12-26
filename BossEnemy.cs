namespace Prog2_Project
{
    public class BossEnemy : Enemy
    {
        public BossEnemy(string name, float maxHealth, float baseAttack, float damageScaler, Critical crit)
        : base(name, maxHealth, baseAttack, damageScaler, crit) {}

        public override void Draw()
        {
            Console.WriteLine($"[FIENDE] {Name} : {Health}/ {maxHealth} HP | Element: {AppliedElement?.ToString() ?? "Inget"}");
        }
        
    }
}
