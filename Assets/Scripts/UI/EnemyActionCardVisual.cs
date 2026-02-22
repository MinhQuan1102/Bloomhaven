using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyActionCardVisual : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textInitiative;
    [SerializeField] private TextMeshProUGUI textMainActionPrefab;
    [SerializeField] private TextMeshProUGUI textEffectDescPrefab;
    [Header("Containers")]
    [SerializeField] private Transform container;

    private void Awake()
    {
        textMainActionPrefab.gameObject.SetActive(false);
        textEffectDescPrefab.gameObject.SetActive(false);
    }

    public void SetInfo(EnemyActionCard card)
    {
        textName.text = card.CharacterName;
        textInitiative.text = card.InitiativeValue.ToString();

        foreach(Transform child in container)
        {
            Destroy(child.gameObject);
        }

        foreach(BaseActionData actionData in card.GetListCardAction())
        {
            TextMeshProUGUI textAction = Instantiate(textMainActionPrefab, container);
            TextMeshProUGUI textDesc = Instantiate(textEffectDescPrefab, container);
            textAction.text = GetTextForActionData(actionData);
            textDesc.text = GetTextDescForActionData(actionData);
            textAction.gameObject.SetActive(true);
            textDesc.gameObject.SetActive(true);

            // if (actionData.AttackAction.IsAOEAttack || actionData.AttackAction.IsLineAttack)
            // {
            //     transformAOETop = Instantiate(transformAOEPrefab, topContainer);
            //     transformAOETop.gameObject.SetActive(true);
            //     imageAOE.sprite = listSpriteAOE[0];
            // }
        }
    }

    private string GetTextForActionData(BaseActionData actionData)
    {
        BaseAction baseAction = actionData.BaseAction;
        return baseAction.GetActionName(actionData);
    }

    private string GetTextDescForActionData(BaseActionData actionData)
    {
        BaseAction baseAction = actionData.BaseAction;
        return baseAction.GetActionDesc(actionData);
    }
}