using System;
using UnityEngine;

public class LevelCreator : Singleton<LevelCreator>
{
    public static Action<BaseCharacter> OnCharacterAdded;
    [SerializeField] private LevelDataSO levelDataSO;
    [SerializeField] private Gold goldPrefab;
    [SerializeField] private Trap trapPrefab;
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private Transform transformCharacter;
    [SerializeField] private Transform transformGridContent;
    private float level;
    private int currentRoomUnlocked = 1;

    public LevelDataSO GetLevelDataSO() => levelDataSO;
    public int Level => (int)level;

    protected override void Awake()
    {
        base.Awake();
    }

    protected void Start()
    {
        BaseCharacter.OnAnyCharacterDead += BaseCharacter_OnAnyCharacterDead;
        Door.OnDoorOpened += Door_OnOpened;
        CreateStartingPosition();
        SpawnEnemies();
        SpawnTraps();
        SpawnGridContent();
        CharacterManager.Instance.InitCharacters();
        SetHeroStartingPositions();
        SetLevel();
    }

    private void Door_OnOpened(int room)
    {
        currentRoomUnlocked = room;
        SpawnEnemies(false);
    }

    private void BaseCharacter_OnAnyCharacterDead(object sender, EventArgs e)
    {
        if (sender is BaseEnemyCharacter enemy)
        {
            GridPosition gridPosition = enemy.GetGridPosition();
            if (!LevelGrid.Instance.HasAnyGridContentOnGridPosition(gridPosition))
            {
                Gold gold = Instantiate(goldPrefab, transformGridContent);
                gold.transform.position = enemy.transform.position;
                gold.SetGoldAmount(Level);
                LevelGrid.Instance.SetGridContentAtGridPosition(gridPosition, gold);
            }
        }
    }

    public void CreateStartingPosition()
    {
        foreach(GridCoordinate gridCoordinate in levelDataSO.listStartingPosition)
        {
            int x = gridCoordinate.x;
            int z = gridCoordinate.z;
            LevelGrid.Instance.SetStartingPosition(new GridPosition(x, z));
        }
    }

    public void SetHeroStartingPositions()
    {
        for (int i = 0; i < CharacterManager.Instance.GetListHero().Count; i++)
        {
            BaseHeroCharacter hero = CharacterManager.Instance.GetListHero()[i];
            hero.SetStartingPosition(LevelGrid.Instance.GetListStartingPosition()[i]);
        }
    }

    private void SpawnEnemies(bool isFirstSpawn = true)
    {
        if (isFirstSpawn)
        {
            GameResultManager.Instance.TotalEnemyCount = levelDataSO.listEnemySpawner.Count;
        }
        foreach(GridEnemySpawner gridEnemySpawner in levelDataSO.listEnemySpawner)
        {
            if (gridEnemySpawner.room != currentRoomUnlocked) continue;
            BaseEnemyCharacter enemy = Instantiate(gridEnemySpawner.enemy, transformCharacter);
            int x = gridEnemySpawner.gridCoordinate.x;
            int z = gridEnemySpawner.gridCoordinate.z;
            enemy.SetStartingPosition(new GridPosition(x, z));

            if (!isFirstSpawn)
            {
                enemy.SetLevel(Level);
                OnCharacterAdded?.Invoke(enemy);
            }
        }
    }

    private void SpawnTraps()
    {
        foreach(GridTrapSpawner gridTrapSpawner in levelDataSO.listTrapSpawner)
        {
            if (gridTrapSpawner.room != currentRoomUnlocked) continue;
            Trap trap = Instantiate(trapPrefab, transformGridContent);
            int x = gridTrapSpawner.gridCoordinate.x;
            int z = gridTrapSpawner.gridCoordinate.z;
            GridPosition gridPosition = new(x, z);
            trap.transform.position = LevelGrid.Instance.GetWorldPosition(gridPosition);

            foreach(EStatusEffect statusEffect in gridTrapSpawner.listEffect)
            {
                trap.AddEffect(Utils.GetActionEffectFromEnum(statusEffect));
            }
        }
    }

    private void SpawnGridContent()
    {
        foreach(GridContentSpawner gridGoldSpawner in levelDataSO.listGoldSpawner)
        {
            if (gridGoldSpawner.room != currentRoomUnlocked) continue;
            Gold gold = Instantiate(goldPrefab, transformGridContent);
            int x = gridGoldSpawner.gridCoordinate.x;
            int z = gridGoldSpawner.gridCoordinate.z;
            GridPosition gridPosition = new(x, z);
            gold.transform.position = LevelGrid.Instance.GetWorldPosition(gridPosition);
        }
        foreach(GridContentSpawner gridGoldSpawner in levelDataSO.listGoldSpawner)
        {
            if (gridGoldSpawner.room != currentRoomUnlocked) continue;
            Chest chest = Instantiate(chestPrefab, transformGridContent);
            int x = gridGoldSpawner.gridCoordinate.x;
            int z = gridGoldSpawner.gridCoordinate.z;
            GridPosition gridPosition = new(x, z);
            chest.transform.position = LevelGrid.Instance.GetWorldPosition(gridPosition);
        }
    }

    private void SetLevel()
    {
        foreach(BaseHeroCharacter hero in CharacterManager.Instance.GetListHero())
        {
            level += hero.GetLevel();
        }
        level = Mathf.CeilToInt(level / CharacterManager.Instance.GetListHero().Count / 2);
        
        foreach(BaseEnemyCharacter enemy in CharacterManager.Instance.GetListEnemy())
        {
            enemy.SetLevel(Level);
        }

        foreach(Transform transform in transformGridContent)
        {
            if (transform.TryGetComponent(out Trap trap))
            {
                trap.SetDamage(Level + 1);
            }
            else if (transform.TryGetComponent(out Gold gold))
            {
                gold.SetGoldAmount(Level);
            }
        }
    }
}