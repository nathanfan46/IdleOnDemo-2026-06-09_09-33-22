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
    public event Action OnStatsChanged;

    void Awake()
    {
        var existing = Instance;
        bool existingValid = existing != null;
        bool isPersistent = GetComponent<PersistentPlayer>() != null;

        if (existingValid && existing != this)
        {
            bool existingPersistent = existing.GetComponent<PersistentPlayer>() != null;
            if (isPersistent && !existingPersistent)
            {
                Destroy(existing.gameObject);
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        else if (!existingValid)
        {
            var persistent = FindPersistentStats();
            if (persistent != null && persistent != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
        else
        {
            Instance = this;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public static void ReconcileInstance()
    {
        var persistent = FindPersistentStats();
        if (persistent != null)
        {
            Instance = persistent;
            return;
        }

        if (Instance != null) return;

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var stats = player.GetComponent<PlayerStats>();
            if (stats != null)
                Instance = stats;
        }
    }

    static PlayerStats FindPersistentStats()
    {
        foreach (var stats in FindObjectsByType<PlayerStats>(FindObjectsInactive.Include))
        {
            if (stats.GetComponent<PersistentPlayer>() != null)
                return stats;
        }
        return null;
    }

    void NotifyStatsChanged() => OnStatsChanged?.Invoke();

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsHudBootstrapping)
            return;

        if (GameManager.Instance != null && GameManager.Instance.ConsumeLoadSaveFlag())
            LoadFromSave();
    }

    public void GainXP(int amount)
    {
        int before = data.Level;
        data.GainXP(amount);
        if (data.Level > before)
        {
            OnLevelUp?.Invoke();
            NotifyStatsChanged();
        }
        else
        {
            NotifyStatsChanged();
        }
    }

    public void TakeDamage(int rawDamage)
    {
        if (isDead) return;
        data.TakeDamage(rawDamage);
        NotifyStatsChanged();
        if (CurrentHP <= 0)
        {
            isDead = true;
            OnDeath?.Invoke();
        }
    }

    public void RestoreHP(int amount)
    {
        if (amount <= 0) return;
        data.RestoreHP(amount);
        NotifyStatsChanged();
    }

    public void RestoreMP(int amount)
    {
        if (amount <= 0) return;
        data.RestoreMP(amount);
        NotifyStatsChanged();
    }

    public void UseMP(int amount)
    {
        data.UseMP(amount);
        NotifyStatsChanged();
    }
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
        NotifyStatsChanged();
    }

    public void ApplyContinueCatchUp(int universe, int waveIndex)
    {
        data.RestoreToFull();
        GainXP(SaveManager.CalculateContinueCatchUpXp(universe, waveIndex));
    }

    public void ApplyEquipmentBonus(int atk, int def)
    {
        equipmentAtkBonus = atk;
        equipmentDefBonus = def;
    }
}
