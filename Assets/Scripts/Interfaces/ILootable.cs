using System;

public interface ILootable
{
    void Loot(BaseCharacter character, Action actionOnComplete);
}