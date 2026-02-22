using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CharacterHeaderContainer : MonoBehaviour
{
    [SerializeField] private CharacterHeaderVisual characterHeaderVisualPrefab;
    [SerializeField] private Transform transformCharacterHeader;
    private const float MOVE_DURATION = 0.6f;
    private const float SPACING = 100f;
    private Dictionary<string, CharacterHeaderVisual> characterDict = new();
    private List<CharacterHeaderVisual> listCharacterHeaderVisual = new();

    private void Start()
    {
        DeckSelectionManager.Instance.OnClickStart += DeckSelectionManager_OnClickStart;
        CardSelectionManager.Instance.OnInitiativeValueChanged += CardSelectionManager_OnInitiativeValueChanged;
        CardSelectionManager.Instance.OnConfirmSelection += CardSelectionManager_OnConfirmSelection;
        CardSelectionManager.Instance.OnEnemyCardSelected += CardSelectionManager_OnEnemyCardSelected;
        CharacterManager.Instance.OnRemovedCharacterFromUniqueList += CharacterManager_OnRemovedCharacterFromUniqueList;
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged;
        TurnManager.Instance.OnRoundChanged += TurnManager_OnRoundChanged;
    }

    private void OnDestroy()
    {
        DeckSelectionManager.Instance.OnClickStart -= DeckSelectionManager_OnClickStart;
        CardSelectionManager.Instance.OnInitiativeValueChanged -= CardSelectionManager_OnInitiativeValueChanged;
        CardSelectionManager.Instance.OnConfirmSelection -= CardSelectionManager_OnConfirmSelection;
        CardSelectionManager.Instance.OnEnemyCardSelected -= CardSelectionManager_OnEnemyCardSelected;
        CharacterManager.Instance.OnRemovedCharacterFromUniqueList -= CharacterManager_OnRemovedCharacterFromUniqueList;
        TurnManager.Instance.OnTurnChanged -= TurnManager_OnTurnChanged;
        TurnManager.Instance.OnRoundChanged -= TurnManager_OnRoundChanged;
    }


    private void DeckSelectionManager_OnClickStart()
    {
        InitCharacterHeaders();
    }

    private void CardSelectionManager_OnInitiativeValueChanged(BaseCharacter character, int initiativeValue)
    {
        characterDict[character.GetName()].UpdateInitiativeValue(initiativeValue);
        SortAndAnimate();
    }

    private void CardSelectionManager_OnConfirmSelection()
    {
        SortAndAnimate();
    }

    private void CharacterManager_OnRemovedCharacterFromUniqueList(BaseCharacter character)
    {
        CharacterHeaderVisual characterHeaderVisual = listCharacterHeaderVisual.Find((item) => item.GetCharacter() == character);
        if (characterHeaderVisual != null)
        {
            listCharacterHeaderVisual.Remove(characterHeaderVisual);
            Destroy(characterHeaderVisual.gameObject);
        }
        characterDict[character.GetName()] = null;
        SortAndAnimate();
    }



    private void TurnManager_OnTurnChanged(BaseCharacter current, BaseCharacter prev)
    {
        if (prev != null && prev.IsAlive() && characterDict.ContainsKey(prev.GetName()))
        {
            characterDict[prev.GetName()].UpdateSelectVisual(false);
        }
        if (current != null && current.IsAlive() && characterDict.ContainsKey(current.GetName()))
        {
            characterDict[current.GetName()].UpdateSelectVisual(true);
        }
    }

    private void TurnManager_OnRoundChanged(object sender, int e)
    {
        InitCharacterHeaders();
    }

    private void CardSelectionManager_OnEnemyCardSelected(object sender, CardSelectionManager.OnCardSelectedEventArgs e)
    {
        characterDict[e.enemy.GetName()].UpdateInitiativeValue(e.initiativeValue);
        
    }

    public void InitCharacterHeaders()
    {
        foreach(Transform child in transformCharacterHeader)
        {
            Destroy(child.gameObject);
        }
        characterDict.Clear();
        listCharacterHeaderVisual.Clear();
        foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
        {
            CharacterHeaderVisual characterHeaderVisual = Instantiate(characterHeaderVisualPrefab, transformCharacterHeader);
            characterHeaderVisual.SetInfo(hero);
            characterDict[hero.GetName()] = characterHeaderVisual;
            listCharacterHeaderVisual.Add(characterHeaderVisual);
        }
        foreach(BaseEnemyCharacter enemy in CharacterManager.Instance.GetListUniqueEnemy())
        {
            CharacterHeaderVisual characterHeaderVisual = Instantiate(characterHeaderVisualPrefab, transformCharacterHeader);
            characterHeaderVisual.SetInfo(enemy);
            characterDict[enemy.GetName()] = characterHeaderVisual;
            listCharacterHeaderVisual.Add(characterHeaderVisual);
        }

        float totalWidth = (listCharacterHeaderVisual.Count - 1) * SPACING;
        float startX = -totalWidth / 2f;
        for (int i = 0; i < listCharacterHeaderVisual.Count; i++)
        {
            CharacterHeaderVisual characterHeaderVisual = listCharacterHeaderVisual[i];
            Vector2 targetPos = new Vector2(startX + i * SPACING, 0);
            // characterHeaderVisual.transform.localPosition = targetPos;
            characterHeaderVisual.transform.SetSiblingIndex(i);
            characterHeaderVisual.transform.localPosition = targetPos;
        }
    }

    private void SortAndAnimate()
    {
        listCharacterHeaderVisual = listCharacterHeaderVisual
            .OrderBy(item => item.GetInitiativeValue())
            // .ThenBy(item => item.GetCharacter() is BaseEnemyCharacter)
            .ToList();
        float totalWidth = (listCharacterHeaderVisual.Count - 1) * SPACING;
        float startX = -totalWidth / 2f;
        for (int i = 0; i < listCharacterHeaderVisual.Count; i++)
        {
            CharacterHeaderVisual characterHeaderVisual = listCharacterHeaderVisual[i];
            Vector2 targetPos = new Vector2(startX + i * SPACING, 0);
            // characterHeaderVisual.transform.localPosition = targetPos;
            characterHeaderVisual.transform.SetSiblingIndex(i);
            characterHeaderVisual.transform.DOLocalMove(targetPos, MOVE_DURATION);
        }
        
    }
}