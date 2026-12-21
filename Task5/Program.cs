using System;

public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        if (DamageModifier != null)
        {
            return DamageModifier(baseDamage);
        }

        return baseDamage;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Weapon weapon = new Weapon();

        weapon.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(weapon.Attack(10));

        weapon.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(weapon.Attack(10));
    }
}
