using System;
using System.Collections.Generic;
using UnityEngine;

public class GridVisual : MonoBehaviour
{
    // Constants & Static Fields
    public enum GridVisualType
    {
        None,
        White,
        Blue,
        BlueSoft,
        Red,
        RedSoft,
        Yellow,
        YellowSoft,
        Green,
        GreenSoft,
        Orange
    }

    [Serializable]
    public struct GridVisualTypeMaterial
    {
        public GridVisualType gridVisualType;
        public Material material;
    }
    // Public & Serialize Fields
    [SerializeField] private List<GridVisualTypeMaterial> listGridVisualTypeMaterial;
    [SerializeField] private Transform prefabGridVisual;

    // Private Fields
    [SerializeField] private SingleGridVisual[,] arraySingleGridVisual;

    private void Start()
    {
        CharacterActionManager.Instance.OnGridPositionChanged += CharacterActionManager_OnGridPositionChanged;
        CharacterActionManager.Instance.OnInvalidGridPositionSelected += CharacterActionManager_OnInvalidGridPositionSelected;
        CharacterActionManager.Instance.OnActingCharacterChanged += CharacterActionManager_OnSelectedCharacterChanged;
        CharacterActionManager.Instance.OnSelectedActionChanged += CharacterActionManager_OnSelectedActionChanged;
        CharacterActionManager.Instance.OnCurrentActionCompleted += CharacterActionManager_OnCurrentActionCompleted;
        GameStateManager.Instance.OnGameStateChanged += GameStateManager_OnGameStateChanged;

        BaseMoveAction.OnSelectNewMovePosition += BaseMoveAction_OnSelectNewMovePosition;
        BaseMoveAction.OnAnyCharacterStopMoving += BaseMoveAction_OnAnyCharacterStopMoving;
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnSelectTarget += BaseAction_OnSelectTarget;
        BaseAction.OnCancelAction += BaseAction_OnCancelAction;
        BaseAction.OnClearTarget += BaseAction_ClearTarget;

        InitGridsVisual();
    }

    private void InitGridsVisual()
    {
        arraySingleGridVisual = new SingleGridVisual[LevelGrid.Instance.GetWidth(), LevelGrid.Instance.GetHeight()];
        for (int x = 0; x < LevelGrid.Instance.GetWidth(); x++)
        {
            for (int z = 0; z < LevelGrid.Instance.GetHeight(); z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                Transform singleGridTransform = Instantiate(prefabGridVisual, LevelGrid.Instance.GetWorldPosition(gridPosition), Quaternion.identity, transform);
                SingleGridVisual gridVisual = singleGridTransform.GetComponent<SingleGridVisual>();
                gridVisual.SetGridPosition(gridPosition);
                gridVisual.Show(GetGridVisualTypeMaterial(GridVisualType.None));
                arraySingleGridVisual[x, z] = gridVisual.GetComponent<SingleGridVisual>();
            }
        }
    }

    private void UpdateGridVisual()
    {
        HideAllGridPosition();
        BaseAction selectedAction = CharacterActionManager.Instance.GetSelectedAction();
        if(selectedAction == null || CharacterActionManager.Instance.IsEnemyTurn()) return;

        GridVisualType gridVisualType;

        switch(selectedAction)
        {
            case BaseMoveAction:
                gridVisualType = GridVisualType.BlueSoft;
                break;
            case BaseAttackAction:
                gridVisualType = GridVisualType.White;
                break;
            case BaseTargetAllyAction:
            case BaseTargetEnemyAction:
                gridVisualType = GridVisualType.White;
                break;
            case PushAction:
                gridVisualType = GridVisualType.White;
                break;
            case LootAction:
            case DisarmTrapAction:
                gridVisualType = GridVisualType.YellowSoft;
                break;
            default:
                gridVisualType = GridVisualType.None;
                break;
        }
        ShowGridPositionList(selectedAction.GetAllGridPositionInRange(), gridVisualType);
        switch(selectedAction)
        {
            case BaseMoveAction:
                ShowGridPositionList(selectedAction.GetTrapPositionInRange(), GridVisualType.Orange);
                break;
            case BaseAttackAction:
                ShowGridPositionList(selectedAction.GetEnemyGridPositionInRange(), GridVisualType.RedSoft);
                break;
            case PushAction:
                ShowGridPositionList(selectedAction.GetEnemyGridPositionInRange(), GridVisualType.RedSoft);
                break;
            case BaseTargetAllyAction:
                ShowGridPositionList(selectedAction.GetAllyGridPositionInRange(), GridVisualType.GreenSoft);
                break;
            case BaseTargetEnemyAction:
                ShowGridPositionList(selectedAction.GetEnemyGridPositionInRange(), GridVisualType.RedSoft);
                break;
            case LootAction:
                ShowGridPositionList(selectedAction.GetLootablePositionInRange(), GridVisualType.Orange);
                break;
            case DisarmTrapAction:
                ShowGridPositionList(selectedAction.GetTrapPositionInRange(), GridVisualType.Orange);
                break;
            default:
                break;
        }
    }

    private void UpdateGridVisualStartingPosition(List<GridPosition> listTarget)
    {
        ShowGridPositionList(listTarget, GridVisualType.White);
    }

