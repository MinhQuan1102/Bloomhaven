using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionCardVisual : MonoBehaviour
{
    public static event Action<bool, HeroActionCard> OnBasicAttackClicked;
    public static event Action<bool, HeroActionCard> OnBasicMoveClicked;
    public static event Action<bool, HeroActionCard> OnTopActionClicked;
    public static event Action<bool, HeroActionCard> OnBottomActionClicked;
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textInitiative;
    [SerializeField] private TextMeshProUGUI textBasicAttackValue;
    [SerializeField] private TextMeshProUGUI textBasicMoveValue;
    [SerializeField] private TextMeshProUGUI textMainActionPrefab;
    [SerializeField] private TextMeshProUGUI textEffectDescPrefab;
    [Header("Containers")]
    [SerializeField] private Transform topContainer;
    [SerializeField] private Transform transformTopAction;
    [SerializeField] private Transform bottomContainer;
    [SerializeField] private Transform transformBottomAction;
    [SerializeField] private Transform transformAOEPrefab;
    [Header("Images")]
    [SerializeField] private Image imageBackground;
    [SerializeField] private Image imageBurnTop;
    [SerializeField] private Image imageBurnBottom;
    [SerializeField] private Image imageAOE;
    [Header("Buttons")]
    [SerializeField] private Button buttonBasicAttack;
    [SerializeField] private Button buttonBasicMove;
    [SerializeField] private Button buttonTopAction;
    [SerializeField] private Button buttonBottomAction;
    [Header("Sprites")]
    [SerializeField] private Sprite[] listSpriteAOE;
    [SerializeField] private Sprite[] listSpriteStraightLine;
    private HeroActionCard actionCard;
    private Transform transformAOETop;
    private Transform transformAOEBottom;
    public bool IsTopActionCard;

    private void Awake()
    {
        textBasicAttackValue.text = "2";
        textBasicMoveValue.text = "2";
        textMainActionPrefab.gameObject.SetActive(false);
        textEffectDescPrefab.gameObject.SetActive(false);
        transformAOEPrefab.gameObject.SetActive(false);
        AddButtonListeners();
    }

    private void AddButtonListeners()
    {
        buttonBasicAttack.onClick.AddListener(() => OnBasicAttackClicked?.Invoke(IsTopActionCard, actionCard));
        buttonBasicMove.onClick.AddListener(() => OnBasicMoveClicked?.Invoke(IsTopActionCard, actionCard));
        buttonTopAction.onClick.AddListener(() =>
        {
            OnTopActionClicked?.Invoke(IsTopActionCard, actionCard);
        });
        buttonBottomAction.onClick.AddListener(() =>
        {
            OnBottomActionClicked?.Invoke(IsTopActionCard, actionCard);
        });
    }

    public void SetInfo(HeroActionCard card)
    {
        ClearContainer(transformTopAction);
        ClearContainer(transformBottomAction);
        if (transformAOETop != null) Destroy(transformAOETop.gameObject);
        if (transformAOEBottom != null) Destroy(transformAOEBottom.gameObject);

        actionCard = card;
        textName.text = card.Name;
        textInitiative.text = card.InitiativeValue.ToString();
        imageBackground.sprite = card.Hero.GetCharacterSO().CardBackground;
        imageBurnTop.gameObject.SetActive(card.IsBurnedAfterUseTop);
        imageBurnBottom.gameObject.SetActive(card.IsBurnedAfterUseBottom);

        foreach(BaseActionData actionData in card.GetListCardActionTop())
        {
            TextMeshProUGUI textAction = Instantiate(textMainActionPrefab, transformTopAction);
            TextMeshProUGUI textDesc = Instantiate(textEffectDescPrefab, transformTopAction);
            TextMeshProUGUI textDescBonusWithCondition = Instantiate(textEffectDescPrefab, transformTopAction);
            textAction.text = GetTextForActionData(actionData);
            textDesc.text = GetTextDescForActionData(actionData);
            textDescBonusWithCondition.text = GetTextDescBonusWithCondition(actionData);
            textAction.gameObject.SetActive(true);
            textDesc.gameObject.SetActive(true);
            textDescBonusWithCondition.gameObject.SetActive(true);

            if (actionData.AttackAction.IsAOEAttack)
            {
                transformAOETop = Instantiate(transformAOEPrefab, topContainer);
                transformAOETop.gameObject.SetActive(true);
                imageAOE.sprite = listSpriteAOE[actionData.AttackAction.AOEAttackType - 1];
            }

            else if (actionData.AttackAction.IsLineAttack)
            {
                transformAOETop = Instantiate(transformAOEPrefab, topContainer);
                transformAOETop.gameObject.SetActive(true);
                imageAOE.sprite = listSpriteStraightLine[actionData.AttackAction.LineAttackRange - 2];
                
            }
        }

        foreach(BaseActionData actionData in card.GetListCardActionBottom())
        {
            TextMeshProUGUI textAction = Instantiate(textMainActionPrefab, transformBottomAction);
            TextMeshProUGUI textDesc = Instantiate(textEffectDescPrefab, transformBottomAction);
            TextMeshProUGUI textDescBonusWithCondition = Instantiate(textEffectDescPrefab, transformBottomAction);
            textAction.text = GetTextForActionData(actionData);
            // textDesc.text = "<i>Status:</i> <color=green>Poison</color>";
            textDesc.text = GetTextDescForActionData(actionData);
            textDescBonusWithCondition.text = GetTextDescBonusWithCondition(actionData);
            
            textAction.gameObject.SetActive(true);
            textDesc.gameObject.SetActive(true);
            textDescBonusWithCondition.gameObject.SetActive(true);

            if (actionData.AttackAction.IsAOEAttack)
            {
                transformAOEBottom = Instantiate(transformAOEPrefab, bottomContainer);
                transformAOEBottom.gameObject.SetActive(true);
                imageAOE.sprite = listSpriteAOE[actionData.AttackAction.AOEAttackType - 1];
                // imageAOE.sprite = listSpriteAOE[1];
            }

            else if (actionData.AttackAction.IsLineAttack)
            {
                transformAOEBottom = Instantiate(transformAOEPrefab, bottomContainer);
                transformAOEBottom.gameObject.SetActive(true);
                imageAOE.sprite = listSpriteStraightLine[actionData.AttackAction.LineAttackRange - 2];
                
            }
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

    private string GetTextDescBonusWithCondition(BaseActionData actionData)
    {
        AttackAction attackAction = actionData.AttackAction;
        StringBuilder sb = new StringBuilder();
        foreach(IBonusWithCondition bonusWithCondition in attackAction.ListBonusWithCondition)
        {
            sb.AppendLine(bonusWithCondition.GetCardDesc());
        }
        return sb.ToString().TrimEnd();
    }


    private void ClearContainer(Transform container)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
        {
            Destroy(container.GetChild(i).gameObject);
        }
    }

    public void SetEnableTopButtons(bool isEnable)
    {
        buttonBasicAttack.interactable = isEnable;
        buttonTopAction.interactable = isEnable;
        foreach(Transform gameObject in transformTopAction)
        {
            if (gameObject.TryGetComponent<TextMeshProUGUI>(out var text))
            {
                text.color = isEnable ? Color.white : Color.gray;
            }
        }
        imageBurnTop.color = isEnable ? Color.white : Color.gray;
    }

    public void SetEnableBottomButtons(bool isEnable)
    {
        buttonBasicMove.interactable = isEnable;
        buttonBottomAction.interactable = isEnable;
        foreach(Transform gameObject in transformBottomAction)
        {
            if (gameObject.TryGetComponent<TextMeshProUGUI>(out var text))
            {
                text.color = isEnable ? Color.white : Color.gray;
            }
        }
        imageBurnBottom.color = isEnable ? Color.white : Color.gray;
    }

    public void SetEnableAllButtons(bool isEnable)
    {
        buttonBasicAttack.interactable = isEnable;
        buttonBasicMove.interactable = isEnable;
        buttonTopAction.interactable = isEnable;
        buttonBottomAction.interactable = isEnable;
        foreach(Transform gameObject in transformTopAction)
        {
            if (gameObject.TryGetComponent<TextMeshProUGUI>(out var text))
            {
                text.color = isEnable ? Color.white : Color.gray;
            }
        }
        foreach(Transform gameObject in transformBottomAction)
        {
            if (gameObject.TryGetComponent<TextMeshProUGUI>(out var text))
            {
                text.color = isEnable ? Color.white : Color.gray;
            }
        }
        imageBurnTop.color = isEnable ? Color.white : Color.gray;
        imageBurnBottom.color = isEnable ? Color.white : Color.gray;
    }

    public void SetReadOnlyAllButton()
    {
        buttonBasicAttack.interactable = false;
        buttonBasicMove.interactable = false;
        buttonTopAction.interactable = false;
        buttonBottomAction.interactable = false;
    }
}