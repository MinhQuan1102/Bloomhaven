public class LivingBones : BaseEnemyCharacter
{
    protected override void Awake()
    {
        base.Awake();
        InitActionCards();
        actionCardSystem.ShuffleCards();
    }

    private void InitActionCards()
    {
        // Attack +2
        EnemyActionCard enemyActionCard1 = new EnemyActionCard("Living Bones 1", GetName(), 81, false);
        BaseActionData actionCard1Data1 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard1Data1.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 2;
        actionCard1Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        actionCard1Data1.TargetCount = GetCharacterSO().GetEnemyStats(GetLevel()).BaseTargetCount;
        enemyActionCard1.AddCardAction(actionCard1Data1);

        // Move: +1, Attack: -1
        EnemyActionCard enemyActionCard2 = new EnemyActionCard("Living Bones 2", GetName(), 25, false);
        BaseActionData actionCard2Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard2Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange + 1;
        BaseActionData actionCard2Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard2Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard2Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        actionCard2Data2.TargetCount = GetCharacterSO().GetEnemyStats(GetLevel()).BaseTargetCount;
        enemyActionCard2.AddCardAction(actionCard2Data1);
        enemyActionCard2.AddCardAction(actionCard2Data2);

        // Move: -2, Attack: +0, Heal 2 Self
        EnemyActionCard enemyActionCard3 = new EnemyActionCard("Living Bones 3", GetName(), 20, true);
        BaseActionData actionCard3Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard3Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 2;
        BaseActionData actionCard3Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard3Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard3Data2.TargetCount = GetCharacterSO().GetEnemyStats(GetLevel()).BaseTargetCount;
        BaseActionData actionCard3Data3 = new BaseActionData(GetAction<HealAction>());
        actionCard3Data3.BuffAction.HealValue = 2;
        actionCard3Data3.Range = 0;
        enemyActionCard3.AddCardAction(actionCard3Data1);
        enemyActionCard3.AddCardAction(actionCard3Data2);
        enemyActionCard3.AddCardAction(actionCard3Data3);

        // Move: +0, Attack: +0
        EnemyActionCard enemyActionCard4 = new EnemyActionCard("Living Bones 4", GetName(), 45, false);
        BaseActionData actionCard4Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard4Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard4Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard4Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard4Data2.TargetCount = GetCharacterSO().GetEnemyStats(GetLevel()).BaseTargetCount;
        enemyActionCard4.AddCardAction(actionCard4Data1);
        enemyActionCard4.AddCardAction(actionCard4Data2);

        // Move: -1, Attack: +1
        EnemyActionCard enemyActionCard5 = new EnemyActionCard("Living Bones 5", GetName(), 64, false);
        BaseActionData actionCard5Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard5Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 1;
        BaseActionData actionCard5Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard5Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 1;
        actionCard5Data2.TargetCount = GetCharacterSO().GetEnemyStats(GetLevel()).BaseTargetCount;
        enemyActionCard5.AddCardAction(actionCard5Data1);
        enemyActionCard5.AddCardAction(actionCard5Data2);

        // Shield: 1, Heal: 2 Self
        EnemyActionCard enemyActionCard6 = new EnemyActionCard("Living Bones 6", GetName(), 12, true);
        BaseActionData actionCard6Data1 = new BaseActionData(GetAction<ShieldAction>());
        actionCard6Data1.Range = 0;
        actionCard6Data1.BuffAction.ShieldValue = 1;
        BaseActionData actionCard6Data2 = new BaseActionData(GetAction<HealAction>());
        actionCard6Data2.Range = 0;
        actionCard6Data2.BuffAction.HealValue = 2;
        enemyActionCard6.AddCardAction(actionCard6Data1);
        enemyActionCard6.AddCardAction(actionCard6Data2);

        actionCardSystem.AddCard(enemyActionCard1);
        actionCardSystem.AddCard(enemyActionCard2);
        actionCardSystem.AddCard(enemyActionCard3);
        actionCardSystem.AddCard(enemyActionCard4);
        actionCardSystem.AddCard(enemyActionCard4);
        actionCardSystem.AddCard(enemyActionCard4);
        actionCardSystem.AddCard(enemyActionCard5);
        actionCardSystem.AddCard(enemyActionCard6);
    }
}