    private void UpdateGridVisualConfirmTarget(List<GridPosition> listTarget, bool canSelectMoreTargets)
    {
        if(CharacterActionManager.Instance.IsEnemyTurn()) return;
        HideAllGridPosition();
        if (canSelectMoreTargets)
        {
            UpdateGridVisual();
        }
        BaseAction selectedAction = CharacterActionManager.Instance.GetSelectedAction();
        var gridVisualType = selectedAction switch
        {
            BaseMoveAction => GridVisualType.Blue,
            BaseAttackAction or BaseTargetEnemyAction => GridVisualType.Red,
            PushAction => GridVisualType.Red,
            BaseTargetAllyAction => GridVisualType.Green,
            LootAction => GridVisualType.Orange,
            _ => GridVisualType.None,
        };
        ShowGridPositionList(listTarget, gridVisualType);
    }

    private void ShowGridPositionList(List<GridPosition> listGridPosition, GridVisualType gridVisualType)
    {
        foreach(GridPosition gridPosition in listGridPosition)
        {
            int x = gridPosition.x;
            int z = gridPosition.z;
            arraySingleGridVisual[x, z].Show(GetGridVisualTypeMaterial(gridVisualType));
        }
    }

    public void HideAllGridPosition()
    {
        for (int x = 0; x < LevelGrid.Instance.GetWidth(); x++)
        {
            for (int z = 0; z < LevelGrid.Instance.GetHeight(); z++)
            {
                arraySingleGridVisual[x, z].Show(GetGridVisualTypeMaterial(GridVisualType.None));
            }
        }
    }

    private Material GetGridVisualTypeMaterial(GridVisualType gridVisualType)
    {
        foreach (GridVisualTypeMaterial gridVisualTypeMaterial in listGridVisualTypeMaterial)
        {
            if (gridVisualTypeMaterial.gridVisualType == gridVisualType)
            {
                return gridVisualTypeMaterial.material;
            }
        }
        return null;
    }

    #region Observers

    private void CharacterActionManager_OnGridPositionChanged(GridPosition newGridPosition, GridPosition oldGridPosition)
    {
        int x1 = newGridPosition.x;
        int z1 = newGridPosition.z;
        arraySingleGridVisual[x1, z1].SetActiveSelectedVisual(true);
        int x2 = oldGridPosition.x;
        int z2 = oldGridPosition.z;
        arraySingleGridVisual[x2, z2].SetActiveSelectedVisual(false);
    }


    private void CharacterActionManager_OnInvalidGridPositionSelected(GridPosition position)
    {
        int x = position.x;
        int z = position.z;
        arraySingleGridVisual[x, z].SetActiveSelectedVisual(false);
    }

    private void CharacterActionManager_OnSelectedCharacterChanged(object sender, BaseCharacter baseCharacter)
    {
        if (CharacterActionManager.Instance.IsEnemyTurn()) return;
        UpdateGridVisual();
        
    }

    private void CharacterActionManager_OnSelectedActionChanged(object sender, EventArgs e)
    {
        if (CharacterActionManager.Instance.IsEnemyTurn()) return;
        BaseAction selectedAction = CharacterActionManager.Instance.GetSelectedAction();
        if (!selectedAction.CanPerformAction(out string message))
        {
            return;
        }
        UpdateGridVisual();
    }

    private void CharacterActionManager_OnCurrentActionCompleted(EActionCardType type)
    {
        HideAllGridPosition();
    }

    private void BaseMoveAction_OnAnyCharacterStopMoving(object sender, EventArgs e)
    {
        BaseAction selectedAction = CharacterActionManager.Instance.GetSelectedAction();
        ShowGridPositionList(selectedAction.GetValidPositionsForAction(), GridVisualType.BlueSoft);
    }

    private void BaseMoveAction_OnSelectNewMovePosition(object sender, EventArgs e)
    {
        BaseAction selectedAction = CharacterActionManager.Instance.GetSelectedAction();
        ShowGridPositionList(selectedAction.GetValidPositionsForAction(), GridVisualType.BlueSoft);
    }

    private void BaseAction_OnSelectTarget(List<GridPosition> listTargetPosition, int value, bool canSelectMoreTargets)
    {
        UpdateGridVisualConfirmTarget(listTargetPosition, canSelectMoreTargets);
    }

    private void BaseAction_ClearTarget(object sender, EventArgs e)
    {
        UpdateGridVisual();
    }

    private void BaseAction_OnCancelAction(object sender, EventArgs e)
    {
        HideAllGridPosition();
    }

    private void BaseAction_OnAnyActionStarted(object sender, EventArgs e)
    {
        HideAllGridPosition();
    }
    
    private void GameStateManager_OnGameStateChanged(EGameState state)
    {
        int round = TurnManager.Instance.GetRound();
        switch(state)
        {
            case EGameState.CardSelection when round == 1:
                UpdateGridVisualStartingPosition(LevelGrid.Instance.GetListStartingPosition());
                break;
            case EGameState.FinishAction:
                HideAllGridPosition();
                break;
        }
    }
    #endregion
}
