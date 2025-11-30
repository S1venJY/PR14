using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Power { get; set; }
    public int Armor { get; set; }

    public Character() { }

    public Character(string name, int health, int power, int armor)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
        Power = power;
        Armor = armor;
    }

    public virtual void Attack(Character target)
    {
        int damage = Power - target.Armor;
        if (damage < 0) damage = 0;
        target.Health -= damage;
        if (target.Health < 0) target.Health = 0;
        Console.WriteLine($"{Name} attacks {target.Name} for {damage} damage.");
    }

    public virtual void Heal(int amount)
    {
        if (amount <= 0) return;
        Health += amount;
        if (Health > MaxHealth) Health = MaxHealth;
        Console.WriteLine($"{Name} heals for {amount} HP. ({Health}/{MaxHealth})");
    }

    public virtual void Defend(int amount)
    {
        if (amount <= 0) return;
        Armor += amount;
        Console.WriteLine($"{Name} increases armor by {amount}. (Armor: {Armor})");
    }

    public virtual void EquipItem(string item)
    {
        Console.WriteLine($"{Name} equips {item}.");
    }

    [JsonIgnore]
    public bool IsAlive => Health > 0;
}

public class Knight : Character
{
    public Knight() : base("Knight", 150, 20, 10) { }
    public Knight(string name) : base(name, 150, 20, 10) { }

    public virtual void UseAbility(Character target)
    {
        int dmg = Power * 2;
        target.Health -= dmg;
        if (target.Health < 0) target.Health = 0;
        Console.WriteLine($"{Name} uses One Punch and deals {dmg} damage!");
    }
}

public class Archer : Character
{
    public Archer() : base("Archer", 75, 15, 5) { }
    public Archer(string name) : base(name, 75, 15, 5) { }

    public virtual void UseAbility(Character target)
    {
        int dmg = Power * 2;
        target.Health -= dmg;
        if (target.Health < 0) target.Health = 0;
        Console.WriteLine($"{Name} uses Double Shot and deals {dmg} damage!");
    }
}

public class SaveData
{
    public Character Player { get; set; }
    public Character Enemy { get; set; }
}

class Program
{
    private const string SaveFile = "savegame.json";

    static Character player;
    static Character enemy;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Simple Text-Based Game ===");
        Console.WriteLine();

        LoadOrNew();

        RunGameLoop();

