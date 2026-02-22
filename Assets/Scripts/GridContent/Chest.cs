using System;

public class Chest : GridContent, ILootable
{
    public override string GetName() => "Chest";
    public override string GetDesc() => "";

    public void Loot(BaseCharacter character, Action actionOnComplete)
    {
        UIInGameManager.Instance.SetActiveGameMessage(true, $"{character.GetName()} looted a chest!");
    }
}