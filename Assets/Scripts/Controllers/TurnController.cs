using UnityEngine;

public class TurnController : MonoBehaviour
{
    private GameStateManager gameStateManager;
    private CardSelectionManager cardSelectionManager;
    private CharacterActionManager characterActionManager;
    private CharacterManager characterManager;
    private UIInGameManager uIManager;

    private void Start()
    {
        gameStateManager = GameStateManager.Instance;
        cardSelectionManager = CardSelectionManager.Instance;
        characterActionManager = CharacterActionManager.Instance;
        characterManager = CharacterManager.Instance;
        uIManager = UIInGameManager.Instance;
        RegisterEvents();
    }

    private void OnDestroy()
    {
        UnregisterEvents();
    }

    private void RegisterEvents()
    {
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged; 
        TurnManager.Instance.OnRoundChanged += TurnManager_OnRoundChanged;
    }

    private void UnregisterEvents()
    {
        TurnManager.Instance.OnTurnChanged -= TurnManager_OnTurnChanged; 
        TurnManager.Instance.OnRoundChanged -= TurnManager_OnRoundChanged;
    }

    private void TurnManager_OnTurnChanged(BaseCharacter current, BaseCharacter prev)
    {
        if (current == null) return;
        if (current.IsEnemy())
        {
            gameStateManager.SetGameState(EGameState.EnemyTurn);
        }
        else
        {
            if (current.IsLongRest())
            {
                gameStateManager.SetGameState(EGameState.LongRest);
            }
            else
            {
                gameStateManager.SetGameState(EGameState.AbilitySelection);
            }
        }
    }


    private void TurnManager_OnRoundChanged(object sender, int e)
    {
        cardSelectionManager.Reset();
        characterActionManager.SetSelectedAction(null);
        // characterActionManager.SetSelectedHeroForActionCard(characterManager.GetListHero()[0]);
        gameStateManager.SetGameState(EGameState.CardSelection);
        uIManager.SetEnableAllActionCardButtons();
    }
}