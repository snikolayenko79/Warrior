using UnityEngine;
using System;
using System.Collections.Generic;

public class LootRegistry : ILootRegistry
{
    public event Action<ILootSource> OnSourceRegistered;
    public event Action<ILootSource> OnSourceUnregistered;

    private readonly HashSet<ILootSource> _sources = new();
    
    public IReadOnlyCollection<ILootSource> Sources => _sources;

    public void Register(ILootSource source)
    {
        if (_sources.Add(source))
            OnSourceRegistered?.Invoke(source);
    }

    public void Unregister(ILootSource source)
    {
        if (_sources.Remove(source))
            OnSourceUnregistered?.Invoke(source);
    }
}