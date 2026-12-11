using UnityEngine;
using System;
using Zenject;

public class LootDropController : IInitializable, IDisposable
{
    private readonly ILootRegistry _registry;
    private readonly ObjectPool _objectPool;
    private readonly Action<ILootItem> _returnAction; // Кешируем делегат один раз!

    public LootDropController(ILootRegistry registry, ObjectPool objectPool)
    {
        _registry = registry;
        _objectPool = objectPool;
        _returnAction = ReturnLootToPool;
    }

    public void Initialize()
    {
        foreach (var source in _registry.Sources)
            SubscribeSource(source);

        _registry.OnSourceRegistered += SubscribeSource;
        _registry.OnSourceUnregistered += UnsubscribeSource;
    }

    public void Dispose()
    {
        _registry.OnSourceRegistered -= SubscribeSource;
        _registry.OnSourceUnregistered -= UnsubscribeSource;
    }

    private void SubscribeSource(ILootSource source)
    {
        if (!source.LootTable.IsUnityNull())
            source.OnLootReady += HandleLootReady;
    }

    private void UnsubscribeSource(ILootSource source)
    {
        if (!source.LootTable.IsUnityNull())
            source.OnLootReady -= HandleLootReady;
    }

private void HandleLootReady(ILootSource source, Vector3 pos)
    {
        _registry.Unregister(source); // сразу снимаем с учёта при смерти

        foreach (var drop in source.LootTable.Roll())
        {
            GameObject lootInstance = _objectPool.Get(drop.Prefab);
            lootInstance.transform.position = pos;
            if (lootInstance.TryGetComponent<ILootItem>(out ILootItem loot))
            {
                loot.Init(_returnAction);
            }
        }
    }
    
    private void SpawnLootItem(GameObject prefab, Vector3 position)
    {
        GameObject go = _objectPool.Get(prefab);
        LootItem loot = go.GetComponent<LootItem>();
        loot.Init(_returnAction); // 0 байт аллокаций при спавне
    }

    private void ReturnLootToPool(ILootItem item)
    {
        _objectPool.ReturnToPool(item.GameObject);
    }
}