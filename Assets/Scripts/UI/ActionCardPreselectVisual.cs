using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class ActionCardPreselectVisual : MonoBehaviour, IPointerEnterHandler,
    IPointerExitHandler
{
    public event EventHandler<HeroActionCard> OnSelected;
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textInitiative;
    [SerializeField] private Image imageBackground;
    [SerializeField] private Image imageNameContainer;
    [SerializeField] private Image imageInitiativeContainer;
    [SerializeField] private Image imageBurnCard;
    [SerializeField] private Outline outlineSelectName;
    [SerializeField] private Outline outlineSelectInitiative;
    [SerializeField] private GameObject previewPrefab;
    [SerializeField] private HorizontalLayoutGroup horizontalLayoutGroup;
    private RectTransform previewRT;
    private RectTransform rectTransform;
    private HeroActionCard actionCard;
    private Vector3 originalPosition;
    private float originalWidth;
    private Sequence sequence;
    private bool isDiscarded;
    public bool IsOnGoingEffect { get; private set; }
    private bool isHovered;
    private bool canSelect = true;
    private bool isSelected = false;
    private const float CARD_MOVE_TIME = 0.2f;

    private void Awake()
    {
        UpdateVisualUnselect();
    }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;   
        originalWidth = rectTransform.rect.width;  
    }

    public HeroActionCard GetActionCard() => actionCard;

    public void SetInfo(HeroActionCard card, bool isDiscarded = false, bool isBurned = false, bool isOnGoingEffect = false)
    {
        actionCard = card;
        textName.text = card.Name;
        textInitiative.text = card.InitiativeValue.ToString();
        imageBurnCard.gameObject.SetActive(false);
        this.isDiscarded = isDiscarded;
        IsOnGoingEffect = isOnGoingEffect;
        if (isDiscarded)
        {
            SetColorDiscarded();
            canSelect = false;
        }
        else if (isBurned)
        {
            SetColorBurned();
            canSelect = false;
        }
        else if (isOnGoingEffect)
        {
            SetColorOnGoingEffect();
            canSelect = false;
        }
                // horizontalLayoutGroup.enabled = false; 

    }

    public void OnSelect()
    {      
        UIInGameManager.Instance.SetActiveNotiMessage(false);
        if (!canSelect) return;
        isSelected = true;
        OnSelected?.Invoke(this, actionCard);
    }

    public void SetCanSelect(bool canSelect)
    {
        this.canSelect = canSelect;
    }

    public bool GetIsSelected() => isSelected;

    public void SetIsSelected(bool isSelected)
    {
        this.isSelected = isSelected;
    }

    private void SetColorDiscarded()
    {
        imageNameContainer.color = Color.gray;
        imageInitiativeContainer.color = Color.gray;
    }

    private void SetColorBurned()
    {
        imageNameContainer.color = Color.red;
        imageInitiativeContainer.color = Color.red;
    }

    private void SetColorOnGoingEffect()
    {
        UpdateVisualSelect();
        outlineSelectName.effectColor = Color.gray;
        outlineSelectInitiative.effectColor = Color.gray;
        outlineSelectName.enabled = true;
        outlineSelectInitiative.enabled = true;
    }

    public void UpdateVisualSelect()
    {
        outlineSelectName.enabled = true;
        outlineSelectInitiative.enabled = true;
    }

    public void UpdateVisualUnselect()
    {
        if (isSelected || IsOnGoingEffect) return;
        outlineSelectName.enabled = false;
        outlineSelectInitiative.enabled = false;
    }

    public void SetActiveImageCardToBurn(bool isActive)
    {
        imageBurnCard.gameObject.SetActive(isActive);
    }

    public void MoveRightAndExpand()
    {
        sequence?.Kill();

        sequence = DOTween.Sequence();
        // sequence.Join(rectTransform.DOLocalMove(new Vector3(originalPosition.x + 40f, originalPosition.y ,originalPosition.z), CARD_MOVE_TIME));
        sequence.Join(rectTransform.DOSizeDelta(
            new Vector2(originalWidth + 50f, rectTransform.sizeDelta.y),
            CARD_MOVE_TIME
        ));
    }

    public void ResetToOrigin()
    {
        sequence?.Kill();

        sequence = DOTween.Sequence();
        // sequence.Join(rectTransform.DOLocalMove(originalPosition, CARD_MOVE_TIME));
        sequence.Join(rectTransform.DOSizeDelta(
            new Vector2(originalWidth, rectTransform.sizeDelta.y),
            CARD_MOVE_TIME
        ));
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isHovered) return;
        isHovered = true;
        UpdateVisualSelect();
        MoveRightAndExpand();
        ShowPreview();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isHovered) return;
        isHovered = false;
        UpdateVisualUnselect();
        ResetToOrigin();
        HidePreview();
    }

    private void ShowPreview()
    {
        if (previewRT != null) return;

        ActionCardVisual go = UIInGameManager.Instance.GetHeroActionCardVisual();
        previewRT = go.GetComponent<RectTransform>();
        previewRT.gameObject.SetActive(true);
        go.SetInfo(actionCard);
        // previewRT.sizeDelta = new Vector2(500, 500);

        PositionPreview();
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
        imageBackground.GetComponent<RectTransform>().GetWorldCorners(corners);

        // corners:
        // 0 = bottom-left
        // 1 = top-left
        // 2 = top-right
        // 3 = bottom-right

        // 2. Lấy điểm bên phải image (giữa chiều cao)
        Vector3 worldPoint =
            (corners[2] + corners[3]) / 2; // midpoint right edge

        // 3. Convert world → local position trong canvas
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            UIInGameManager.Instance.GetTransformCardPreview().GetComponent<RectTransform>(),
            RectTransformUtility.WorldToScreenPoint(null, worldPoint + new Vector3(130, 0, 0)),
            null,
            out Vector2 localPoint
        );

        // 4. Set anchored position cho preview
        previewRT.anchoredPosition = localPoint;

        ClampToScreen(previewRT);
    }

    private void ClampToScreen(RectTransform rt)
    {
        Vector3[] previewCorners = new Vector3[4];
        rt.GetWorldCorners(previewCorners);

        Vector3 offset = Vector3.zero;

        // Tràn phải
        if (previewCorners[2].x > Screen.width)
            offset.x -= previewCorners[2].x - Screen.width;

        // Tràn trên
        if (previewCorners[2].y > Screen.height)
            offset.y -= previewCorners[2].y - Screen.height;

        // Tràn dưới
        if (previewCorners[0].y < 0)
            offset.y -= previewCorners[0].y;

        rt.position += offset;
    }
}