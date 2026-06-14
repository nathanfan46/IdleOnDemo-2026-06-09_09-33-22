using UnityEngine;

public static class SaveManager
{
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

    public static void ClearSave()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public static bool HasSave() => PlayerPrefs.HasKey("level");

    public static int GetSavedUniverse() => PlayerPrefs.GetInt("universe", 1);
    public static int GetSavedLevel() => PlayerPrefs.GetInt("level", 1);
    public static int GetSavedXP() => PlayerPrefs.GetInt("currentXP", 0);
    public static int GetSavedHP() => PlayerPrefs.GetInt("currentHP", 100);
    public static int GetSavedMP() => PlayerPrefs.GetInt("currentMP", 50);
    public static int GetSavedMaxHP() => PlayerPrefs.GetInt("maxHP", 100);
    public static int GetSavedMaxMP() => PlayerPrefs.GetInt("maxMP", 50);
    public static int GetSavedATK() => PlayerPrefs.GetInt("baseATK", 10);
    public static int GetSavedDEF() => PlayerPrefs.GetInt("baseDEF", 5);
}
