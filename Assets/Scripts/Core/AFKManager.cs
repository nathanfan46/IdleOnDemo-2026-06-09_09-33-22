using UnityEngine;

public struct AfkWaveProgress
{
    public int Universe;
    public int WaveIndex;
    public int WavesCleared;
    public int WavesUntilEnd;
    public bool ReachedPortal;
    public float Seconds;

    public int TotalWavesInUniverse =>
        AFKManager.GetWaveCount(Universe);

    public int DisplayWave =>
        SaveManager.GetDisplayWave(WaveIndex, TotalWavesInUniverse);
}

public struct AFKResult
{
    public int XP;
    public int SilverAsteroids;
    public int RedAsteroids;
    public float Seconds;
    public int WavesCleared;
    public int StartUniverse;
    public int ResultUniverse;
    public int ResultDisplayWave;
    public int ResultTotalWaves;
    public bool ReachedPortal;

    public string UniversePath => AFKManager.FormatUniversePath(StartUniverse, ResultUniverse);
    public bool CrossedUniverses => ResultUniverse > StartUniverse;
}

public static class AFKManager
{
    public const float SecondsPerWave = 5f;
    public const float ShortAfkCapSeconds = 10f;
    static readonly int[] WavesPerUniverse = { 5, 7, 8 };
    const int LastUniverse = 3;

    public static int GetWaveCount(int universe)
    {
        if (universe < 1 || universe > WavesPerUniverse.Length)
            return WavesPerUniverse[WavesPerUniverse.Length - 1];
        return WavesPerUniverse[universe - 1];
    }

    public static int CountWavesUntilGameEnd(int universe, int waveIndex)
    {
        int total = 0;
        for (int u = universe; u <= WavesPerUniverse.Length; u++)
        {
            int count = WavesPerUniverse[u - 1];
            total += u == universe
                ? RemainingWavesInUniverse(count, waveIndex)
                : count;
        }
        return total;
    }

    /// <summary>Waves left to finish the current universe (includes the wave currently in progress).</summary>
    public static int RemainingWavesInUniverse(int totalWaves, int waveIndex)
    {
        if (totalWaves <= 0) return 0;
        if (waveIndex >= totalWaves) return 0;

        if (waveIndex <= 0) return totalWaves;

        int displayWave = waveIndex + 1;
        if (displayWave >= totalWaves) return 1;

        return totalWaves - displayWave;
    }

    public static AfkWaveProgress SimulateWaveProgress(
        int universe,
        int waveIndex,
        float afkSeconds,
        bool guaranteeMinimumWave = false)
    {
        universe = Mathf.Clamp(universe, 1, LastUniverse);
        waveIndex = Mathf.Max(0, waveIndex);

        if (IsAtGameEnd(universe, waveIndex))
        {
            return BuildProgress(universe, waveIndex, 0, 0, true, afkSeconds);
        }

        int wavesUntilEnd = CountWavesUntilGameEnd(universe, waveIndex);
        if (wavesUntilEnd <= 0)
            return BuildProgress(universe, waveIndex, 0, 0, IsAtGameEnd(universe, waveIndex), afkSeconds);

        int wavesToSimulate = ResolveWavesToSimulate(afkSeconds, wavesUntilEnd, guaranteeMinimumWave);

        int u = universe;
        int w = waveIndex;
        int remaining = wavesToSimulate;

        while (remaining > 0 && u <= LastUniverse)
        {
            int total = WavesPerUniverse[u - 1];
            int remInU = RemainingWavesInUniverse(total, w);

            if (remInU <= 0)
            {
                if (w >= total && u < LastUniverse)
                {
                    u++;
                    w = 0;
                    remaining--;
                    if (remaining <= 0)
                        break;
                    continue;
                }

                break;
            }

            if (remaining >= remInU)
            {
                remaining -= remInU;
                w = total;
                if (u >= LastUniverse)
                {
                    u = LastUniverse;
                    break;
                }

                u++;
                w = 0;
            }
            else
            {
                w += remaining;
                remaining = 0;
            }
        }

        bool reachedPortal = u >= LastUniverse && w >= WavesPerUniverse[LastUniverse - 1];
        if (reachedPortal)
            return BuildProgress(LastUniverse, WavesPerUniverse[LastUniverse - 1], wavesToSimulate, wavesUntilEnd, true, afkSeconds);

        int maxFightIndex = WavesPerUniverse[u - 1] - 1;
        w = Mathf.Clamp(w, 0, maxFightIndex);
        return BuildProgress(u, w, wavesToSimulate, wavesUntilEnd, false, afkSeconds);
    }

    static int ResolveWavesToSimulate(float afkSeconds, int wavesUntilEnd, bool guaranteeMinimumWave)
    {
        if (guaranteeMinimumWave && afkSeconds < ShortAfkCapSeconds)
            return Mathf.Min(1, wavesUntilEnd);

        int wavesFromTime = Mathf.FloorToInt(afkSeconds / SecondsPerWave);
        int wavesToSimulate = Mathf.Min(wavesUntilEnd, wavesFromTime);
        if (guaranteeMinimumWave)
            wavesToSimulate = Mathf.Max(1, wavesToSimulate);

        return wavesToSimulate;
    }

    static bool IsAtGameEnd(int universe, int waveIndex) =>
        universe >= LastUniverse && waveIndex >= WavesPerUniverse[LastUniverse - 1];

    public static string FormatUniversePath(int startUniverse, int endUniverse)
    {
        startUniverse = Mathf.Clamp(startUniverse, 1, LastUniverse);
        endUniverse = Mathf.Clamp(endUniverse, 1, LastUniverse);
        if (endUniverse <= startUniverse)
            return $"U{endUniverse}";

        var parts = new System.Collections.Generic.List<string>(endUniverse - startUniverse + 1);
        for (int u = startUniverse; u <= endUniverse; u++)
            parts.Add($"U{u}");
        return string.Join(" → ", parts);
    }

    static AfkWaveProgress BuildProgress(
        int universe,
        int waveIndex,
        int wavesCleared,
        int wavesUntilEnd,
        bool reachedPortal,
        float seconds)
    {
        return new AfkWaveProgress
        {
            Universe = universe,
            WaveIndex = waveIndex,
            WavesCleared = wavesCleared,
            WavesUntilEnd = wavesUntilEnd,
            ReachedPortal = reachedPortal,
            Seconds = seconds
        };
    }

    public static AFKResult Calculate(
        int savedLevel,
        float afkSeconds,
        int universe,
        int waveIndex,
        bool guaranteeMinimumWave = false)
    {
        if (afkSeconds <= 0f)
            return default;

        var progress = SimulateWaveProgress(universe, waveIndex, afkSeconds, guaranteeMinimumWave);
        int level = Mathf.Max(1, savedLevel);
        int xpPerWave = 20 + level * 4;
        int waveXp = progress.WavesCleared * xpPerWave;

        int silver = Mathf.Max(0, Mathf.FloorToInt(afkSeconds / 60f));
        int red = 0;
        if (universe >= 2)
            red = Mathf.Max(0, Mathf.FloorToInt(afkSeconds / 90f));

        return new AFKResult
        {
            XP = waveXp,
            SilverAsteroids = silver,
            RedAsteroids = red,
            Seconds = afkSeconds,
            WavesCleared = progress.WavesCleared,
            StartUniverse = universe,
            ResultUniverse = progress.Universe,
            ResultDisplayWave = progress.DisplayWave,
            ResultTotalWaves = progress.TotalWavesInUniverse,
            ReachedPortal = progress.ReachedPortal
        };
    }
}
