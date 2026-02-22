using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(HealthSystem))]
[RequireComponent(typeof(BaseCharacter))]
public class HealthSystemVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textHealth;
    [SerializeField] private TextMeshProUGUI textValue;
    [SerializeField] private Image imageHealthBar;
    [SerializeField] private Image imageDamageBar;
    [SerializeField] private Image imageHealBar;
    [SerializeField] private Color colorTextAttack;
    [SerializeField] private Color colorTextHeal;
    [SerializeField] private Color colorTextGold;
    private Tween fadeTextTween;
    private BaseCharacter character;
    private HealthSystem healthSystem;

    private void Awake()
    {
        character = GetComponent<BaseCharacter>();
        healthSystem = GetComponent<HealthSystem>();
    }

    private void Start()
    {
        textValue.gameObject.SetActive(false);
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
        healthSystem.OnBeforeDamaged += HealthSystem_OnBeforeDamaged;
        healthSystem.OnHealed += HealthSystem_Healed;
        healthSystem.OnResetHealthDamage += HealthSystem_OnResetHealthDamage;
        healthSystem.OnBeforeHeal += HealthSystem_OnBeforeHeal;
        character.OnAttackModifierCardDrawn += BaseCharacter_OnAttackModifierCardDrawn;
        character.GetAction<LootAction>().OnGoldLooted += LootAction_OnGoldLooted;
        if (character is BaseHeroCharacter hero)
        {
            hero.OnCardBurnedToNegateDamage += BaseHeroCharacter_OnCardBurnedToNegateDamage;
        }
        UpdateHealthBar();
    }

    void OnEnable()
    {
        
    }

    private void HealthSystem_OnDamaged(int damageAmount)
    {
        textValue.gameObject.SetActive(true);
        textValue.text = "Damage   " + damageAmount;
        textValue.color = colorTextAttack;
        UpdateHealthBar(true);
    }

    private string GetTextDamageType(EDamageType eDamageType)
    {
        return eDamageType switch
        {
            EDamageType.Attack => "Attack",
            EDamageType.Retaliate => "Retaliate",
            EDamageType.Trap => "Trap",
            EDamageType.Heal => "Heal",
            _ => "",
        };
    }

    private void HealthSystem_OnBeforeDamaged(EDamageType damageType, int damageAmount, float normalizedHealthPoint)
    {
        fadeTextTween?.Kill();
        imageHealthBar.fillAmount = normalizedHealthPoint;
        imageHealBar.fillAmount = normalizedHealthPoint;
        textValue.gameObject.SetActive(true);
        textValue.text = GetTextDamageType(damageType) + "   " + damageAmount;
        textValue.color = damageType switch
        {
            EDamageType.Attack => colorTextAttack,
            EDamageType.Heal => colorTextHeal,
            EDamageType.Trap => colorTextAttack,
            _ => colorTextHeal
        };
        PlayHealBlink(imageDamageBar);
    }

    private void BaseHeroCharacter_OnCardBurnedToNegateDamage()
    {
        UpdateHealthBar();
    }

    private void HealthSystem_OnBeforeHeal(int healAmount, float normalizedHealthPoint)
    {
        imageHealBar.fillAmount = normalizedHealthPoint;
        textValue.gameObject.SetActive(true);
        textValue.text = "Heal   " + healAmount;
        textValue.color = colorTextHeal;
        PlayHealBlink(imageHealBar);
    }

    private void HealthSystem_Healed(object sender, System.EventArgs e)
    {
        UpdateHealthBar(true);
    }


    private void HealthSystem_OnResetHealthDamage(bool isHideText = true)
    {
        if (isHideText)
        {
            textValue.gameObject.SetActive(false);
        }
        UpdateHealthBar();
    }

    private void BaseCharacter_OnAttackModifierCardDrawn(List<AttackModifierCard> listAttackModifierCard)
    {
        fadeTextTween?.Kill();
        foreach(AttackModifierCard attackModifierCard in listAttackModifierCard)
        {
            textValue.gameObject.SetActive(true);
            textValue.text = attackModifierCard.GetDisplayValue();
            textValue.color = colorTextAttack;
        }
    }

    private void LootAction_OnGoldLooted(int goldValue)
    {
        textValue.gameObject.SetActive(true);
        textValue.text = "Gold   " + goldValue;
        textValue.color = colorTextGold;
        DOVirtual.DelayedCall(2f, () => FadeText());
    }

    private void UpdateHealthBar(bool isAnimated = false)
    {
        textHealth.text = healthSystem.GetHealth().ToString();
        float newHealthNormalized = healthSystem.GetHealthNormalized();
        if (isAnimated)
        {
            imageHealthBar.fillAmount = newHealthNormalized;
            imageHealBar.fillAmount = newHealthNormalized;
            imageDamageBar
                .DOFillAmount(newHealthNormalized, 1f)   
                .SetEase(Ease.InOutQuad);
            
        }
        else
        {
            imageDamageBar.fillAmount = newHealthNormalized;
            imageHealthBar.fillAmount = newHealthNormalized;
            imageHealBar.fillAmount = newHealthNormalized;
        }

        if (textValue.gameObject.activeInHierarchy)
        {
            FadeText();
        }
    }

    public void FadeText()
    {
        fadeTextTween?.Kill();
        fadeTextTween = textValue.DOFade(0, 3f)  
            .SetEase(Ease.InOutSine)
            .OnComplete(() => textValue.gameObject.SetActive(false));
    }

    public void PlayHealBlink(Image image)
    {
        image.DOFade(0.7f, 0.7f)   // mờ xuống
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }
}
