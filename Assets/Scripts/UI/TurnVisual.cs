using System;
using TMPro;
using UnityEngine;

public class TurnVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textSelectedAction;
    [SerializeField] private TextMeshProUGUI textCurrentTurn;
    [SerializeField] private TextMeshProUGUI textCurrentRound;

    private void Start()
    {
        CharacterActionManager.Instance.OnSelectedActionChanged += CharacterActionManager_OnSelectedActionChanged;
        BaseAction.OnCancelAction += BaseAction_OnCancelAction;
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged;
        TurnManager.Instance.OnRoundChanged += TurnManager_OnRoundChanged;
  
    }

    private void TurnManager_OnTurnChanged(BaseCharacter currentCharacterTurn, BaseCharacter prevCharacterTurn)
    {
        // textCurrentTurn.text = "Turn: " + currentCharacterTurn.GetName() + ", prev: " + prevCharacterTurn.GetName();
    }

    private void TurnManager_OnRoundChanged(object sender, int round)
    {
        if (GameResultManager.Instance.CurrentResult == GameResultManager.GameResult.None)
        {
            UIInGameManager.Instance.SetActiveGameMessage(true, "Round " + round);
            textCurrentRound.text = "Round: " + round;
        }
    }


    private void CharacterActionManager_OnSelectedActionChanged(object sender, EventArgs e)
    {
        BaseAction action = CharacterActionManager.Instance.GetSelectedAction();
        if (action != null)
        {
            // UpdateTextSelectedAction(action.GetActionName());
        }
    }

    private void BaseAction_OnCancelAction(object sender, EventArgs e)
    {
        UpdateTextSelectedAction("");
    }

    public void UpdateTextSelectedAction(string actionName)
    {
        textSelectedAction.text = actionName;
    }
}