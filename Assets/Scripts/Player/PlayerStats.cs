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

    public event Action OnLevelUp;
    public event Action OnDeath;

    void Awake() { Instance = this; }

    public void GainXP(int amount)
    {
        int before = data.Level;
        data.GainXP(amount);
        if (data.Level > before) OnLevelUp?.Invoke();
    }

    public void TakeDamage(int damage)
    {
        data.TakeDamage(damage);
        if (data.CurrentHP <= 0) OnDeath?.Invoke();
    }

    public void RestoreHP(int amount) => data.RestoreHP(amount);
    public void RestoreMP(int amount) => data.RestoreMP(amount);
    public void UseMP(int amount) => data.UseMP(amount);
    public int XPRequiredForNextLevel() => data.XPRequiredForNextLevel();
}
