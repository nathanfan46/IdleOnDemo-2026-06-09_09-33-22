using NUnit.Framework;

public class PlayerStatsDataTests
{
    [Test]
    public void InitialLevel_IsOne()
    {
        var stats = new PlayerStatsData();
        Assert.AreEqual(1, stats.Level);
    }

    [Test]
    public void GainXP_BelowThreshold_DoesNotLevelUp()
    {
        var stats = new PlayerStatsData();
        stats.GainXP(50);
        Assert.AreEqual(1, stats.Level);
        Assert.AreEqual(50, stats.CurrentXP);
    }

    [Test]
    public void GainXP_AtThreshold_LevelsUp()
    {
        var stats = new PlayerStatsData();
        stats.GainXP(100);
        Assert.AreEqual(2, stats.Level);
        Assert.AreEqual(0, stats.CurrentXP);
    }

    [Test]
    public void LevelUp_IncreasesMaxHP()
    {
        var stats = new PlayerStatsData();
        int hpBefore = stats.MaxHP;
        stats.GainXP(100);
        Assert.Greater(stats.MaxHP, hpBefore);
    }

    [Test]
    public void TakeDamage_ReducesCurrentHP()
    {
        var stats = new PlayerStatsData();
        stats.TakeDamage(20);
        Assert.AreEqual(stats.MaxHP - 15, stats.CurrentHP);
    }

    [Test]
    public void TakeDamage_CannotGoBelowZero()
    {
        var stats = new PlayerStatsData();
        stats.TakeDamage(99999);
        Assert.AreEqual(0, stats.CurrentHP);
    }

    [Test]
    public void RestoreHP_CannotExceedMaxHP()
    {
        var stats = new PlayerStatsData();
        stats.TakeDamage(50);
        stats.RestoreHP(99999);
        Assert.AreEqual(stats.MaxHP, stats.CurrentHP);
    }

    [Test]
    public void XPRequiredForLevel_ScalesWithLevel()
    {
        var stats = new PlayerStatsData();
        int xpForLevel2 = stats.XPRequiredForNextLevel();
        stats.GainXP(xpForLevel2);
        int xpForLevel3 = stats.XPRequiredForNextLevel();
        Assert.Greater(xpForLevel3, xpForLevel2);
    }
}
