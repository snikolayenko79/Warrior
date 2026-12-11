using Scenario;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

public class CommonWorldInstaller : MonoInstaller
{
    [Header("Менеджер игры.")]
    [SerializeField] private GameManager gameManager;
    
    [Header("Фабрика персонажей.")]
    [SerializeField] private CharacterFactory characterFactory;
    
    [FormerlySerializedAs("characterController")]
    [FormerlySerializedAs("_characterStateController")]
    [Header("Контроллер персонажей основной.")]
    [SerializeField] private GameCharacterController gameCharacterController;
    
    [Header("Контроллер атак.")]
    [SerializeField] private AttackController _attackController;
    
    [Header("Контроллер заклинаний.")]
    [SerializeField] private SpellController _spellController;
    
    [Header("Поведение - ввод для игрока.")]
    [SerializeField] private BehaviourPlayerMove _behaviourPlayerMove;
    [SerializeField] private BehaviourPlayerAttack _behaviourPlayerAttack;
    [SerializeField] private BehaviourPlayerInteract _behaviourPlayerInteract;
    
    [Header("Поведение - атаковать игрока.")]
    [SerializeField] private BehaviourAttackPlayer _behaviourAttackPlayer;
    
    [Header("Поведение - следовать за игроком.")]
    [SerializeField] private BehaviourFollowPlayer _behaviourFollowPlayer;
    
    [Header("Поведение - идти по заданному пути.")]
    [SerializeField] private BehaviourFollowPath _behaviourFollowPath;
    
    [Header("Инвентарь")]
    [SerializeField] private InventoryConfig inventoryConfig;
    
    [Header("Магазин")]
    [SerializeField] private StoreConfig storeConfig;
    
    [Header("Сценарий")]
    [SerializeField] private ScenarioData scenarioData;
    
    public override void InstallBindings()
    {
        Container.Bind<IGameManager>().FromInstance(gameManager);
        Container.BindInterfacesAndSelfTo<ObjectPool>().AsSingle();
        Container.Bind<ICharacterFactory>().FromInstance(characterFactory);
        Container.Bind<GameCharacterController>().FromInstance(gameCharacterController);
        Container.Bind<IAttackController>().FromInstance(_attackController);
        Container.Bind<ISpellController>().FromInstance(_spellController);
        Container.Bind<BehaviourPlayerMove>().FromInstance(_behaviourPlayerMove);
        Container.Bind<BehaviourPlayerAttack>().FromInstance(_behaviourPlayerAttack);
        Container.Bind<BehaviourPlayerInteract>().FromInstance(_behaviourPlayerInteract);
        Container.Bind<BehaviourAttackPlayer>().FromInstance(_behaviourAttackPlayer);
        Container.Bind<BehaviourFollowPlayer>().FromInstance(_behaviourFollowPlayer);
        Container.Bind<BehaviourFollowPath>().FromInstance(_behaviourFollowPath);

        Container.BindInstance(inventoryConfig).AsSingle();
        Container.Bind(typeof(IInventory)).To<Inventory>().AsSingle();
        
        Container.BindInstance(storeConfig).AsSingle();
        Container.Bind(typeof(IStore)).To<Store>().AsSingle();
        
        Container.BindInterfacesAndSelfTo<ScenarioManager>().AsSingle().NonLazy();
        Container.Bind<ScenarioData>().FromInstance(scenarioData);
        
        Container.BindInterfacesAndSelfTo<DialogueManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<DialogueActorsRegistry>().AsSingle().NonLazy();
        
        if (Camera.main.TryGetComponent<CameraMoverBase>(out CameraMoverBase cameraMover))
            Container.Bind<CameraMoverBase>().FromInstance(cameraMover).AsSingle();
        
        Container.BindInterfacesAndSelfTo<LootRegistry>().AsSingle();
        Container.BindInterfacesTo<LootDropController>().AsSingle();
    }
}