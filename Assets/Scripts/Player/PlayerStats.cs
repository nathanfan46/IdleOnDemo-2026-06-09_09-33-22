using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    readonly PlayerStatsData data = new();

    public int Level => data.Level;
    public int CurrentXP => data.CurrentXP;
    public int MaxHP => data.MaxHP;
    public int CurrentHP => data.CurrentHP;
    public int MaxMP => data.MaxMP;
    public int CurrentMP => data.CurrentMP;
    public int BaseATK => data.BaseATK;
    public int BaseDEF => data.BaseDEF;
    public float BaseSPD => data.BaseSPD;
    public int TotalATK => data.BaseATK + equipmentAtkBonus;
    public int TotalDEF => data.BaseDEF + equipmentDefBonus;

    int equipmentAtkBonus;
    int equipmentDefBonus;
    bool isDead;

    public bool IsDead => isDead;

    public event Action OnLevelUp;
    public event Action OnDeath;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.ConsumeLoadSaveFlag())
            LoadFromSave();
    }

    public void GainXP(int amount)
    {
        int before = data.Level;
        data.GainXP(amount);
        if (data.Level > before) OnLevelUp?.Invoke();
    }

    public void TakeDamage(int rawDamage)
    {
        if (isDead) return;
        data.TakeDamage(rawDamage);
        if (CurrentHP <= 0)
        {
            isDead = true;
            OnDeath?.Invoke();
        }
    }

    public void RestoreHP(int amount) => data.RestoreHP(amount);
    public void RestoreMP(int amount) => data.RestoreMP(amount);
    public void UseMP(int amount) => data.UseMP(amount);
    public int XPRequiredForNextLevel() => data.XPRequiredForNextLevel();

    public void LoadFromSave()
    {
        data.ImportSave(
            SaveManager.GetSavedLevel(),
            SaveManager.GetSavedXP(),
            SaveManager.GetSavedHP(),
            SaveManager.GetSavedMP(),
            SaveManager.GetSavedMaxHP(),
            SaveManager.GetSavedMaxMP(),
            SaveManager.GetSavedATK(),
            SaveManager.GetSavedDEF());
    }

    public void ApplyEquipmentBonus(int atk, int def)
    {
        equipmentAtkBonus = atk;
        equipmentDefBonus = def;
    }
}
