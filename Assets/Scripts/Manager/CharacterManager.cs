using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterManager : Singleton<CharacterManager>
{
    public Action<BaseCharacter> OnRemovedCharacterFromUniqueList;
    private List<BaseHeroCharacter> listHero = new();
    private List<BaseEnemyCharacter> listEnemy = new();
    private List<BaseEnemyCharacter> listUniqueEnemy = new();
    [SerializeField] private Transform characterContainer;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        BaseCharacter.OnAnyCharacterDead += BaseCharacter_OnAnyUnitDead;
        LevelCreator.OnCharacterAdded += LevelCreator_OnCharacterAdded;
    }

    public void InitCharacters()
    {
        foreach(Transform child in characterContainer)
        {
            BaseCharacter baseCharacter = child.GetComponent<BaseCharacter>();
            if (baseCharacter == null || !child.gameObject.activeInHierarchy) continue;
            if (baseCharacter is BaseHeroCharacter hero)
            {
                listHero.Add(hero);
            }
            else if (baseCharacter is BaseEnemyCharacter enemy)
            {
                listEnemy.Add(enemy);
            }
        }

        listUniqueEnemy =
            listEnemy
                .GroupBy(e => new
                {
                    e.GetCharacterSO().Name,
                    e.IsEliteEnemy,
                })
                .Select(g => g.First())
                .ToList();
    }

    private void LevelCreator_OnCharacterAdded(BaseCharacter character)
    {
        if (character is BaseHeroCharacter hero)
        {
            listHero.Add(hero);
        }
        else if (character is BaseEnemyCharacter enemy)
        {
            listEnemy.Add(enemy);
            listUniqueEnemy =
                listEnemy
                    .GroupBy(e => new
                    {
                        e.GetCharacterSO().Name,
                        e.IsEliteEnemy,
                    })
                    .Select(g => g.First())
                    .ToList();
        }

    }

    private void BaseCharacter_OnAnyUnitDead(object sender, EventArgs e)
    {
        if (sender is BaseHeroCharacter hero)
        {
            listHero.Remove(hero);    
            OnRemovedCharacterFromUniqueList?.Invoke(hero);
        }
        if (sender is BaseEnemyCharacter enemy)
        {
            listEnemy.Remove(enemy);    
            listUniqueEnemy =
                listEnemy
                    .GroupBy(e => new
                    {
                        e.GetCharacterSO().Name,
                        e.IsEliteEnemy,
                    })
                    .Select(g => g.First())
                    .ToList();
            bool stillHasSameType = listEnemy.Any(e => e.GetType() == enemy.GetType() && e.IsEliteEnemy == enemy.IsEliteEnemy);

            if (!stillHasSameType)
            {
                // Remove khỏi unique
                OnRemovedCharacterFromUniqueList?.Invoke(enemy);
            }
        }
    }

    public List<BaseHeroCharacter> GetListHero() => listHero;
    public List<BaseEnemyCharacter> GetListEnemy() => listEnemy;
    public List<BaseEnemyCharacter> GetListUniqueEnemy() => listUniqueEnemy;
    public List<BaseCharacter> GetAllAliveCharacters()
    {
        List<BaseCharacter> result = new();

        foreach (BaseHeroCharacter hero in listHero)
        {
            if (hero != null && hero.IsAlive())
                result.Add(hero);
        }

        foreach (BaseEnemyCharacter enemy in listEnemy)
        {
            if (enemy != null && enemy.IsAlive())
                result.Add(enemy);
        }

        return result;
    }
}
