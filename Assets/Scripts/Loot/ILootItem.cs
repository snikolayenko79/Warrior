using UnityEngine;
using System;

public interface ILootItem
{
    GameObject GameObject { get; }
    void Init(Action<ILootItem> returnToPool);
}