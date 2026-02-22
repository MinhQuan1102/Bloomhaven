using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button button;
    private const float HOVER_SCALE = 1.1f;
    private const float DURATION = 0.4f;
    private Tween scaleTween;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        scaleTween?.Kill();

        scaleTween = transform
            .DOScale(Vector3.one * HOVER_SCALE, DURATION)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        scaleTween?.Kill();

        scaleTween = transform
            .DOScale(Vector3.one, DURATION)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);
    }
}
