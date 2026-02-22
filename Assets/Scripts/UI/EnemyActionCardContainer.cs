using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class EnemyActionCardContainer : MonoBehaviour
{
    [SerializeField] private EnemyActionCardVisual enemyActionCardVisualPrefab;
    [SerializeField] private Transform container;

    private void Start()
    {
        CardSelectionManager.Instance.OnConfirmSelection += CardSelectionManager_OnConfirmSelection;
    }

    private void CardSelectionManager_OnConfirmSelection()
    {
        SetupEnemyCards();
    }

    public void SetupEnemyCards()
    {
        foreach(Transform child in container)
        {
            Destroy(child.gameObject);
        }

        List<BaseEnemyCharacter> listSortedEnemy = CharacterManager.Instance.GetListUniqueEnemy()
            .OrderBy(c => c.GetInitiativeValue())
            .ToList();
        // foreach(BaseEnemyCharacter enemy in listSortedEnemy)
        // {
        //     EnemyActionCardVisual enemyActionCardVisual = Instantiate(enemyActionCardVisualPrefab, container);
        //     enemyActionCardVisual.SetInfo(enemy.GetSelectedCard());
        // }

        Sequence seq = DOTween.Sequence();

        foreach (BaseEnemyCharacter enemy in listSortedEnemy)
        {
            EnemyActionCardVisual card =
                Instantiate(enemyActionCardVisualPrefab, container);

            card.SetInfo(enemy.GetSelectedCard());

            CanvasGroup cg = card.GetComponent<CanvasGroup>();
            cg.alpha = 0f;
            card.transform.localScale = Vector3.one * 0.9f;

            // Mỗi card xuất hiện sau 0.5s
            seq.AppendInterval(0.15f);

            seq.Append(cg.DOFade(1f, 0.5f));
            seq.Join(card.transform.DOScale(1f, 0.5f)
                .SetEase(Ease.OutBack));
        }

        seq.SetUpdate(true);
    }
}