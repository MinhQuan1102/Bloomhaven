using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using UnityEngine;

public class BaseAttackAction : BaseAction
{
    public event EventHandler OnStartMeleeAttacking;
    public event EventHandler OnStartRangedAttacking;
    public static event EventHandler OnAnyHit;
    [SerializeField] private BaseProjectile projectile;
    [SerializeField] private Transform projectileStartPointTransform;
    private enum State
    {
        BeforeHit,
        AfterHit,
        BeforeTakeDamage
    }
    protected List<BaseCharacter> listTargetEnemy = new();
    protected List<GridPosition> listTargetGridPosition = new();
    private const float ROTATE_SPEED = 20f;
    private State state;
    private float stateTimer;
    protected int currentEnemyIndex;
    protected BaseActionData actionData;
    protected BaseCharacter TargetEnemy => listTargetEnemy[currentEnemyIndex];
    private int damageDealt; // Tổng Damage gây ra sau khi đã áp dụng Attack Modifier và trừ giáp
    private int damage; // Damage cơ bản của đòn đánh
    private int bonusDamageCardEffect; // Damage Buff từ hiệu ứng lá bài
    private int bonusDamageWithCondition; // Damage Buff nếu thỏa mãn điều kiện nào đó
    private int modifiedAttackValue;
    private int attackValueMultiplier = 1;
    public int EnemyRetaliateValue => TargetEnemy.GetRetaliateValue();
    protected int TotalDamageToDeal => (damage + bonusDamageCardEffect + bonusDamageWithCondition) * attackValueMultiplier;
    protected bool IsMeleeAttack => Range == 1;
    protected bool hasAppliedCardBonusAttack = false;
    protected bool hasAppliedCardMultiplierAttack = false;
    public bool IsInstantKill => actionData.AttackAction.IsInstantKill;
    private bool isPushAfterHit;
    private bool isHandlingRetalliate;
    private bool isInRetaliateRange;
    private int pushRange;

    protected void Update()
    {
        if (!isActive) return;
        stateTimer -= Time.deltaTime;
        switch(state)
        {
            case State.BeforeHit:
                Vector3 aimDirection = (TargetEnemy.GetWorldPosition() - character.GetWorldPosition()).normalized;
                transform.forward = Vector3.Lerp(transform.forward, aimDirection, ROTATE_SPEED * Time.deltaTime);
                break;
            case State.AfterHit:
                break;
        }
        if (stateTimer <= 0)
        {
            NextState();
        }
    }

    public virtual void NextState()
    {
        if (currentEnemyIndex > listTargetEnemy.Count)
        {
            EndAction();
            return;
        }
        switch (state)
        {
            case State.BeforeHit:
                state = State.BeforeTakeDamage;
                stateTimer = 0.5f;
                if (IsMeleeAttack)
                {
                    HandleAttack(TargetEnemy);
                }
                else
                {
                    BaseProjectile grenadeTransform = Instantiate(projectile, projectileStartPointTransform.position, Quaternion.identity);                    
                    grenadeTransform.Setup(listTargetEnemy[currentEnemyIndex].GetGridPosition(), () => HandleAttack(TargetEnemy));
                }
                break;
            case State.BeforeTakeDamage:
                state = State.AfterHit;
                stateTimer = 0.5f;
                if ((character.IsEnemy() && damageDealt > 0) || isHandlingRetalliate)
                {
                    stateTimer = 9999f;
                }
                break;
            case State.AfterHit:
                currentEnemyIndex++;
                EndAction();
                if (actionData.AttackAction.IsPush)
                {
                    PushAction pushAction = character.GetAction<PushAction>();
                    CharacterActionManager.Instance.SetSelectedAction(pushAction);
                    pushAction.TakeAction(TargetEnemy.GetGridPosition(), null);
                    pushAction.SetIsAfterAttack(true);
                }
                else
                {
                    if (currentEnemyIndex >= listTargetEnemy.Count)
                    {
                        DOVirtual.DelayedCall(0.5f, () => CompleteAction());
                        UpdateFocusTargetEnemyVisual(false);
                        // CompleteAction();
                    }
                    else
                    {
                        ConfirmAction();    
                    }
                }
              
                break;
        }
    }

