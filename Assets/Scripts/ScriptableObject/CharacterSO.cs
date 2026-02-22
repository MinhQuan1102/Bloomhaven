using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class CharacterSO : ScriptableObject
{
    public string Name;
    public Sprite Avatar;
    public Sprite Icon;
    public Sprite CardBackground;
    public int MaxAbilityCard;
    public string Key;
    public List<HeroLevelStats> HeroLevelStats;
    public List<EnemyLevelStats> EnemyLevelStats;

    public HeroLevelStats GetHeroStats(int level)
    {
        return HeroLevelStats[level - 1];
    }

    public EnemyLevelStats GetEnemyStats(int level)
    {
        return EnemyLevelStats[level - 1];
    }
}
