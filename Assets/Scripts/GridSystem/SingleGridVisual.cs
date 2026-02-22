using System;
using TMPro;
using UnityEngine;

public class SingleGridVisual : MonoBehaviour
{
    [SerializeField] protected TextMeshPro text;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private GameObject selectedVisual;
    private GridPosition gridPosition;

    public void SetGridPosition(GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
    }

    public void Show(Material material)
    {
        meshRenderer.enabled = true;
        meshRenderer.material = material;
    }

    public void Hide()
    {
        if (!this)

        if (meshRenderer == null)
        meshRenderer.enabled = false;
    }

    public void SetActiveSelectedVisual(bool isSelected)
    {
        selectedVisual.SetActive(isSelected);
    }
}
