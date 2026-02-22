using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PathFindingDebugObject : GridDebugObject
{
    [SerializeField] private TextMeshPro gCostText;
    [SerializeField] private TextMeshPro hCostText;
    [SerializeField] private TextMeshPro fCostText;
    [SerializeField] private SpriteRenderer isWalkableSpriteRenderer;
    private PathNode pathNode;

    public override void SetGridObject(object gridObject)
    {
        base.SetGridObject(gridObject);
        pathNode = (PathNode)gridObject;
    }

    // protected override void Update()
    // {
    //     // base.Update();
    //     // gCostText.text = pathNode.GetGCost() > 10000 ? "0" : pathNode.GetGCost().ToString();
    //     // hCostText.text = pathNode.GetHCost() > 10000 ? "0" : pathNode.GetHCost().ToString();
    //     // fCostText.text = pathNode.GetFCost() > 10000 ? "0" : pathNode.GetFCost().ToString();
    //     // isWalkableSpriteRenderer.color = pathNode.IsWalkable() ? Color.green : Color.red;
    // }
}
