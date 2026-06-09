using UnityEngine;

[System.Serializable]
public class WaveEntry
{
    public MonsterDefinition monster;
    public int count;
}

[CreateAssetMenu(fileName = "NewWave", menuName = "IdleOn/Wave")]
public class WaveDefinition : ScriptableObject
{
    public WaveEntry[] enemies;
    public float spawnInterval;
    public float statMultiplier;
}
