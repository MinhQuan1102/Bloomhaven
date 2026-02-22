public class CaveBear : BaseEnemyCharacter
{
    protected override void Awake()
    {
        base.Awake();
        InitActionCards();
        actionCardSystem.ShuffleCards();
    }

    private void InitActionCards()
    {
        // Shield: 1, Retaliate: 2, Heal 2 Self
        EnemyActionCard enemyActionCard1 = new EnemyActionCard("Cave Bear 1", GetName(), 15, false);
        BaseActionData actionCard1Data1 = new BaseActionData(GetAction<ShieldAction>());
        actionCard1Data1.BuffAction.ShieldValue = 1;
        actionCard1Data1.Range = 0;
        BaseActionData actionCard1Data2 = new BaseActionData(GetAction<RetaliateAction>());
        actionCard1Data2.BuffAction.RetaliateValue = 2;
        actionCard1Data2.Range = 0;
        actionCard1Data2.BuffAction.RetaliateRange = 1;
        BaseActionData actionCard1Data3 = new BaseActionData(GetAction<HealAction>());
        actionCard1Data3.BuffAction.HealValue = 2;
        actionCard1Data3.Range = 0;
        enemyActionCard1.AddCardAction(actionCard1Data1);
        enemyActionCard1.AddCardAction(actionCard1Data2);
        enemyActionCard1.AddCardAction(actionCard1Data3);

        // Move: +1, Attack: -1
        EnemyActionCard enemyActionCard2 = new EnemyActionCard("Cave Bear 2", GetName(), 13, false);
        BaseActionData actionCard2Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard2Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange + 1;
        BaseActionData actionCard2Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard2Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard2Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard2.AddCardAction(actionCard2Data1);
        enemyActionCard2.AddCardAction(actionCard2Data2);

        // Move: -1, Attack: -1 Immobilized
        EnemyActionCard enemyActionCard3 = new EnemyActionCard("Cave Bear 3", GetName(), 14, false);
        BaseActionData actionCard3Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard3Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 1;
        BaseActionData actionCard3Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard3Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard3Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        actionCard3Data2.AddEffect(new ImmobilizeEffect());
        enemyActionCard3.AddCardAction(actionCard3Data1);
        enemyActionCard3.AddCardAction(actionCard3Data2);

        // Attack +1 Burn
        EnemyActionCard enemyActionCard4 = new EnemyActionCard("Cave Bear 4", GetName(), 34, true);
        BaseActionData actionCard4Data1 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard4Data1.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 1;
        actionCard4Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;        
        actionCard4Data1.AddEffect(new BurnEffect());
        enemyActionCard4.AddCardAction(actionCard4Data1);

        // Move: +0, Attack + 0
        EnemyActionCard enemyActionCard5 = new EnemyActionCard("Cave Bear 5", GetName(), 41, false);
        BaseActionData actionCard5Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard5Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard5Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard5Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard5Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard5.AddCardAction(actionCard5Data1);
        enemyActionCard5.AddCardAction(actionCard5Data2);

        // Attack: -1, Move: -2, Attack -1
        EnemyActionCard enemyActionCard6 = new EnemyActionCard("Cave Bear 6", GetName(), 80, true);
        BaseActionData actionCard6Data1 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard6Data1.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard6Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard6Data2 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard6Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 2;
        BaseActionData actionCard6Data3 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard6Data3.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard6Data3.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        actionCard6Data3.AddEffect(new BurnEffect());
        enemyActionCard6.AddCardAction(actionCard6Data1);
        enemyActionCard6.AddCardAction(actionCard6Data2);
        enemyActionCard6.AddCardAction(actionCard6Data3);

        // Move: +0, Attack - 1, Target 2
        EnemyActionCard enemyActionCard7 = new EnemyActionCard("Cave Bear 7", GetName(), 61, false);
        BaseActionData actionCard7Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard7Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard7Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard7Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard7Data2.TargetCount = 2;
        actionCard7Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard7.AddCardAction(actionCard7Data1);
        enemyActionCard7.AddCardAction(actionCard7Data2);

        actionCardSystem.AddCard(enemyActionCard1);
        actionCardSystem.AddCard(enemyActionCard2);
        actionCardSystem.AddCard(enemyActionCard3);
        actionCardSystem.AddCard(enemyActionCard4);
        actionCardSystem.AddCard(enemyActionCard5);
        actionCardSystem.AddCard(enemyActionCard6);
        actionCardSystem.AddCard(enemyActionCard7);
      
    }
}