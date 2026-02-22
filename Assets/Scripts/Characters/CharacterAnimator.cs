using System;
using UnityEngine;

[RequireComponent(typeof(BaseAttackAction))]
[RequireComponent(typeof(BaseMoveAction))]
[RequireComponent(typeof(HealthSystem))]
public class CharacterAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private HealthSystem healthSystem;

    private const string WALK_KEY = "isWalking";
    private const string MELEE_ATTACK_KEY = "slash";
    private const string RANGED_ATTACK_KEY = "rangedAttack";
    private const string DIE_KEY = "die";
    private const string CAST_KEY = "cast";
    private const string IMPACT_KEY = "impact";
    private const string LOOT_KEY = "loot";

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
    }

    private void Start()
    {
        BaseAction[] allActions = GetComponents<BaseAction>();
        foreach (BaseAction action in GetComponents<BaseAction>())
        {
            Register(action);
        }
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
        healthSystem.OnDead += HealthSystem_OnDead;
    }

    private void Register(BaseAction action)
    {
        switch (action)
        {
            case BaseMoveAction move:
                move.OnStartMoving += MoveAction_OnStartMoving;
                move.OnStopMoving += MoveAction_OnStopMoving;
                break;

            case BaseAttackAction attack:
                attack.OnStartMeleeAttacking += AttackAction_OnStartMeleeAttacking;
                attack.OnStartRangedAttacking += AttackAction_OnStartRangedAttacking;
                break;

            case BaseTargetAllyAction targetAlly:
                targetAlly.OnStartActing += TargetAlly_OnStartActing;
                break;
                
            case BaseTargetEnemyAction targetEnemy:
                targetEnemy.OnStartActing += TargetAlly_OnStartActing;
                break;

            case LootAction loot:
                loot.OnStartActing += LootAction_OnStartActing;
                break;

            case DisarmTrapAction disarmTrap:
                disarmTrap.OnStartActing += LootAction_OnStartActing;
                break;
        }
    }

    private void MoveAction_OnStopMoving(object sender, EventArgs e)
    {
        animator.SetBool(WALK_KEY, false);
    }

    private void MoveAction_OnStartMoving(object sender, EventArgs e)
    {
        animator.SetBool(WALK_KEY, true);
    }


    private void AttackAction_OnStartMeleeAttacking(object sender, EventArgs e)
    {
        animator.SetTrigger(MELEE_ATTACK_KEY);
    }

    private void AttackAction_OnStartRangedAttacking(object sender, EventArgs e)
    {
        animator.SetTrigger(RANGED_ATTACK_KEY);
    }

    private void TargetAlly_OnStartActing(object sender, EventArgs e)
    {
        animator.SetTrigger(CAST_KEY);
    }

    private void LootAction_OnStartActing(object sender, EventArgs e)
    {
        animator.SetTrigger(LOOT_KEY);
    }

    private void HealthSystem_OnDamaged(int damageAmount)
    {
        animator.SetTrigger(IMPACT_KEY);
    }
    
    private void HealthSystem_OnDead(object sender, EventArgs e)
    {
        animator.SetTrigger(DIE_KEY);
    }

}
