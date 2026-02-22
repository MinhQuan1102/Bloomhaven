using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(StatusEffectSystem))]
[RequireComponent(typeof(AttackModifierSystem))]
[RequireComponent(typeof(ShieldSystem))]
[RequireComponent(typeof(CardBonusEffectSystem))]
public abstract class BaseCharacter : MonoBehaviour
{
    public static event EventHandler OnAnyCharacterDead;
    public event Action<List<AttackModifierCard>> OnAttackModifierCardDrawn;
    [SerializeField] private CharacterSO characterSO;
    [SerializeField] int level;
    private Queue<BaseActionData> actionQueue = new();
    private BaseAction[] baseActionArray;
    protected GridPosition gridPosition;
    protected HealthSystem healthSystem;
    protected ShieldSystem shieldSystem;
    protected StatusEffectSystem statusEffectSystem;
    protected AttackModifierSystem attackModifierSystem;
    protected CardBonusEffectSystem cardBonusEffectSystem;
    private int initiativeValue;
    private int actionDoneCount;

    protected virtual void Awake()
    {
        baseActionArray = GetComponents<BaseAction>();
        healthSystem = GetComponent<HealthSystem>();
        shieldSystem = GetComponent<ShieldSystem>();
        statusEffectSystem = GetComponent<StatusEffectSystem>();
        attackModifierSystem = GetComponent<AttackModifierSystem>();
        cardBonusEffectSystem = GetComponent<CardBonusEffectSystem>();
    }

