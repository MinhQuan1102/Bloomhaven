using System;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class GridContentPreviewVisual : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textDesc;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        Sequence sequence = DOTween.Sequence();
        canvasGroup.alpha = 0f;
        transform.localScale = Vector3.one * 0.9f;

        sequence.Append(canvasGroup.DOFade(1f, 0.3f));
        sequence.Join(transform.DOScale(1f, 0.3f)
            .SetEase(Ease.OutBack));
    }

    void OnDisable()
    {
        Sequence sequence = DOTween.Sequence();
        // canvasGroup.alpha = 0f;
        // transform.localScale = Vector3.one * 0.9f;

        sequence.Append(canvasGroup.DOFade(0f, 0.3f));
        sequence.Join(transform.DOScale(0f, 0.3f)
            .SetEase(Ease.OutBack));
    }

    public void SetInfo(GridContent gridContent)
    {
        textName.text = $"{gridContent.GetName()}";
        textDesc.text = $"{gridContent.GetDesc()}";
    }
}