using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CharacterHeaderVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public static event Action<BaseHeroCharacter> OnClicked;
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textInitiative;
    [SerializeField] private Image imageAvatar;
    [SerializeField] private Outline outlineSelect;
    private RectTransform previewRT;
    private BaseCharacter character;
    private Button button;
    private int initiativeValue = 100;
    private const float HOVER_SCALE = 1.1f;
    private const float DURATION = 0.4f;
    private Tween scaleTween;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if (character is BaseHeroCharacter hero)
            {
                OnClicked?.Invoke(hero);
            }
        });
        UpdateSelectVisual(false);
    }

    public void UpdateSelectVisual(bool isSelected)
    {
        outlineSelect.enabled = isSelected;

    }

    public void SetInfo(BaseCharacter character, int initiativeValue = 100)
    {
        this.character = character;
        textInitiative.text = initiativeValue == 100 ? "?" : initiativeValue.ToString();
        textName.text = character.GetCharacterSO().Name;
        imageAvatar.sprite = character.GetCharacterSO().Avatar;
        imageAvatar.preserveAspect = true;

        RectTransform rt = imageAvatar.rectTransform;
        if (character.GetCharacterSO().Name == "Scoundrel")
        {
            rt.sizeDelta = new Vector2(100f, 100f);
        }
        else if (character.GetCharacterSO().Name == "Brute")
        {
            rt.sizeDelta = new Vector2(80f, 80f);
        }
    }

    public void UpdateInitiativeValue(int initiativeValue)
    {
        this.initiativeValue = initiativeValue;
        textInitiative.text = initiativeValue == 100 ? "?" : initiativeValue.ToString();
    }

    public void Reset()
    {
        UpdateInitiativeValue(100);
        outlineSelect.enabled = false;
    }

    public int GetInitiativeValue() => initiativeValue;
    public BaseCharacter GetCharacter() => character;
    public RectTransform GetRectTransform() => gameObject.GetComponent<RectTransform>();

    public void OnPointerEnter(PointerEventData eventData)
    {
        scaleTween?.Kill();

        scaleTween = transform
            .DOScale(Vector3.one * HOVER_SCALE, DURATION)
            .SetEase(Ease.OutBack);
        ShowPreview();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        scaleTween?.Kill();

        scaleTween = transform
            .DOScale(Vector3.one, DURATION)
            .SetEase(Ease.OutQuad);
        HidePreview();
    }

    private void ShowPreview()
    {
        if (previewRT != null) return;
        if (character is BaseEnemyCharacter enemy && enemy.GetSelectedCard() != null)
        {
            EnemyActionCardVisual enemyActionCardVisual = UIInGameManager.Instance.GetEnemyActionCardVisual();
            previewRT = enemyActionCardVisual.GetComponent<RectTransform>();
            previewRT.gameObject.SetActive(true);
            enemyActionCardVisual.SetInfo(enemy.GetSelectedCard());
            // previewRT.sizeDelta = new Vector2(500, 500);

            PositionPreview();
            
        }
    }

    private void HidePreview()
    {
        if (previewRT == null) return;
        previewRT.gameObject.SetActive(false);
        previewRT = null;
    }

    private void PositionPreview()
    {
        // 1. Lấy world corners của source image
        Vector3[] corners = new Vector3[4];
        GetComponent<RectTransform>().GetWorldCorners(corners);

        // corners:
        // 0 = bottom-left
        // 1 = top-left
        // 2 = top-right
        // 3 = bottom-right

        Vector3 worldPoint =
            (corners[0] + corners[3]) / 2; 

        // 3. Convert world → local position trong canvas
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            UIInGameManager.Instance.GetTransformCardPreview().GetComponent<RectTransform>(),
            RectTransformUtility.WorldToScreenPoint(null, worldPoint + new Vector3(0, -150, 0)),
            null,
            out Vector2 localPoint
        );

        // 4. Set anchored position cho preview
        previewRT.anchoredPosition = localPoint;

        // ClampToScreen(previewRT);
    }

}