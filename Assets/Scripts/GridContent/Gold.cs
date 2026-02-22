using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class Gold : GridContent, ILootable
{
    [SerializeField] private TextMeshProUGUI textGold;
    [SerializeField] private float rotateSpeed = 90f; // độ / giây
    public int GoldAmount = 2;
    private const float OFFSET_Y = 1f;
    private const float DURATION = 0.7f;

    private void Awake()
    {
        // Reset alpha về 0
        Color color = textGold.color;
        color.a = 0f;
        textGold.color = color;
        textGold.text = $"{GoldAmount} GOLD";
    }


    void Update()
    {
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }

    public override string GetName() => "Gold";
    public override string GetDesc() => $"Value: {GoldAmount}";

    public void SetGoldAmount(int goldAmount)
    {
        GoldAmount = goldAmount;
    }

    public void Loot(BaseCharacter character, Action actionOnComplete)
    {
        PlayEffect(actionOnComplete);
    }

    public void PlayEffect(Action actionOnComplete)
    {
        RectTransform rt = textGold.rectTransform;

        // Reset alpha về 0
        Color color = textGold.color;
        color.a = 0f;
        textGold.color = color;

        Vector2 startPos = rt.anchoredPosition;
        Vector2 targetPos = startPos + Vector2.up * OFFSET_Y;

        // Kill tween cũ (tránh overlap)
        rt.DOKill();
        textGold.DOKill();

        // Move lên
        rt.DOAnchorPos(targetPos, DURATION).SetEase(Ease.OutQuad);

        // Fade in
        textGold.DOFade(1f, DURATION).OnComplete(() =>
        {
            textGold.color = color;
            Remove();
            DOVirtual.DelayedCall(1.5f, () => actionOnComplete?.Invoke());
        });
    }
}