using System.ComponentModel;

namespace Prog2_Project
{
    public class GameEngine
    {
        /*_______________Variabler_______________*/
        public static GameState CurrentState {get; set;} = GameState.Menu;
        public static bool SkipNextTurn {get; set;} = false;
        private static List<string> combatLog;
        private Critical hydrantCrit;
        private Critical freezerCrit;
        private Critical bossCrit;
        

        private PyroHydrant pyroHydrant;
        private IceFreezer iceFreezer;
        
        private List<Hero> heroes = new List<Hero>();
        
        private Hero activeCharacter;
        private Enemy enemy;

        /*______________GameEngine______________*/
        public void Run()
        {
            Initialize();
            while (CurrentState != GameState.GameOver)
            {
                Draw();
                Update();
            }
            if(CurrentState == GameState.GameOver)
            {
                Draw();
            }
            
        }
        private void Initialize()
        {
            combatLog = new List<string>();
            hydrantCrit = new Critical(50, 150);
            freezerCrit = new Critical(75, 100);
            bossCrit = new Critical(50, 200);
            pyroHydrant = new PyroHydrant("Magon", 3000, 150, hydrantCrit, 0.75f, 1f, 10f, 0.35f);
            iceFreezer = new IceFreezer("Satona", 4500, 100, freezerCrit, 1f, 0.75f, 5f, 0.2f);
            heroes.AddRange(pyroHydrant, iceFreezer);
            activeCharacter = heroes[0];

            enemy = new BossEnemy("Elemental Golem", 10000, 200, 1.0f, bossCrit);
            CurrentState = GameState.PlayerTurn;
        }
        private void Update()
        {
            if(!enemy.IsAlive || heroes.All(h => !h.IsAlive))
            {
                CurrentState = GameState.GameOver;
                return;
            }

            if(CurrentState == GameState.PlayerTurn)
            {
                activeCharacter.EnergyAmount += 3;

                Console.WriteLine("\nVälj handling: [1] Normal Attack  [2] Skill (Pyro/Hydro)  [3] Burst (Hydro/Cryo)  [4] Byt hjälte");
                string? input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        combatLog.Clear();
                        AddLog($"{activeCharacter.Name} använde Normal Attack mot {enemy.Name}!");
                        activeCharacter.NormalAttack(enemy);
                        EndPlayerTurn();
                        break;
                    case "2":
                    combatLog.Clear();
                        if (activeCharacter.CheckEnergy(AttackType.ElementalSkill))
                        {
                            AddLog($"{activeCharacter.Name} använde Elemental Skill mot {enemy.Name}!");
                            activeCharacter.ElementalSkill(enemy);
                            EndPlayerTurn();
                        }
                        else
                        {
                            Console.WriteLine("För lite energi för Skill!");
                            CurrentState = GameState.PlayerTurn;

                        }
                        break;
                    case "3":
                    combatLog.Clear();
                        if (activeCharacter.CheckEnergy(AttackType.ElementalBurst))
                        {
                            AddLog($"{activeCharacter.Name} använde Elemental Burst mot {enemy.Name}!");
                            activeCharacter.ElementalBurst(enemy);
                            EndPlayerTurn();
                        }
                        else
                        {
                            Console.WriteLine("För lite energi för Burst!");
                            CurrentState = GameState.PlayerTurn;
                        }
                        break;
                    case "4":
                        ChangeCharacter();
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }
            }
            else if (CurrentState == GameState.EnemyTurn)
            {
                if (!activeCharacter.IsAlive)
                {
                    ChangeCharacter();
                }
                AddLog("");
                AddLog($"{enemy.Name} attackerade {activeCharacter.Name}!");
                enemy.Attack(activeCharacter);
                EndEnemyTurn();
            }
            
        }
        private void Draw()
        {
            Console.Clear();

            Console.WriteLine("\n--------------------------------");
            enemy.Draw();
            Console.WriteLine($"[AKTIV] {activeCharacter.Name}: {activeCharacter.Health} HP | Energi: {activeCharacter.EnergyAmount}/10 | Element: {activeCharacter.AppliedElement?.ToString() ?? "Inget"}");
            Console.WriteLine("--------------------------------");

            Console.WriteLine("--- Stridslogg ---");
            foreach(string log in combatLog)
            {
                Console.WriteLine(log);
            }
            Console.WriteLine("---------------------");

            if(CurrentState == GameState.GameOver)
            {
                if (!enemy.IsAlive)
                {
                    Console.WriteLine("🎉 Du vann!");
                }
                else
                {
                    Console.WriteLine("💀 Du förlorade!");
                }
            }
        }

        /*_________________Metoder_________________*/

        private void ChangeCharacter()
        {
            if(activeCharacter == heroes[0] && heroes[1].IsAlive)
            {
                activeCharacter = heroes[1];
            }
            else if(activeCharacter == heroes[1] && heroes[0].IsAlive)
            {
                activeCharacter = heroes[0];
            }
            else
            {
                Console.WriteLine("Går ej att byta hjälte!");
            }
        }
        private void EndPlayerTurn()
        {
             if (SkipNextTurn)
            {
                SkipNextTurn = false;
            }
            else
            {
                CurrentState = GameState.EnemyTurn;
            }
        }
        private void EndEnemyTurn()
        {
             if (SkipNextTurn)
            {
                SkipNextTurn = false;
            }
            else
            {
                CurrentState = GameState.PlayerTurn;
            }
        }
        public static void AddLog(string message)
        {
            combatLog.Add(message);
        }
    }
}