        Console.WriteLine();
        Console.WriteLine("Thank you for playing. Press Enter to exit.");
        Console.ReadLine();
    }

    static void LoadOrNew()
    {
        while (true)
        {
            Console.WriteLine("Choose option:");
            Console.WriteLine("1) New Game");
            Console.WriteLine("2) Load Game");
            Console.Write("Enter choice (1-2): ");
            string ch = Console.ReadLine()?.Trim();

            if (ch == "1")
            {
                StartNewGame();
                return;
            }
            else if (ch == "2")
            {
                if (File.Exists(SaveFile))
                {
                    if (LoadGame()) return;
                }
                else
                {
                    Console.WriteLine("No save file found. Starting a new game.");
                    StartNewGame();
                    return;
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Try again.");
            }
        }
    }

    static void StartNewGame()
    {
        Console.WriteLine("Select your character:");
        Console.WriteLine("1) Knight  — High HP, strong defense, strong ability");
        Console.WriteLine("2) Archer  — Lower HP, higher relative offense, ranged ability");
        Console.Write("Enter choice (1-2): ");

        string c = Console.ReadLine()?.Trim();
        if (c == "1")
            player = new Knight("Player-Knight");
        else
            player = new Archer("Player-Archer");

        enemy = new Knight("Enemy-Knight");

        Console.WriteLine();
        Console.WriteLine($"You selected: {player.Name} (HP: {player.Health}, Power: {player.Power}, Armor: {player.Armor})");
        Console.WriteLine($"Enemy: {enemy.Name} (HP: {enemy.Health}, Power: {enemy.Power}, Armor: {enemy.Armor})");
        Console.WriteLine();
    }

    static void RunGameLoop()
    {
        while (player.IsAlive && enemy.IsAlive)
        {
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($"Player: {player.Name} | HP: {player.Health}/{player.MaxHealth} | Power: {player.Power} | Armor: {player.Armor}");
            Console.WriteLine($"Enemy : {enemy.Name}  | HP: {enemy.Health}/{enemy.MaxHealth} | Power: {enemy.Power} | Armor: {enemy.Armor}");
            Console.WriteLine("-------------------------------------------------");

            Console.WriteLine("Your turn - choose action:");
            Console.WriteLine("1) Attack");
            Console.WriteLine("2) Heal (+10 HP)");
            Console.WriteLine("3) Defend (+3 Armor)");
            Console.WriteLine("4) Use Ability");
            Console.WriteLine("5) Save Game");
            Console.WriteLine("6) Exit (quit without saving)");
            Console.Write("Action (1-6): ");

            string action = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (action)
            {
                case "1":
                    player.Attack(enemy);
                    break;
                case "2":
                    player.Heal(10);
                    break;
                case "3":
                    player.Defend(3);
                    break;
                case "4":
                    if (player is Knight pk)
                        pk.UseAbility(enemy);
                    else if (player is Archer pa)
                        pa.UseAbility(enemy);
                    else
                        Console.WriteLine("No special ability available.");
                    break;
                case "5":
                    SaveGame();
                    break;
                case "6":
                    Console.WriteLine("Exiting game. Goodbye.");
                    return;
                default:
                    Console.WriteLine("Invalid action. Try again.");
                    break;
            }

            if (!enemy.IsAlive)
            {
                Console.WriteLine();
                Console.WriteLine($"Enemy {enemy.Name} defeated! You win!");
                break;
            }

            EnemyTurn();

            if (!player.IsAlive)
            {
                Console.WriteLine();
                Console.WriteLine($"You were defeated by {enemy.Name}... Game over.");
                break;
            }

            Console.WriteLine();
        }
    }

    static void EnemyTurn()
    {
        Console.WriteLine("--- Enemy Turn ---");
        enemy.Attack(player);
    }

    static void SaveGame()
    {
        var data = new SaveData
        {
            Player = player,
            Enemy = enemy
        };

        var opts = new JsonSerializerOptions
        {
            WriteIndented = true,
        };

        try
        {
            string json = JsonSerializer.Serialize(data, opts);
            File.WriteAllText(SaveFile, json);
            Console.WriteLine($"Game saved to '{SaveFile}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to save game: {ex.Message}");
        }
    }

    static bool LoadGame()
    {
        try
        {
            string json = File.ReadAllText(SaveFile);
            var data = JsonSerializer.Deserialize<SaveData>(json);

            if (data == null || data.Player == null || data.Enemy == null)
            {
                Console.WriteLine("Save file is invalid or corrupted. Starting new game.");
                return false;
            }

            player = RecreateConcreteCharacter(data.Player);
            enemy = RecreateConcreteCharacter(data.Enemy);

            Console.WriteLine("Game loaded from save.");
            Console.WriteLine($"Player: {player.Name} (HP: {player.Health}, Power: {player.Power}, Armor: {player.Armor})");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load save: {ex.Message}");
            return false;
        }
    }

    static Character RecreateConcreteCharacter(Character saved)
    {
        if (saved == null) return null;

        string name = saved.Name ?? "Player";
        Character result;
        if (name.IndexOf("Knight", StringComparison.OrdinalIgnoreCase) >= 0)
            result = new Knight(name);
        else if (name.IndexOf("Archer", StringComparison.OrdinalIgnoreCase) >= 0)
            result = new Archer(name);
        else
            result = new Character(name, saved.MaxHealth > 0 ? saved.MaxHealth : saved.Health, saved.Power, saved.Armor);

        result.Health = Math.Min(saved.Health, saved.MaxHealth > 0 ? saved.MaxHealth : saved.Health);
        result.MaxHealth = saved.MaxHealth > 0 ? saved.MaxHealth : saved.Health;
        result.Power = saved.Power;
        result.Armor = saved.Armor;

        return result;
    }
}
