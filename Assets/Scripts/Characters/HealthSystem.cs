using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(BaseCharacter))]
[RequireComponent(typeof(CanvasGroup))]
public class HealthSystem : MonoBehaviour
{
    public event EventHandler OnDead;
    public event Action<int> OnDamaged;
    public event Action<EDamageType, int, float> OnBeforeDamaged;
    public event Action<int, float> OnBeforeHeal;
    public event EventHandler OnHealed;
    public event Action<bool> OnResetHealthDamage;
    [SerializeField] private GameObject healthVisual;
    private BaseCharacter character;
    private CanvasGroup canvasGroup;
    private int health;
    private int maxHealth;
    private bool isDead;

    private void Awake()
    {
        character = GetComponent<BaseCharacter>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (!character.IsEnemy())
        {
            SetupHero();
        }
    }

    private void Start()
    {
        
    }

    public void SetupHero()
    {
        maxHealth = character.GetCharacterSO().GetHeroStats(character.GetLevel()).MaxHealth; 
        health = maxHealth;
        healthVisual.SetActive(true);
    }

    public void SetupEnemy()
    {
        maxHealth = character.GetCharacterSO().GetEnemyStats(character.GetLevel()).MaxHealth; 
        health = maxHealth;
        healthVisual.SetActive(true);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health < 0)
        {
            health = 0;
        }
        OnDamaged?.Invoke(amount);
        if (health == 0)
        {
            Die();
        }
    }

    public void BeforeTakeDamage(EDamageType damageType, int amount)
    {
        int healthPointAfterTakeDamage = health - amount;
        float normalizedValue = (float)healthPointAfterTakeDamage / maxHealth;
        OnBeforeDamaged?.Invoke(damageType, amount, normalizedValue);
    }

    public void BeforeHeal(int amount)
    {
        int healthPointAfterHeal = health + amount;
        float normalizedValue = (float)healthPointAfterHeal / maxHealth;
        OnBeforeHeal?.Invoke(amount, normalizedValue);
    }

    public void Heal(int amount)
    {
        health += amount;
        if (health > maxHealth)
        {
            health = maxHealth;
        }
        OnHealed?.Invoke(this, EventArgs.Empty);
    }

    public void ResetHealthDamageVisual(bool isHideText)
    {
        OnResetHealthDamage?.Invoke(isHideText);
    }

    public void Die()
    {
        healthVisual.SetActive(false);
        isDead = true;
        OnDead?.Invoke(this, EventArgs.Empty);
        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        yield return new WaitForSeconds(2f);
        character.transform.localScale = Vector3.zero;
        // Destroy(gameObject);
    }

    public void Focus()
    {
        canvasGroup.alpha = 1f;
    }

    public void Unfocus()
    {
        canvasGroup.alpha = 0.3f;
    }

    public int GetHealth() => health;
    public bool IsDead() => isDead;
    public float GetHealthNormalized()
    {
        if (maxHealth <= 0)
            return 0f;
        return (float)health / maxHealth;
    }
}