    private void HandleAttack(BaseCharacter targetEnemy)
    {
        OnAnyHit?.Invoke(this, EventArgs.Empty);
        // Instant Kill
        if (actionData.AttackAction.IsInstantKill)
        {
            targetEnemy.InstantKill();
            return;
        }
        // Tính damage
        int shieldAmount = targetEnemy.GetShieldValue();
        int mitigateValue = 0;
        foreach(IOnTakeDamageEffect defenseBonus in targetEnemy.GetListBonusDefenseEffect())
        {
            if (defenseBonus is CardBonusDefense cardBonusDefense)
            {
                // if (defenseBonus.HasRemainingUse() || defenseBonus.IsAppliedThisTurnOnly())
                // {
                //     mitigateValue += defenseBonus.GetMitigatedDamage();
                // }
                if (cardBonusDefense.IsNegateAllDamage)
                {
                    mitigateValue = modifiedAttackValue;
                }
                else if (cardBonusDefense.MitigatedDamage > 0)
                {
                    mitigateValue += cardBonusDefense.MitigatedDamage;
                }
                HandleConsumeCardBonusDefense(defenseBonus);
            }
        }
        
        int outputDamage = Math.Max(0, modifiedAttackValue - shieldAmount - mitigateValue);
        int distance = GridUtils.Distance(character.GetGridPosition(), targetEnemy.GetGridPosition());
        isInRetaliateRange = distance <= targetEnemy.GetRetaliateRange() && targetEnemy.IsAlive() && targetEnemy.GetRetaliateValue() > 0;
        damageDealt = outputDamage;

        // Địch đánh
        if (targetEnemy is BaseHeroCharacter hero && outputDamage > 0)
        {
           
            hero.BeforeTakeDamage(EDamageType.Attack, outputDamage);
            if (isInRetaliateRange)
            {
                character.TakeDamage(EnemyRetaliateValue);
            }
        }
        // Hero đánh
        else
        {
            targetEnemy.TakeDamage(outputDamage);
            if (isInRetaliateRange)
            {
                if (character is BaseHeroCharacter heroo)
                {
                    heroo.BeforeTakeDamage(EDamageType.Retaliate, EnemyRetaliateValue); 
                    isHandlingRetalliate = true; 
                }
            }
            else
            {
                isHandlingRetalliate = false; 
            }
        }
        // Apply hiệu ứng
        foreach(IActionEffect actionEffect in actionData.ListEffect)
        {
            actionEffect.Apply(targetEnemy);
        }
        HandleConsumeCardBonusAttack();
        // Bị phản dame nếu trong tầm phản
       
    }

    protected int CalculateDamage(BaseCharacter target)
    {
        int conditionalBonusAttack = 0;
        int conditionalBonusMultiplier = 1;
        foreach(IBonusWithCondition bonusWithCondition in actionData.AttackAction.ListBonusWithCondition)
        {
            ActionContext actionContext = new ActionContext(character, target, actionData);
            if (bonusWithCondition.CanApply(actionContext))
            {
                bonusWithCondition.Apply(actionContext);
                conditionalBonusAttack += actionContext.AttackModifier;
                actionData.AttackAction.IsInstantKill = actionContext.IsInstantKill; 
            }
            foreach(IActionEffect actionEffect in actionContext.ListActionEffect)
            {
                actionData.ListEffect.Add(actionEffect);
            }
        }
        foreach(IOnAttackEffect bonusAttackEffect in character.GetListAttackBonusEffect())
        {
            ActionContext actionContext = new ActionContext(character, target, actionData);
            if ((bonusAttackEffect.HasRemainingUse() || bonusAttackEffect.IsAppliedThisRoundOnly()) && bonusAttackEffect.CanApply(actionContext))
            {
                if (bonusAttackEffect.GetBonusDamage() > 0)
                {
                    conditionalBonusAttack += bonusAttackEffect.GetBonusDamage();  
                }
                if (bonusAttackEffect.IsDoubleAttackValue())
                {
                    conditionalBonusMultiplier = 2;
                }
            }
            foreach(IActionEffect statusEffect in bonusAttackEffect.GetListActionEffect())
            {
                actionData.ListEffect.Add(statusEffect);
            }
        }
        return (damage + bonusDamageCardEffect + conditionalBonusAttack)
            * attackValueMultiplier * conditionalBonusMultiplier;
    }

