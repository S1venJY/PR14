using System;
using System.Collections.Generic;
using System.IO;

public class Character
{
    public string Name;
    public int Health;
    public int Power;
    public int Armor;

    public Character(string name, int health, int power, int armor)
    {
        Name = name;
        Health = health;
        Power = power;
        Armor = armor;
    }

    public void Attack(Character target)
    {
        int damage = Power - target.Armor;
        if (damage < 0) damage = 0;
        target.Health -= damage;
        Console.WriteLine($"{Name} attacks {target.Name} for {damage} damage.");
    }

    public void Heal(int amount)
    {
        Health += amount;
        Console.WriteLine($"{Name} heals for {amount} HP.");
    }

    public void Defend(int amount)
    {
        Armor += amount;
        Console.WriteLine($"{Name} increases armor by {amount}.");
    }

    public void EquipItem(string item)
    {
        Console.WriteLine($"{Name} equips {item}.");
    }
}

public class Knight : Character
{
    public Knight(string name) : base(name, 150, 20, 10) { }

    public void useAbility(Character target)
    {
        int dmg = Power * 2;
        target.Health -= dmg;
        Console.WriteLine($"{Name} uses One Punch! Deals {dmg} damage!");
    }
}

public class Archer : Character
{
    public Archer(string name) : base(name, 75, 15, 5) { }

    public void useAbility(Character target)
    {
        int dmg = Power * 2;
        target.Health -= dmg;
        Console.WriteLine($"{Name} uses Double Shot! Deals {dmg} damage!");
    }
}

class ProgramGame
{
    static Character player;
    static Character enemy;

    static void Main()
    {
        Console.WriteLine("=== TEXT-BASED GAME ===");

        LoadOrStart();

        GameLoop();
    }

    static void LoadOrStart()
    {
        Console.WriteLine("1 — New Game");
        Console.WriteLine("2 — Load Game");

        string c = Console.ReadLine();

        if (c == "2" && File.Exists("save.txt"))
        {
            LoadGame();
            return;
        }

        StartNewGame();
    }

    static void StartNewGame()
    {
        Console.WriteLine("Choose your character:");
        Console.WriteLine("1 — Knight");
        Console.WriteLine("2 — Archer");

        string choice = Console.ReadLine();

        if (choice == "1")
            player = new Knight("Player-Knight");
        else
            player = new Archer("Player-Archer");

        enemy = new Knight("Enemy-Knight");

        Console.WriteLine("Game started!");
    }

    static void GameLoop()
    {
        while (player.Health > 0 && enemy.Health > 0)
        {
            Console.WriteLine("\n=== Your Turn ===");
            Console.WriteLine("1 — Attack");
            Console.WriteLine("2 — Heal");
            Console.WriteLine("3 — Defend");
            Console.WriteLine("4 — Use Ability");
            Console.WriteLine("5 — Save Game");
            Console.WriteLine("6 — Exit");

            string action = Console.ReadLine();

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
                    UseAbility();
                    break;

                case "5":
                    SaveGame();
                    break;

                case "6":
                    Environment.Exit(0);
                    break;
            }

            if (enemy.Health > 0)
                EnemyTurn();

            Console.WriteLine($"\nPlayer HP: {player.Health} | Armor: {player.Armor}");
            Console.WriteLine($"Enemy HP: {enemy.Health} | Armor: {enemy.Armor}");
        }

        Console.WriteLine(player.Health > 0 ? "You won!" : "You lost!");
    }

    static void UseAbility()
    {
        if (player is Knight k) k.useAbility(enemy);
        else if (player is Archer a) a.useAbility(enemy);
    }

    static void EnemyTurn()
    {
        Console.WriteLine("\n=== Enemy Turn ===");
        enemy.Attack(player);
    }

    static void SaveGame()
    {
        string data =
            $"{player.Name}|{player.Health}|{player.Power}|{player.Armor}";

        File.WriteAllText("save.txt", data);

        Console.WriteLine("Game saved!");
    }

    static void LoadGame()
    {
        string data = File.ReadAllText("save.txt");
        string[] p = data.Split('|');

        string name = p[0];
        int h = int.Parse(p[1]);
        int pow = int.Parse(p[2]);
        int arm = int.Parse(p[3]);

        if (name.Contains("Knight"))
            player = new Knight(name) { Health = h, Power = pow, Armor = arm };
        else
            player = new Archer(name) { Health = h, Power = pow, Armor = arm };

        enemy = new Knight("Enemy-Knight");

        Console.WriteLine("Game loaded!");
    }
}
