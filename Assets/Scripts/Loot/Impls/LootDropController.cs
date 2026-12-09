using UnityEngine;
using System;
using Zenject;

public class LootDropController : IInitializable, IDisposable
{
    private readonly ILootRegistry _registry;
    private readonly ObjectPool _objectPool;

    public LootDropController(ILootRegistry registry, ObjectPool objectPool)
    {
        _registry = registry;
        _objectPool = objectPool;
    }

    public void Initialize()
    {
        _registry.OnSourceRegistered += SubscribeSource;
        _registry.OnSourceUnregistered += UnsubscribeSource;
    }

    public void Dispose()
    {
        _registry.OnSourceRegistered -= SubscribeSource;
        _registry.OnSourceUnregistered -= UnsubscribeSource;
    }

    private void SubscribeSource(ILootSource source) => source.OnLootReady += HandleLootReady;
    private void UnsubscribeSource(ILootSource source) => source.OnLootReady -= HandleLootReady;

    private void HandleLootReady(ILootSource source, Vector3 pos)
    {
        _registry.Unregister(source); // сразу снимаем с учёта при смерти

        foreach (var drop in source.LootTable.Roll())
        {
            Debug.Log("Spawn " + drop.Prefab);
            
            GameObject lootInstance = _objectPool.Get(drop.Prefab);
            lootInstance.transform.position = pos;
        }
    }
}