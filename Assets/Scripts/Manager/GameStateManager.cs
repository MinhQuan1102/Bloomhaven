using System;
using UnityEngine;

public class GameStateManager : Singleton<GameStateManager>
{
    public event Action<EGameState> OnGameStateChanged;
    private EGameState gameState;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
    }

    public EGameState GetGameState() => gameState;
    public void SetGameState(EGameState gameState)
    {
        this.gameState = gameState;
        OnGameStateChanged?.Invoke(gameState);
    }

    public void Play()
    {
        SetGameState(EGameState.DeckSelection);
    }
}