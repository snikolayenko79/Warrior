using UnityEngine;
using System;
using Zenject;

public class Enemy : AttackCharacter, ILootSource
{
    [Inject]
    public void Construct(IDialogueActorsRegistry registry, ILootRegistry lootRegistry)
    {
        base.Construct(registry);
        _lootRegistry  = lootRegistry;
    }
    
    [SerializeField] private EnemyData enemyData;

    protected new void Awake()
    {
        base.Awake();
        
        if (!enemyData)
            Debug.LogError($"[Enemy] На объекте {name} отсутствует обязательный компонент данных EnemyData!", this);
    }
    
    public override void InitializeData()
    {
        CharacterData = enemyData;
        base.InitializeData();
    }
    
    public event Action<ILootSource, Vector3> OnLootReady;
    
    [SerializeField] private LootTable lootTable;
    public ILootTable LootTable => lootTable;
    
    private ILootRegistry _lootRegistry;
    
    public override void Dead()
    {
        OnLootReady?.Invoke(this, Position);
        base.Dead();
    }
    
    public override void OnEntityCreate()
    {
        base.OnEntityCreate();
        _lootRegistry.Register(this);
    }

    public override void OnEntityDestroy()
    {
        base.OnEntityDestroy();
        _lootRegistry.Unregister(this);
    }
}