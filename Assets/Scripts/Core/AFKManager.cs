public struct AFKResult
{
    public int Kills;
    public int XP;
    public int Potions;
    public float Seconds;
}

public static class AFKManager
{
    const float SecondsPerKillDivisor = 20f;
    const int PotionsPerKills = 25;

    public static AFKResult Calculate(PlayerStats stats, float afkSeconds)
    {
        if (stats == null || afkSeconds <= 0f)
            return default;

        float killsPerSecond = stats.BaseATK / SecondsPerKillDivisor;
        int totalKills = (int)(killsPerSecond * afkSeconds);
        int xpPerKill = 5 + stats.Level * 2;
        int totalXP = totalKills * xpPerKill;
        int potionsFound = totalKills / PotionsPerKills;

        return new AFKResult
        {
            Kills = totalKills,
            XP = totalXP,
            Potions = potionsFound,
            Seconds = afkSeconds
        };
    }
}
