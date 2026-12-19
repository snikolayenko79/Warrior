using System;
using UnityEngine;
using Zenject;

public class Player : SpellCharacter, IInventoryOwner, ICustomer
{
    [SerializeField]private PlayerData playerData;
    private IInventory _inventory;
    
    private PlayerData _currentPlayerData;
    public PlayerData CurrentPlayerData
    {
        get
        {
            if (_currentPlayerData == null)
                _currentPlayerData = CharacterData as PlayerData;
            
            return _currentPlayerData;
        }
    }
    
    [Inject]
    public void Construct(IInventory inventory)
    {
        _inventory = inventory;
        _inventory.Owner = this;
    }
    
    protected new void Awake()
    {
        base.Awake();
        
        if (!playerData)
            Debug.LogError($"[Player] На объекте {name} отсутствует обязательный компонент данных PlayerData!", this);
    }
    
    public override void InitializeData()
    {
        CharacterData = playerData;
        base.InitializeData();
    }
    
    public IInventory CurrentInventory
    {
        get => _inventory;
        set => _inventory = value;
    }
    
    public int Coins
    {
        get => playerData.Coins;
        set
        {
            int oldValue = playerData.Coins;
            playerData.Coins = value;
            OnCoinsChanged?.Invoke(oldValue, value);
        }
    }

    public event Action<int, int> OnCoinsChanged;
}