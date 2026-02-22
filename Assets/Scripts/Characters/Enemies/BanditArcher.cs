public class BanditArcher : BaseEnemyCharacter
{
    protected override void Awake()
    {
        base.Awake();
        InitActionCards();
        actionCardSystem.ShuffleCards();
    }

    private void InitActionCards()
    {
        // Move +0, Attack -1, Range +1, Immobilzed
        EnemyActionCard enemyActionCard1 = new EnemyActionCard("Bandit Archer 1", GetName(), 29, true);
        BaseActionData actionCard1Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard1Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange + 1;
        BaseActionData actionCard1Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard1Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard1Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange + 1;
        actionCard1Data2.AddEffect(new ImmobilizeEffect());

        enemyActionCard1.AddCardAction(actionCard1Data1);
        enemyActionCard1.AddCardAction(actionCard1Data2);

        // Move: +1, Attack: -1
        EnemyActionCard enemyActionCard2 = new EnemyActionCard("Bandit Archer 2", GetName(), 16, false);
        BaseActionData actionCard2Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard2Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange + 1;
        BaseActionData actionCard2Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard2Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard2Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard2.AddCardAction(actionCard2Data1);
        enemyActionCard2.AddCardAction(actionCard2Data2);

        // Move: +0, Attack +1, Range -1
        EnemyActionCard enemyActionCard3 = new EnemyActionCard("Bandit Archer 3", GetName(), 32, false);
        BaseActionData actionCard3Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard3Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard3Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard3Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 1;
        actionCard3Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange - 1;
        enemyActionCard3.AddCardAction(actionCard3Data1);
        enemyActionCard3.AddCardAction(actionCard3Data2);

        // Move: +0, Attack: +0
        EnemyActionCard enemyActionCard4 = new EnemyActionCard("Bandit Archer 4", GetName(), 31, false);
        BaseActionData actionCard4Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard4Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard4Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard4Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard4Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard4.AddCardAction(actionCard4Data1);
        enemyActionCard4.AddCardAction(actionCard4Data2);

        // Move: -1, Attack: +1
        EnemyActionCard enemyActionCard5 = new EnemyActionCard("Bandit Archer 5", GetName(), 44, false);
        BaseActionData actionCard5Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard5Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 1;
        BaseActionData actionCard5Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard5Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 1;
        actionCard5Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard5.AddCardAction(actionCard5Data1);
        enemyActionCard5.AddCardAction(actionCard5Data2);

        // Attack: -1, Target 2
        EnemyActionCard enemyActionCard6 = new EnemyActionCard("Bandit Archer 6", GetName(), 56, false);
        BaseActionData actionCard6Data1 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard6Data1.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard6Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        actionCard6Data1.TargetCount = 2;
        enemyActionCard6.AddCardAction(actionCard6Data1);

        // Attack: +1, Range: +1
        EnemyActionCard enemyActionCard7 = new EnemyActionCard("Bandit Archer 7", GetName(), 68, true);
        BaseActionData actionCard7Data1 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard7Data1.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 1;
        actionCard7Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange + 1;
        enemyActionCard7.AddCardAction(actionCard7Data1);


        actionCardSystem.AddCard(enemyActionCard1);
        actionCardSystem.AddCard(enemyActionCard2);
        actionCardSystem.AddCard(enemyActionCard3);
        actionCardSystem.AddCard(enemyActionCard4);
        actionCardSystem.AddCard(enemyActionCard4);
        actionCardSystem.AddCard(enemyActionCard5);
        actionCardSystem.AddCard(enemyActionCard6);
        actionCardSystem.AddCard(enemyActionCard7);
    }
}