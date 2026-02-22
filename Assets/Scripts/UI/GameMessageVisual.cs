using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class GameMessageVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageText;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 0f;

        Sequence seq = DOTween.Sequence();

        seq.Append(canvasGroup.DOFade(1f, 0.5f));
        seq.Join(canvasGroup.transform.DOScale(1f, 0.5f)
            .SetEase(Ease.OutBack));
    }

    public void Hide()
    {
        Sequence seq = DOTween.Sequence();

        seq.Append(canvasGroup.DOFade(0f, 0.5f));
        seq.Join(canvasGroup.transform.DOScale(0.5f, 0.5f)
            .SetEase(Ease.OutBack))
            .OnComplete(() => gameObject.SetActive(false));
        
    }

    public void SetMessage(string message)
    {
        messageText.text = message;
    }
}