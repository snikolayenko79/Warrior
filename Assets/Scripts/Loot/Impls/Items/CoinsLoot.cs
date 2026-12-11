using UnityEngine;

public class CoinsLoot : LootItem
{
    [SerializeField] private int amount = 1;

    protected override bool TryApplyEffect(Collider target)
    {
        if (target.TryGetComponent<ICustomer>(out var customer))
        {
            customer.Coins += amount;
            return true;
        }
        return false;
    }
}