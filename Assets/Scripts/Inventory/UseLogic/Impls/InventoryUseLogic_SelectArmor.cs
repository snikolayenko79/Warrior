using UnityEngine;
using Zenject;

public class InventoryUseLogic_SelectArmor : InventoryUseLogic
{
    public Armor armor;
    public UIView TextView;

    private IAttackController _attackController;
    
    private IUIManager _uiManager;

    [Inject]
    public void Construct(IAttackController attackController, IUIManager uiManager)
    {
        _attackController = attackController;
        _uiManager  = uiManager;
    }
    
    public override bool Execute(IInventory inventoryData, IInventoryItem itemData)
    {
        
        _attackController.SelectArmor(inventoryData.Owner as IAttackable, armor);
        
        if (inventoryData.Owner is IMovable movable)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(movable.Position);
            _uiManager.CreateView(TextView.gameObject, armor.Name + " selected", screenPos.x, screenPos.y);
        }

        return true;
    }
}