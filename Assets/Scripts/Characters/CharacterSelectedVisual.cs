using System;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class SelectedVisual : MonoBehaviour
{
    private BaseCharacter character;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        character = GetComponentInParent<BaseCharacter>();
        meshRenderer.enabled = false;
    }

    private void Start()
    {
        CharacterActionManager.Instance.OnActingCharacterChanged += UnitActionSystem_OnSelectedUnitChanged;
        TurnManager.Instance.OnTurnChanged += TurnManager_OnTurnChanged; 

    }

    private void OnDestroy()
    {
        CharacterActionManager.Instance.OnActingCharacterChanged -= UnitActionSystem_OnSelectedUnitChanged; 
        TurnManager.Instance.OnTurnChanged -= TurnManager_OnTurnChanged; 
    }

    private void UnitActionSystem_OnSelectedUnitChanged(object sender, BaseCharacter selectedCharacter)
    {
        UpdateVisual(selectedCharacter);
    }


    private void TurnManager_OnTurnChanged(BaseCharacter current, BaseCharacter prev)
    {
        UpdateVisual(current);
    }

    private void UpdateVisual(BaseCharacter selectedCharacter)
    {
        if (selectedCharacter == character)
        {
            meshRenderer.enabled = true;
        }
        else
        {
            meshRenderer.enabled = false;
        }
    }
}