    private void HandleConsumeCardBonusAttack()
    {
        foreach (IOnAttackEffect bonusAttackEffect in character.GetListAttackBonusEffect())
        {
            if (bonusAttackEffect.HasRemainingUse())
            {
                bonusAttackEffect.Consume();
            }
            else
            {
                if (bonusAttackEffect is CardBonusEffect bonusEffect)
                {
                    character.RemoveBonusEffect(bonusEffect);
                }
            }
        }
    }

    private void HandleConsumeCardBonusDefense(IOnTakeDamageEffect cardBonusDefense)
    {
        if (cardBonusDefense.HasRemainingUse())
        {
            cardBonusDefense.Consume();
        }
        else
        {
            if (cardBonusDefense is CardBonusEffect bonusEffect)
            {
                character.RemoveBonusEffect(bonusEffect);
            }
        }
        
    }


    public override string GetActionName(BaseActionData actionData)
    {
        if (!actionData.AttackAction.IsInstantKill && actionData.AttackAction.Damage > 0)
        {
            return $"Attack {actionData.AttackAction.Damage}";
        }
        else
        {
            return "";
        }
    }

    public override string GetActionDesc(BaseActionData actionData)
    {
        StringBuilder sb = new StringBuilder();

        if (!actionData.AttackAction.IsInstantKill)
        {
            if (actionData.Range > 1)
            {
                sb.AppendLine($"Range {actionData.Range}");
            }

            if (actionData.TargetCount > 1)
            {
                sb.AppendLine($"Target {actionData.TargetCount}");
            }
        }
        else
        {
            sb.AppendLine("Kill one adjacent enemy");
        }

        foreach (IActionEffect effect in actionData.ListEffect)
        {
            sb.AppendLine(effect.GetEffectName());
        }
        return sb.ToString().TrimEnd();
    }

    public override bool CanPerformAction(out string message)
    {
        if (character.ContainsEffect(EStatusEffect.Disarmed))
        {
            message = character.GetCharacterSO().Name + " is disarmed";
            return false;
        }
        return base.CanPerformAction(out message);
    }

    public override void Setup(BaseActionData actionData)
    {
        SetRange(actionData.Range);
        this.actionData = actionData;
        damage = actionData.AttackAction.Damage;
        targetCount = actionData.TargetCount;
        isPushAfterHit = actionData.AttackAction.IsPush;
        pushRange = actionData.AttackAction.PushRange;

    }

