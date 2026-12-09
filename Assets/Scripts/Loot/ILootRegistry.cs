using UnityEngine;
using System;

public interface ILootRegistry
{
    public event Action<ILootSource> OnSourceRegistered;
    public event Action<ILootSource> OnSourceUnregistered;
    
    void Register(ILootSource source);
    void Unregister(ILootSource source);
}