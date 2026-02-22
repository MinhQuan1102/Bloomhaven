using System.Collections.Generic;

public class GridObject
{
    private GridPosition gridPosition;
    private readonly List<BaseCharacter> listCharacter;
    private GridContent gridContent;
    private int actionValue;
    private bool isStartingGrid;
    private bool isValid = true;

    public GridObject(GridPosition gridPosition)
    {
        this.gridPosition = gridPosition;
        listCharacter = new();
    }

    public GridPosition GetGridPosition() => gridPosition;
    public List<BaseCharacter> GetListCharacter()
    {
        return listCharacter;
    }

    public void SetActionValue(int actionValue) => this.actionValue = actionValue;
    public void SetValid(bool isValid) => this.isValid = isValid;
    public bool IsValid() => isValid;

    public void SetIsStartingGrid(bool isStartingGrid) => this.isStartingGrid = isStartingGrid;
    public bool IsStartingGrid() => isStartingGrid;

    public void AddCharacter(BaseCharacter character)
    {
        listCharacter.Add(character);
    }

    public void RemoveCharacter(BaseCharacter character)
    {
        listCharacter.Remove(character);
    }

    public bool HasAnyCharacter() => listCharacter.Count > 0;
    public bool HasAnyAlly(BaseCharacter character) => HasAnyCharacter() && GetCharacter().IsEnemy() == character.IsEnemy() && GetCharacter() != character;
    public bool HasAnyEnemy(bool isEnemy) => HasAnyCharacter() && GetCharacter().IsEnemy() != isEnemy;

    public BaseCharacter GetCharacter()
    {
        if (HasAnyCharacter())
        {
            return listCharacter[0];
        }
        else
        {
            return null;
        }
    }

    public void SetGridContent(GridContent gridContent) => this.gridContent = gridContent;
    public GridContent GetGridContent() => gridContent;
    public bool HasAnyGridContent() => gridContent != null;


    public override string ToString()
    {
        string str = "";
        foreach(BaseCharacter baseCharacter in listCharacter)
        {
            str += baseCharacter.GetName();
        }
        if (listCharacter.Count > 0)
        {
            str = string.Join(", ", listCharacter.ConvertAll(character => character.GetName()));
        }
        return $"x: {gridPosition.x}, z: {gridPosition.z} - {isValid}";
        return str;
    }

    
}