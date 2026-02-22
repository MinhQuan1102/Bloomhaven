using System;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class EnemyPreviewVisual : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textHealth;
    [SerializeField] private TextMeshProUGUI textMovement;
    [SerializeField] private TextMeshProUGUI textAttack;
    [SerializeField] private TextMeshProUGUI textRange;
    [SerializeField] private TextMeshProUGUI textInnateStatsPrefab;
    [SerializeField] private Transform transformInnateStats;
    [SerializeField] private Image imageAvatar;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        textInnateStatsPrefab.gameObject.SetActive(false);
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

    public void SetInfo(BaseCharacter enemy)
    {
        int level = enemy.GetLevel();
        textName.text = $"[Level {level}] {enemy.GetName()}";
        textHealth.text = $"{enemy.GetHealth()}/{enemy.GetCharacterSO().GetEnemyStats(level).MaxHealth}";
        textMovement.text = $"{enemy.GetCharacterSO().GetEnemyStats(level).BaseMoveRange}";
        textAttack.text = $"{enemy.GetCharacterSO().GetEnemyStats(level).BaseDamage}";
        textRange.text = $"{enemy.GetCharacterSO().GetEnemyStats(level).BaseAttackRange}";
        imageAvatar.sprite = enemy.GetCharacterSO().Avatar;
        imageAvatar.preserveAspect = true;
    }
}