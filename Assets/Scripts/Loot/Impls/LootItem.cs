using UnityEngine;
using System;

// 2. Базовый класс для лута
[RequireComponent(typeof(Collider))]
public abstract class LootItem : MonoBehaviour, ILootItem
{
    private Action<ILootItem> _returnToPool;
    private bool _isCollected;

    public GameObject GameObject => gameObject;

    public void Init(Action<ILootItem> returnToPool)
    {
        _returnToPool = returnToPool;
        _isCollected = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isCollected)
            return;

        // Наследник сам решает, подходит ли ему вошедший объект
        if (TryApplyEffect(other))
        {
            _isCollected = true;

            var callback = _returnToPool;
            _returnToPool = null;
            callback?.Invoke(this);
        }
    }

    protected abstract bool TryApplyEffect(Collider target);
}