    protected override bool IsGridPositionValidToTakeAction(GridPosition gridPosition)
    {
        return LevelGrid.Instance.IsValidGridPosition(gridPosition) && 
            LevelGrid.Instance.HasAnyCharacterOnGridPosition(gridPosition) &&
            LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition).IsEnemy() != character.IsEnemy() &&
            !LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition).IsInvisible();

    }
    
    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        // listTargetEnemy.Clear();
        if (listTargetGridPosition.Contains(gridPosition)) return;
        if (listTargetGridPosition.Count >= targetCount) return;
        if (!IsGridPositionValidToTakeAction(gridPosition)) return;
        BaseCharacter enemy = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition);
        this.onActionComplete = onActionComplete;
        listTargetGridPosition.Add(gridPosition);
        listTargetEnemy.Add(enemy);
        ActionContext actionContext = new ActionContext(character, LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition), actionData);
        foreach(IBonusWithCondition bonusWithCondition in actionData.AttackAction.ListBonusWithCondition)
        {
            if (!bonusWithCondition.IsOptional() && !bonusWithCondition.CanApply(actionContext))
            {
                UIInGameManager.Instance.SetActiveNotiMessage(true, "Conditions are not met");
                return;
            }
        }

        // foreach(IOnAttackEffect bonusAttackEffect in character.GetListAttackBonusEffect())
        // {
        //     if ((bonusAttackEffect.HasRemainingUse() || bonusAttackEffect.IsAppliedThisRoundOnly()) && bonusAttackEffect.CanApply(actionContext))
        //     {
        //         if (bonusAttackEffect.GetBonusDamage() > 0 && !hasAppliedCardBonusAttack)
        //         {
        //             bonusDamageCardEffect += bonusAttackEffect.GetBonusDamage();  
        //             hasAppliedCardBonusAttack = true;
        //         }
        //         if (bonusAttackEffect.IsDoubleAttackValue() && !hasAppliedCardMultiplierAttack)
        //         {
        //             attackValueMultiplier = 2;
        //             hasAppliedCardMultiplierAttack = true;
        //         }
        //     }
        //     else
        //     {
        //         if (hasAppliedCardBonusAttack)
        //         {
        //             bonusDamageCardEffect -= bonusAttackEffect.GetBonusDamage();
        //             hasAppliedCardBonusAttack = false;
        //         }
        //         if (hasAppliedCardMultiplierAttack)
        //         {
        //             attackValueMultiplier = 1;
        //             hasAppliedCardMultiplierAttack = false;
        //         }
        //     }
        // }
        UpdateFocusTargetEnemyVisual(true);
        bool canSelectMoreTargets = listTargetGridPosition.Count < actionData.TargetCount;
        OnSelectTarget?.Invoke(listTargetGridPosition, CalculateDamage(enemy), canSelectMoreTargets);
    }

    public override void ConfirmAction()
    {
        base.ConfirmAction();
        if (listTargetEnemy.Count == 0) return;
        if (currentEnemyIndex >= listTargetEnemy.Count)
        {
            CompleteAction();
        }
        else
        {
            bool hasStrengthen = character.ContainsEffect(EStatusEffect.Strengthen);
            bool hasWeaken     = character.ContainsEffect(EStatusEffect.Weaken);

            if (!IsInstantKill)
            {
                modifiedAttackValue = character.GetModifiedAttackValue(CalculateDamage(TargetEnemy), TargetEnemy, hasStrengthen, hasWeaken);
            }
            if (IsMeleeAttack)
            {
                OnStartMeleeAttacking?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                OnStartRangedAttacking?.Invoke(this, EventArgs.Empty);
            }
            UpdateFocusTargetEnemyVisual(true);
            state = State.BeforeHit;
            stateTimer = 1f;
            StartAction(onActionComplete);
        }
    }

    public override void CancelAction()
    {
        base.CancelAction();
        ResetAction();
    }

    public override void ResetAction()
    {
        UpdateFocusTargetEnemyVisual(false);
        hasAppliedCardMultiplierAttack = false;
        hasAppliedCardMultiplierAttack = false;
        currentEnemyIndex = 0;
        bonusDamageWithCondition = 0;
        bonusDamageCardEffect = 0;
        attackValueMultiplier = 1;
        listTargetEnemy.Clear();
        listTargetGridPosition.Clear();
    }

    public override void ClearTarget()
    {
        base.ClearTarget();
        UpdateFocusTargetEnemyVisual(false);
        hasAppliedCardMultiplierAttack = false;
        hasAppliedCardMultiplierAttack = false;
        bonusDamageWithCondition = 0;
        bonusDamageCardEffect = 0;
        attackValueMultiplier = 1;
        actionData.ListEffect.Clear();
        listTargetEnemy.Clear();
        listTargetGridPosition.Clear();
    }

    protected void UpdateFocusTargetEnemyVisual(bool isFocus)
    {
        foreach(BaseCharacter character in listTargetEnemy)
        {
            if (isFocus)
            {
                character.Focus();
            }
            else
            {
                character.Unfocus();
            }
        }
    }

    public override List<GridPosition> GetValidPositionsForAction()
    {
        GridPosition currentGridPosition = character.GetGridPosition();
        foreach(GridPosition gp in GetValidActionGridPositionList(currentGridPosition, Range))
        {
        }
        return GetValidActionGridPositionList(currentGridPosition, Range);
    }


    #region AI
    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        BaseCharacter target = LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition);
        int actionValue = 100 + Mathf.RoundToInt((1 - target.GetInitiativeValue()) * 100);
        if (target.IsInvisible()) actionValue = 0;
        LevelGrid.Instance.SetActionValueAtGridPosition(gridPosition, actionValue);

        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = actionValue
        };
    }

    public override List<GridPosition> GetValidPositionsForActionAI()
    {
        GridPosition currentGridPosition = character.GetGridPosition();
        return GetValidActionGridPositionList(currentGridPosition, Range);
    }

    public override void TakeActionAI(List<GridPosition> listGridPosition, Action onActionComplete)
    {
        this.onActionComplete = onActionComplete;
        listTargetEnemy.Clear();
        foreach(GridPosition gridPosition in listGridPosition)
        {
            listTargetEnemy.Add(LevelGrid.Instance.GetCharacterAtGridPosition(gridPosition));
            
        }
        ConfirmAction();
    }
    #endregion

    #region Getters and Setters
    #endregion
}

