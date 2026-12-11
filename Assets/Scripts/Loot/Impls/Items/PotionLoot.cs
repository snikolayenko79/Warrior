using UnityEngine;
using Zenject;

public class PotionLoot : LootItem
{
    [SerializeField] private InventoryItem item;
    [SerializeField] private UIView textViewPrefab;
    
    private IInventory _inventory;
    private IUIManager _uiManager;
    
    [Inject]
    public void Construct(IInventory inventory, IUIManager uiManager)
    {
        _inventory = inventory;
        _uiManager  = uiManager;
    }
    
    protected override bool TryApplyEffect(Collider target)
    {
        if (_inventory.ItemsCount >= _inventory.MaxItemsCount)
        {
            _uiManager.CreateView(textViewPrefab.gameObject, "Your inventory is full!", (float)Screen.width/2.0f, (float)Screen.height*0.2f);
            return false;
        }
        
        _inventory.AddItemToInventory(item);
        return true;
    }
}