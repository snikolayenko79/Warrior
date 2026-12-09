using UnityEngine;
using System.Collections.Generic;

public readonly struct LootDrop
{
    public readonly GameObject Prefab;
    public readonly int Amount;

    public LootDrop(GameObject prefab, int amount)
    {
        Prefab = prefab;
        Amount = amount;
    }
}

public interface ILootTable
{
    IEnumerable<LootDrop> Roll();
}