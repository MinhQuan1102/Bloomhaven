using System;

[Serializable]
public class EnemyLevelStats
{
    public int MaxHealth;
    public int BaseDamage;
    public int BaseAttackRange = 1;
    public int BaseMoveRange;
    public int BaseShieldValue = 0;
    public int BaseRetaliateValue = 0;
    public int BaseRetaliateRange = 0;
    public int BaseTargetCount = 1;
    public EStatusEffect BaseEffect = EStatusEffect.None;
}