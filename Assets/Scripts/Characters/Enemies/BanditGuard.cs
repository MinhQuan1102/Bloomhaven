public class BanditGuard : BaseEnemyCharacter
{
    protected override void Awake()
    {
        base.Awake();
        InitActionCards();
        actionCardSystem.ShuffleCards();
    }

    private void InitActionCards()
    {
        // Shield: 1, Retaliate: 2
        EnemyActionCard enemyActionCard1 = new EnemyActionCard("Bandit Guard 1", GetName(), 15, true);
        BaseActionData actionCard1Data1 = new BaseActionData(GetAction<ShieldAction>());
        actionCard1Data1.BuffAction.ShieldValue = 1;
        actionCard1Data1.Range = 0;
        BaseActionData actionCard1Data2 = new BaseActionData(GetAction<RetaliateAction>());
        actionCard1Data2.BuffAction.RetaliateValue = 2;
        actionCard1Data2.Range = 0;
        actionCard1Data2.BuffAction.RetaliateRange = 1;
        enemyActionCard1.AddCardAction(actionCard1Data1);
        enemyActionCard1.AddCardAction(actionCard1Data2);

        // Move: +1, Attack: -1
        EnemyActionCard enemyActionCard2 = new EnemyActionCard("Bandit Guard 2", GetName(), 30, false);
        BaseActionData actionCard2Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard2Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange + 1;
        BaseActionData actionCard2Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard2Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage - 1;
        actionCard2Data2.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseAttackRange;
        enemyActionCard2.AddCardAction(actionCard2Data1);
        enemyActionCard2.AddCardAction(actionCard2Data2);

        // Move: -1, Attack: +0 Range 2
        EnemyActionCard enemyActionCard3 = new EnemyActionCard("Bandit Guard 3", GetName(), 35, false);
        BaseActionData actionCard3Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard3Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 1;
        BaseActionData actionCard3Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard3Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard3Data2.Range = 2;
        enemyActionCard3.AddCardAction(actionCard3Data1);
        enemyActionCard3.AddCardAction(actionCard3Data2);

        // Move: +0, Attack: +0
        EnemyActionCard enemyActionCard4 = new EnemyActionCard("Bandit Guard 4", GetName(), 50, false);
        BaseActionData actionCard4Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard4Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange;
        BaseActionData actionCard4Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard4Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        enemyActionCard4.AddCardAction(actionCard4Data1);
        enemyActionCard4.AddCardAction(actionCard4Data2);

        // Move: -1, Attack: +1
        EnemyActionCard enemyActionCard5 = new EnemyActionCard("Bandit Guard 5", GetName(), 70, false);
        BaseActionData actionCard5Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard5Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 1;
        BaseActionData actionCard5Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard5Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage + 1;
        enemyActionCard5.AddCardAction(actionCard5Data1);
        enemyActionCard5.AddCardAction(actionCard5Data2);

        // Move: -1, Attack: +0, Strengthen Self
        EnemyActionCard enemyActionCard6 = new EnemyActionCard("Bandit Guard 6", GetName(), 55, false);
        BaseActionData actionCard6Data1 = new BaseActionData(GetAction<BaseMoveAction>());
        actionCard6Data1.Range = GetCharacterSO().GetEnemyStats(GetLevel()).BaseMoveRange - 1;
        BaseActionData actionCard6Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard6Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        BaseActionData actionCard6Data3 = new BaseActionData(GetAction<StrengthenAction>());
        actionCard6Data3.Range = 0;
        enemyActionCard6.AddCardAction(actionCard6Data1);
        enemyActionCard6.AddCardAction(actionCard6Data2);
        enemyActionCard6.AddCardAction(actionCard6Data3);

        // Shield: 1 Self, Attack: +0 Poison
        EnemyActionCard enemyActionCard7 = new EnemyActionCard("Bandit Guard 7", GetName(), 15, false);
        BaseActionData actionCard7Data1 = new BaseActionData(GetAction<ShieldAction>());
        actionCard7Data1.Range = 0;
        actionCard7Data1.BuffAction.ShieldValue = 1;
        BaseActionData actionCard7Data2 = new BaseActionData(GetAction<BaseAttackAction>());
        actionCard7Data2.AttackAction.Damage = GetCharacterSO().GetEnemyStats(GetLevel()).BaseDamage;
        actionCard7Data2.AddEffect(new PoisonEffect());
        enemyActionCard7.AddCardAction(actionCard7Data1);
        enemyActionCard7.AddCardAction(actionCard7Data2);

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