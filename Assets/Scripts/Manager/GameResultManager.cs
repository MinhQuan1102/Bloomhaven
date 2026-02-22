using System;
using UnityEngine;
using UnityEngine.UI;

public class GameResultManager : Singleton<GameResultManager>
{
    public enum GameResult
    {
        None,
        Victory,
        Defeat
    }

    [SerializeField] private Image imageObjectiveProgress;

    public GameResult CurrentResult { get; private set; } = GameResult.None;
    public int TotalEnemyCount { get; set; }
    public int totalEnemyKilledCount;

    private void Start()
    {
        BaseCharacter.OnAnyCharacterDead += BaseCharacter_OnAnyUnitDead;
        imageObjectiveProgress.fillAmount = 0;
    }

    private void BaseCharacter_OnAnyUnitDead(object sender, EventArgs e)
    {
        if (CharacterManager.Instance.GetListHero().Count == 0)
        {
            CurrentResult = GameResult.Defeat;
            // UIInGameManager.Instance.SetActiveGameMessage(true, "Defeat");
        }

        if (sender is BaseEnemyCharacter)
        {
            totalEnemyKilledCount++;
            imageObjectiveProgress.fillAmount = (float)totalEnemyKilledCount / TotalEnemyCount;
            if (totalEnemyKilledCount == TotalEnemyCount)
            {
                CurrentResult = GameResult.Victory;
                // UIInGameManager.Instance.SetActiveGameMessage(true, "Victory");
            }
        }
        // } else if (CharacterManager.Instance.GetListEnemy().Count == 0)
        // {
        //     CurrentResult = GameResult.Victory;
        //     UIInGameManager.Instance.SetActiveGameMessage(true, "Victory");
        // }
    }
}