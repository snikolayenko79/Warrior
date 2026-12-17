using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Scenario
{
    public class WarriorAppearanceLogic : ScenarioStageLogic
    {
        [System.Serializable]
        public struct Entrance
        {
            public Transform spawnPoint;
            public SpecifiedPath path;
            public string fromLocationName;
        }
        
        public GameObject prefab;
        public InventoryItem defaultInventoryItem;
        public WeaponData defaultWeapon;
        public List<Entrance> entrances;
        public Dialogue dialogue = null;

        private ScenarioManager _scenarioManager;
        private ISceneLoader _sceneLoader;
        private IGameManager _gameManager;
        private IUIManager _uiManager;
        private IDialogManager _dialogManager;
        private IInventory _inventory;
        private IAttackController _attackController;
        private GameCharacterController _gameCharacterController;
        private BehaviourAttackPlayer _behaviourAttackPlayer;
        private BehaviourFollowPlayer _behaviourFollowPlayer;
        private BehaviourBase _behaviourFollowPath;
        private BehaviourBase _behaviourPlayerMove;
        private BehaviourBase _behaviourPlayerAttack;
        private BehaviourBase _behaviourPlayerInteract;
        private CameraMoverBase _cameraMover;
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            ISceneLoader sceneLoader,
            IGameManager gameManager,
            IUIManager uiManager,
            IDialogManager dialogManager,
            IAttackController attackController,
            IInventory inventory,
            GameCharacterController gameCharacterController,
            BehaviourAttackPlayer behaviourAttackPlayer,
            BehaviourFollowPlayer behaviourFollowPlayer,
            BehaviourFollowPath behaviourFollowPath,
            BehaviourPlayerMove behaviourPlayerMove,
            BehaviourPlayerAttack behaviourPlayerAttack,
            BehaviourPlayerInteract behaviourPlayerInteract,
            CameraMoverBase cameraMover)
        {
            _scenarioManager = scenarioManager;
            _sceneLoader = sceneLoader;
            _gameManager = gameManager;
            _uiManager = uiManager;
            _dialogManager = dialogManager;
            _inventory = inventory;
            _attackController = attackController;
            _gameCharacterController = gameCharacterController;
            _behaviourAttackPlayer = behaviourAttackPlayer;
            _behaviourFollowPlayer = behaviourFollowPlayer;
            _behaviourFollowPath = behaviourFollowPath;
            _behaviourPlayerMove = behaviourPlayerMove;
            _behaviourPlayerAttack = behaviourPlayerAttack;
            _behaviourPlayerInteract = behaviourPlayerInteract;
            _cameraMover = cameraMover;
        }

        protected override IEnumerator ExecuteCoroutine()
        {
            _gameManager.SetGameplayLocked(true);

            string locationName = _sceneLoader.GetActiveSceneName();
            string lastLocation = Profile.GetVar<string>("LastLocationName");
            bool isFirstAppear = string.IsNullOrEmpty(lastLocation);
            
            GetEntranceData(isFirstAppear, locationName, lastLocation, out Transform spawnPoint, out SpecifiedPath path);

            if (!spawnPoint)
            {
                Debug.LogError("WarriorAppearanceLogic: spawn point is not set!");
                yield break;
            }
            
            // СОЗДАЕМ ИГРОКА
            ICharacter character = CreatePlayer(spawnPoint);
        
            // ДАЕМ ДЕФОЛТНОЕ ОРУЖИЕ ПРИ ПЕРВОМ ВХОДЕ
            if (isFirstAppear)
            {
                _inventory.AddItemToInventory(defaultInventoryItem);
                if (character is IAttacker attacker)
                    _attackController.SelectWeapon(attacker, defaultWeapon);
            }

            Profile.SetVar<string>("LastLocationName", locationName);
            
            IMovable movable = character as IMovable;
            
            // ИДЕМ ОТ ТОЧКИ СПАВНА ДО ЗАДАННОЙ ПОЗИЦИИ
            if (!path.IsUnityNull())
            {
                if (!movable.IsUnityNull())
                {
                    movable.CurrentPath = path;
                    _gameCharacterController.StateStart(character, _behaviourFollowPath);
                    yield return null;
                    while (movable.IsMoving)
                        yield return null;
                    _gameCharacterController.StateEnd(character, _behaviourFollowPath);
                }
            }
            
            // ВКЛЮЧАЕМ ИНПУТ, ЧТОБЫ ИГРОК МОГ ЗАКРЫТЬ ДИАЛОГ
            _gameCharacterController.StateStart(character, _behaviourPlayerInteract);
            
            // ПЕРВАЯ РЕПЛИКА ИГРОКА ПРИ ПЕРВОМ ВХОДЕ
            if (isFirstAppear)
            {
                yield return new WaitForSeconds(0.50f);
                _dialogManager.StartDialogue(dialogue);
                while (_dialogManager.IsDialogueRunning)
                    yield return null;
            }
            
            // ПРИВЯЗКА КАМЕРЫ К ИГРОКУ
            if (!movable.IsUnityNull())
                _cameraMover.SetTarget(movable);
            
            // ВКЛЮЧАЕМ ИНПУТ ДЛЯ ИГРОКА, ПЕРЕМЕЩЕНИЕ И АТАКА
            _gameCharacterController.StateStart(character, _behaviourPlayerMove);
            _gameCharacterController.StateStart(character, _behaviourPlayerAttack);
            
            _gameManager.SetGameplayLocked(false);
        }

        private ICharacter CreatePlayer(Transform spawnPoint)
        {
            ICharacter character = _gameManager.CreateCharacter("Warrior", prefab, spawnPoint.position, spawnPoint.rotation * prefab.transform.rotation, SideType.Player);
            
            // TODO. Как минимум отказаться от добавления прямо в список.
            if (character is Player player)
            {
                _behaviourAttackPlayer.players.Add(player);
                _behaviourFollowPlayer.players.Add(player);
            }

            return character;
        }

        void GetEntranceData(bool isFirstAppear, string locationName, string lastLocation, out Transform spawnPoint, out SpecifiedPath path)
        {
            spawnPoint = null;
            path = null;
            
            if (isFirstAppear)
            {
                spawnPoint = entrances[0].spawnPoint;
                path = entrances[0].path;
            }
            else if (locationName != lastLocation)
            {
                for (int i = 0; i < entrances.Count; i++)
                {
                    Entrance entrance = entrances[i];
                    if (entrance.fromLocationName == lastLocation)
                    {
                        spawnPoint = entrance.spawnPoint;
                        path = entrance.path;
                        return;
                    }
                }
            }
            else
            {
                Entrance entrance = entrances[0];
                spawnPoint = entrance.path ? entrance.path.GetFinishWayPoint() : entrance.spawnPoint;
            }
        }
    }
}