    private void Start()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        // LevelGrid.Instance.AddCharacterAtGridPosition(gridPosition, this);
        CardSelectionManager.Instance.OnSelectedHeroForActionCardChanged += CardSelectionManager_OnSelectedHeroForActionCardChanged;
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged; 
        TurnManager.Instance.OnRoundChanged += TurnManager_OnRoundChanged; 
        healthSystem.OnDead += HealthSystem_OnDead;
    }


    protected void Update()
    {
        GridPosition newGridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        if (newGridPosition != gridPosition)
        {
            GridPosition oldGridPosition = gridPosition;
            gridPosition = newGridPosition;
            LevelGrid.Instance.AddCharacterAtGridPosition(newGridPosition, this);
            LevelGrid.Instance.RemoveCharacterAtGridPosition(oldGridPosition, this);

            // Check trap
            if (LevelGrid.Instance.HasAnyGridContentOnGridPosition(newGridPosition)
                && LevelGrid.Instance.GetGridContentAtGridPosition(newGridPosition) is Trap trap
            )
            {
                if (this is BaseHeroCharacter hero)
                {
                    CharacterActionManager.Instance.SetTargetCharacter(hero);
                }
                BaseMoveAction move = GetAction<BaseMoveAction>();
                move.SetIsSteppingOnTrap(true);
                move.CheckAndUpdateListPositionWhenStepOnTrap();
                trap.Trigger(this);
                if (IsEnemy())
                {
                    DOVirtual.DelayedCall(0.6f, () => move.SetIsSteppingOnTrap(false));
                }
            }
            // Check door
            if (LevelGrid.Instance.HasAnyGridContentOnGridPosition(newGridPosition)
                && LevelGrid.Instance.GetGridContentAtGridPosition(newGridPosition) is Door door
            )
            {
                door.Open();
            }
        }
    }

    public void SetStartingPosition(GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
        transform.position = LevelGrid.Instance.GetWorldPosition(gridPosition);
        LevelGrid.Instance.AddCharacterAtGridPosition(gridPosition, this);
    }

    public void EnqueueAction(BaseActionData actionData)
    {
        actionQueue.Enqueue(actionData);
    }

    public void ResetHealthDamageVisual(bool isHideText)
    {
        healthSystem.ResetHealthDamageVisual(isHideText);
    }

    public void Focus() => healthSystem.Focus();
    public void Unfocus() => healthSystem.Unfocus();

    #region Damage
    public void TakeDamage(int damageAmount)
    {
        healthSystem.TakeDamage(damageAmount);
    }

    public virtual void BeforeTakeDamage(EDamageType damageType, int damageAmount)
    {
        healthSystem.BeforeTakeDamage(damageType, damageAmount);
    }

    public virtual void BeforeHeal(int healAmount)
    {
        healthSystem.BeforeHeal(healAmount);
    }

    public void InstantKill()
    {
        healthSystem.TakeDamage((int)healthSystem.GetHealth());
    }
    #endregion

    #region Buff

    public void Heal(int healAmount)
    {
        if (!statusEffectSystem.ContainsEffect(EStatusEffect.Poisoned))
        {
            healthSystem.Heal(healAmount);
        }
        statusEffectSystem.RemoveEffect(EStatusEffect.Burned);
        statusEffectSystem.RemoveEffect(EStatusEffect.Poisoned);
    }

    public void GainShield(int shieldAmount)
    {
        shieldSystem.GainShield(shieldAmount);
    }

    public void GainRetaliate(int retaliateAmount, int retaliateRange)
    {
        shieldSystem.GainRetaliate(retaliateAmount, retaliateRange);
    }
    #endregion

    #region Bonus Effect
    public void AddBonusEffect(CardBonusEffect cardBonusEffect)
    {
        cardBonusEffectSystem.AddCardBonus(cardBonusEffect);
    }

    public void RemoveBonusEffect(CardBonusEffect cardBonusEffect)
    {
        cardBonusEffectSystem.RemoveCardBonus(cardBonusEffect);
    }

    public HashSet<CardBonusEffect> GetListCardBonusEffect() => cardBonusEffectSystem.GetListCardBonusEffect();
    public HashSet<IOnAttackEffect> GetListAttackBonusEffect() => cardBonusEffectSystem.GetListAttackBonusEffect();
    public HashSet<IOnTakeDamageEffect> GetListBonusDefenseEffect() => cardBonusEffectSystem.GetListBonusDefenseEffect();

    #endregion
    
    #region Status Effect

    public void ApplyEffect(EStatusEffect statusEffect)
    {
        statusEffectSystem.ApplyEffect(statusEffect);
    }

    public void RemoveEffect(EStatusEffect statusEffect)
    {
        statusEffectSystem.RemoveEffect(statusEffect);
    }
    #endregion

    #region Attack Modifier
    public int GetModifiedAttackValue(int damage, BaseCharacter targetEnemy, bool hasStrengthen = false, bool hasWeaken = false)
    {
        int modifiedAttackValue = attackModifierSystem.GetModifiedAttackValue(damage, out List<AttackModifierCard> listAttackModifierCard, hasStrengthen, hasWeaken);
        targetEnemy.OnAttackModifierCardDrawn?.Invoke(listAttackModifierCard);
        return modifiedAttackValue;
    }
    #endregion

    #region Observers

    protected virtual void TurnManager_OnTurnChanged(BaseCharacter currentCharacterTurn, BaseCharacter prevCharacterTurn)
    {
        if (currentCharacterTurn == this)
        {
            Debug.Log(GetCharacterSO().Name + ": IS MY TURN");
            if (!IsAlive())
            {
                Debug.Log(GetCharacterSO().Name + " IS DEAD");
                return;
            }
                Debug.Log(GetCharacterSO().Name + " IS NOT DEAD");
            actionDoneCount = 0;
            if (ContainsEffect(EStatusEffect.Burned))
            {
                TakeDamage(1);
                if (!IsAlive())
                {
                    TurnManager.Instance.NextTurn();
                    return;
                }
            }
            statusEffectSystem.RemoveEffect(EStatusEffect.Invisible);
            Focus();
        }
        else
        {
            Unfocus();          
        }

        if (prevCharacterTurn == this)
        {
            Debug.Log("REMOVE EFFECT");
            ClearActionQueue();
            statusEffectSystem.RemoveEffect(EStatusEffect.Immobilized);
            statusEffectSystem.RemoveEffect(EStatusEffect.Stunned);
            statusEffectSystem.RemoveEffect(EStatusEffect.Disarmed);
            statusEffectSystem.RemoveEffect(EStatusEffect.Weaken);
        }
    }

    protected virtual void TurnManager_OnRoundChanged(object sender, int e)
    {
        shieldSystem.ClearShieldValue();
        shieldSystem.ClearRetaliateValue();
        
        
        foreach (CardBonusEffect bonusAttackEffect in GetListCardBonusEffect().ToList())
        {
            if (bonusAttackEffect.IsAppliedThisRoundOnly)
            {
                RemoveBonusEffect(bonusAttackEffect);
            }
        }
    }

    private void CardSelectionManager_OnSelectedHeroForActionCardChanged(object sender, BaseHeroCharacter hero)
    {
        if (IsEnemy()) return;
        if (hero == this)
        {
            Focus();
        }
        else
        {
            Unfocus();
        }
    }


    private void HealthSystem_OnDead(object sender, EventArgs e)
    {
        LevelGrid.Instance.RemoveCharacterAtGridPosition(gridPosition, this);
        // if (TurnManager.Instance.GetCurrentCharacterTurn() == this)
        // {
        if (!IsEnemy())
        {
            UIInGameManager.Instance.SetActiveGameMessage(true, $"{GetName()} is dead");
            DOVirtual.DelayedCall(1f, () => TurnManager.Instance.NextTurn());
        }
        // }
        OnAnyCharacterDead?.Invoke(this, EventArgs.Empty);
    }
    #endregion


    #region Getters and Setters
    public T GetAction<T>() where T : BaseAction
    {
        foreach (BaseAction baseAction in baseActionArray)
        {
            if (baseAction is T t)
            {
                return t;
            }
        }
        return null;
    }

    public CharacterSO GetCharacterSO() => characterSO;
    public string GetName() => characterSO.Name;
    public int GetLevel() => level;
    public Vector3 GetWorldPosition() => transform.position;
    public GridPosition GetGridPosition() => gridPosition;
    public Queue<BaseActionData> GetActionQueue() => actionQueue;
    public int GetRemainingActionCount() => Math.Max(0, 2 - actionDoneCount);
    public int GetHealth() => healthSystem.GetHealth();
    public float GetHealthNormalized() => healthSystem.GetHealthNormalized();
    public int GetShieldValue() => shieldSystem.GetShieldValue();
    public int GetRetaliateValue() => shieldSystem.GetRetaliateValue();
    public int GetRetaliateRange() => shieldSystem.GetRetaliateRange();
    public int GetInitiativeValue() => initiativeValue;
    public bool ContainsEffect(EStatusEffect effect) => statusEffectSystem.ContainsEffect(effect);
    public virtual bool IsEnemy() => this is BaseEnemyCharacter;
    public bool IsAlive() => !healthSystem.IsDead();
    public bool IsActionQueueEmpty() => actionQueue.Count == 0;
    public bool IsInvisible() => ContainsEffect(EStatusEffect.Invisible);
    public bool IsLongRest() => GetInitiativeValue() == 99;
    public bool CanMove() => !ContainsEffect(EStatusEffect.Immobilized) && !ContainsEffect(EStatusEffect.Stunned);
    public bool HasFinishedMoving() => GetAction<BaseMoveAction>().HasFinishedMoving();

    public BaseAction[] GetBaseActionArray()
    {
        return baseActionArray;
    }

    public int FindNextAttackRange()
    {
        foreach (BaseActionData actionData in actionQueue)
        {
            if (actionData.BaseAction is BaseAttackAction)
            {
                return actionData.Range;
            }
        }

        return 0;
    }

    public void IncreaseActionDoneCount()
    {
        if (!IsEnemy())
        {
            actionDoneCount++;
           
        }
    }

    public void ClearActionQueue()
    {
        Debug.Log("CLEAR ACTION QUEUE");
        actionQueue.Clear();
    }

    public void SetLevel(int level) 
    {
        this.level = level;
        healthSystem.SetupEnemy();
    }
    public void SetInitiativeValue(int initiativeValue) => this.initiativeValue = initiativeValue;
    #endregion
}
