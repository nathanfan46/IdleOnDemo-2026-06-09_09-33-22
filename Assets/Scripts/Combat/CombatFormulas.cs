using UnityEngine;

public static class CombatFormulas
{
    public const float MeleeCooldown = 3f;
    public const float ProjectileCooldown = 0.65f;
    public const float MeleeRange = 2f;
    public const float ProjectileRange = 5.5f;

    /// <summary>Lv1 ≈ 1/3 enemy HP, Lv2 ≈ 1/5, then tapers. ATK above 10 adds 6% per point.</summary>
    public static int CalcPlayerMeleeDamage(int playerLevel, int totalAtk, float enemyMaxHp, int enemyDef)
    {
        float fraction = playerLevel <= 1 ? 1f / 3f
            : playerLevel == 2 ? 1f / 5f
            : 1f / (4f + playerLevel * 0.75f);

        int raw = Mathf.RoundToInt(enemyMaxHp * fraction);
        float atkMult = 1f + Mathf.Max(0, totalAtk - 10) * 0.06f;
        raw = Mathf.RoundToInt(raw * atkMult);
        return Mathf.Max(1, raw - enemyDef);
    }

    /// <summary>Ranged chip damage — much lower than melee.</summary>
    public static int CalcPlayerProjectileDamage(int totalAtk, int enemyDef)
    {
        int raw = Mathf.Max(3, Mathf.RoundToInt(totalAtk * 0.35f + 2));
        return Mathf.Max(1, raw - enemyDef);
    }

    /// <summary>Enemy hits scale with universe; reduced by player DEF.</summary>
    public static int CalcEnemyDamage(float baseAtk, int universe, int playerDef)
    {
        float mult = 1.4f + universe * 0.3f;
        int raw = Mathf.RoundToInt(baseAtk * mult);
        return Mathf.Max(1, raw - playerDef);
    }
}
