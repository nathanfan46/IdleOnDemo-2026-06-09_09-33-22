using System;
using UnityEngine;

public static class SaveManager
{
    const string ExitTimeKey = "exitTime";
    const double MaxAFKSeconds = 8 * 60 * 60;

    public static void Save(PlayerStats stats, InventoryManager inv, int universe, int wave)
    {
        PlayerPrefs.SetInt("level", stats.Level);
        PlayerPrefs.SetInt("currentXP", stats.CurrentXP);
        PlayerPrefs.SetInt("currentHP", stats.CurrentHP);
        PlayerPrefs.SetInt("currentMP", stats.CurrentMP);
        PlayerPrefs.SetInt("maxHP", stats.MaxHP);
        PlayerPrefs.SetInt("maxMP", stats.MaxMP);
        PlayerPrefs.SetInt("baseATK", stats.BaseATK);
        PlayerPrefs.SetInt("baseDEF", stats.BaseDEF);
        PlayerPrefs.SetInt("universe", universe);
        PlayerPrefs.SetInt("wave", wave);
        PlayerPrefs.Save();
    }

    public static void SaveExitTime()
    {
        PlayerPrefs.SetString(ExitTimeKey, DateTime.UtcNow.ToString("o"));
        PlayerPrefs.Save();
    }

    public static bool HasExitTime() => PlayerPrefs.HasKey(ExitTimeKey);

    public static double GetAFKSeconds()
    {
        if (!HasExitTime())
            return 0d;

        string raw = PlayerPrefs.GetString(ExitTimeKey, string.Empty);
        if (!DateTime.TryParse(raw, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime exitTime))
        {
            ClearExitTime();
            return 0d;
        }

        double seconds = (DateTime.UtcNow - exitTime.ToUniversalTime()).TotalSeconds;
        if (seconds < 0d)
            return 0d;

        return Math.Min(seconds, MaxAFKSeconds);
    }

    public static void ClearExitTime()
    {
        PlayerPrefs.DeleteKey(ExitTimeKey);
        PlayerPrefs.Save();
    }

    public static void ClearSave()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public static bool HasSave() => PlayerPrefs.HasKey("level");

    public static int GetSavedUniverse() => PlayerPrefs.GetInt("universe", 1);
    public static int GetSavedWave() => PlayerPrefs.GetInt("wave", 0);

    /// <summary>0-based wave index in save. Display wave = index + 1 unless all waves cleared.</summary>
    public static int GetDisplayWave(int waveIndex, int totalWaves)
    {
        if (totalWaves > 0 && waveIndex >= totalWaves)
            return totalWaves;
        return Mathf.Clamp(waveIndex + 1, 1, totalWaves > 0 ? totalWaves : 1);
    }

    public static int CalculateContinueCatchUpXp(int universe, int waveIndex)
    {
        return 40 + waveIndex * 30 + (universe - 1) * 50;
    }

    public static bool HasAllWavesCleared(int totalWaves) =>
        HasSave() && totalWaves > 0 && GetSavedWave() >= totalWaves;
    public const int AfkDemoUniverse = 3;
    public const int Universe3WaveCount = 8;
    public const double AfkReturnMinSeconds = 5d;

    public static bool HasPendingAfkReturn() =>
        HasSave() && HasExitTime() && GetAFKSeconds() > AfkReturnMinSeconds;

    public static void ApplyAfkWaveProgress(AfkWaveProgress progress)
    {
        PlayerPrefs.SetInt("universe", progress.Universe);
        PlayerPrefs.SetInt("wave", progress.WaveIndex);
        PlayerPrefs.Save();
    }

    public static int GetSavedLevel() => PlayerPrefs.GetInt("level", 1);
    public static int GetSavedXP() => PlayerPrefs.GetInt("currentXP", 0);
    public static int GetSavedHP() => PlayerPrefs.GetInt("currentHP", 100);
    public static int GetSavedMP() => PlayerPrefs.GetInt("currentMP", 50);
    public static int GetSavedMaxHP() => PlayerPrefs.GetInt("maxHP", 100);
    public static int GetSavedMaxMP() => PlayerPrefs.GetInt("maxMP", 50);
    public static int GetSavedATK() => PlayerPrefs.GetInt("baseATK", 10);
    public static int GetSavedDEF() => PlayerPrefs.GetInt("baseDEF", 5);
}
