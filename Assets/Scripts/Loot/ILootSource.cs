using UnityEngine;
using System;

public interface ILootSource
{
    event Action<ILootSource, Vector3> OnLootReady;
    ILootTable LootTable { get; }
}