using UnityEngine;
using System;
using System.Collections.Generic;

public interface ILootRegistry
{
    IReadOnlyCollection<ILootSource> Sources { get; }
    
    public event Action<ILootSource> OnSourceRegistered;
    public event Action<ILootSource> OnSourceUnregistered;
    
    void Register(ILootSource source);
    void Unregister(ILootSource source);
}