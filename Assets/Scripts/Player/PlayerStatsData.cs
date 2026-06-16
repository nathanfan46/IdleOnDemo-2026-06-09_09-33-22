using UnityEngine;

public class PlayerStatsData
{
    public int Level { get; private set; } = 1;
    public int CurrentXP { get; private set; }
    public int MaxHP { get; private set; } = 100;
    public int CurrentHP { get; private set; }
    public int MaxMP { get; private set; } = 50;
    public int CurrentMP { get; private set; }
    public int BaseATK { get; private set; } = 10;
    public int BaseDEF { get; private set; } = 5;
    public float BaseSPD { get; private set; } = 5f;

    public PlayerStatsData()
    {
        CurrentHP = MaxHP;
        CurrentMP = MaxMP;
    }

    public int XPRequiredForNextLevel() => Level * 100;

    public void GainXP(int amount)
    {
        CurrentXP += amount;
        while (CurrentXP >= XPRequiredForNextLevel())
        {
            CurrentXP -= XPRequiredForNextLevel();
            LevelUp();
        }
    }

    void LevelUp()
    {
        Level++;
        MaxHP += 20;
        CurrentHP = MaxHP;
        MaxMP += 10;
        CurrentMP = MaxMP;
        BaseATK += 3;
        BaseDEF += 2;
    }

    public void TakeDamage(int rawDamage)
    {
        int reduced = System.Math.Max(1, rawDamage - BaseDEF);
        CurrentHP = System.Math.Max(0, CurrentHP - reduced);
    }

    public void RestoreHP(int amount)
    {
        CurrentHP = System.Math.Min(MaxHP, CurrentHP + amount);
    }

    public void RestoreMP(int amount)
    {
        CurrentMP = System.Math.Min(MaxMP, CurrentMP + amount);
    }

    public void RestoreToFull()
    {
        CurrentHP = MaxHP;
        CurrentMP = MaxMP;
    }

    public void UseMP(int amount)
    {
        CurrentMP = System.Math.Max(0, CurrentMP - amount);
    }

    public void ImportSave(int level, int xp, int hp, int mp, int maxHp, int maxMp, int atk, int def)
    {
        Level = level;
        CurrentXP = xp;
        CurrentHP = hp;
        CurrentMP = mp;
        MaxHP = maxHp;
        MaxMP = maxMp;
        BaseATK = atk;
        BaseDEF = def;
    }
}

