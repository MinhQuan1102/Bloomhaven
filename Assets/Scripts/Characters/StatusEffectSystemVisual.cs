using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(StatusEffectSystem))]
public class StatusEffectSystemVisual : MonoBehaviour
{
    [SerializeField] private Image imageBurned;
    [SerializeField] private Image imagePoisoned;
    [SerializeField] private Image imageStunned;
    [SerializeField] private Image imageDisarmed;
    [SerializeField] private Image imageImmobilized;
    [SerializeField] private Image imageStrengthen;
    [SerializeField] private Image imageWeaken;
    [SerializeField] private Image imageInvisible;
    private StatusEffectSystem statusEffectSystem;

    private void Awake()
    {
        statusEffectSystem = GetComponent<StatusEffectSystem>();
        imageBurned.gameObject.SetActive(false);
        imagePoisoned.gameObject.SetActive(false);
        imageStunned.gameObject.SetActive(false);
        imageDisarmed.gameObject.SetActive(false);
        imageImmobilized.gameObject.SetActive(false);
        imageStrengthen.gameObject.SetActive(false);
        imageWeaken.gameObject.SetActive(false);
        imageInvisible.gameObject.SetActive(false);
    }

    private void Start()
    {
        statusEffectSystem.OnApplyEffect += StatusEffectSystem_OnApplyEffect;
        statusEffectSystem.OnRemoveEffect += StatusEffectSystem_OnRemoveEffect;
    }

    private void StatusEffectSystem_OnApplyEffect(object sender, EStatusEffect statusEffect)
    {
        switch (statusEffect)
        {
            case EStatusEffect.Burned:
                imageBurned.gameObject.SetActive(true);
                break;

            case EStatusEffect.Poisoned:
                imagePoisoned.gameObject.SetActive(true);
                break;

            case EStatusEffect.Immobilized:
                imageImmobilized.gameObject.SetActive(true);
                break;

            case EStatusEffect.Stunned:
                imageStunned.gameObject.SetActive(true);
                break;

            case EStatusEffect.Strengthen:
                imageStrengthen.gameObject.SetActive(true);
                break;

            case EStatusEffect.Weaken:
                imageWeaken.gameObject.SetActive(true);
                break;

            case EStatusEffect.Disarmed:
                imageDisarmed.gameObject.SetActive(true);
                break;
                
            case EStatusEffect.Invisible:
                imageInvisible.gameObject.SetActive(true);
                break;

            case EStatusEffect.None:
            default:
                // Không bật icon nào
                break;
        }
    }

    private void StatusEffectSystem_OnRemoveEffect(object sender, EStatusEffect statusEffect)
    {
        switch (statusEffect)
        {
            case EStatusEffect.Burned:
                imageBurned.gameObject.SetActive(false);
                break;

            case EStatusEffect.Poisoned:
                imagePoisoned.gameObject.SetActive(false);
                break;

            case EStatusEffect.Immobilized:
                imageImmobilized.gameObject.SetActive(false);
                break;

            case EStatusEffect.Stunned:
                imageStunned.gameObject.SetActive(false);
                break;

            case EStatusEffect.Strengthen:
                imageStrengthen.gameObject.SetActive(false);
                break;

            case EStatusEffect.Weaken:
                imageWeaken.gameObject.SetActive(false);
                break;

            case EStatusEffect.Disarmed:
                imageDisarmed.gameObject.SetActive(false);
                break;
            case EStatusEffect.Invisible:
                imageInvisible.gameObject.SetActive(false);
                break;

            case EStatusEffect.None:
            default:
                // Không bật icon nào
                break;
        }
    }
}
