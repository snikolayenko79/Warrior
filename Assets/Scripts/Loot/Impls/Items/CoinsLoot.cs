using UnityEngine;
using Zenject;

public class CoinsLoot : LootItem
{
    [SerializeField] private int amount = 1;
    [SerializeField] private UIView textViewPrefab;
    
    private IUIManager _uiManager;
    
    [Inject]
    public void Construct(IUIManager uiManager)
    {
        _uiManager  = uiManager;
    }

    protected override bool TryApplyEffect(Collider target)
    {
        if (target.TryGetComponent<ICustomer>(out var customer))
        {
            customer.Coins += amount;
            _uiManager.CreateView(textViewPrefab.gameObject, "+" + amount.ToString() + " coins", (float)Screen.width/2.0f, (float)Screen.height*0.35f);
            return true;
        }
        return false;
    }
}