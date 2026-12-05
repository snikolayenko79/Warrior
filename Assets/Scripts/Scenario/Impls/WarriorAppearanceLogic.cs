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
            
            if (isFirstAppear)
            {
                // На всякий случай очистим профиль игрока. Чтобы все в нуля начиналось.
                Profile.ResetPlayerAsync();
                _inventory.RemoveItemFromInventory(defaultInventoryItem);
            }
            
            GetEntranceData(isFirstAppear, locationName, lastLocation, out Transform spawnPoint, out SpecifiedPath path);

            if (!spawnPoint)
            {
                Debug.LogError("WarriorAppearanceLogic: spawn point is not set!");
                yield break;
            }
            
            // СОЗДАЕМ ИГРОКА
            Player player = CreatePlayer(spawnPoint);
        
            // ДАЕМ ДЕФОЛТНОЕ ОРУЖИЕ ПРИ ПЕРВОМ ВХОДЕ
            if (isFirstAppear)
            {
                _inventory.AddItemToInventory(defaultInventoryItem);
                _attackController.SelectWeapon(player, defaultWeapon);
            }

            Profile.SetVar<string>("LastLocationName", locationName);
            
            // ИДЕМ ОТ ТОЧКИ СПАВНА ДО ЗАДАННОЙ ПОЗИЦИИ
            Debug.Log(path);
            if (!path.IsUnityNull())
            {
                player.CurrentPath = path;
                _gameCharacterController.StateStart(player, _behaviourFollowPath);
                yield return null;
                while (player.IsMoving)
                    yield return null;
                _gameCharacterController.StateEnd(player, _behaviourFollowPath);
            }
            
            // ПЕРВАЯ РЕПЛИКА ИГРОКА ПРИ ПЕРВОМ ВХОДЕ
            if (isFirstAppear)
            {
                yield return new WaitForSeconds(0.50f);
                _dialogManager.StartDialogue(dialogue);
                while (_dialogManager.IsDialogueRunning)
                    yield return null;
            }
            
            // ПРИВЯЗКА КАМЕРЫ К ИГРОКУ
            _cameraMover.SetTarget(player);
            
            // ВКЛЮЧАЕМ ИНПУТ ДЛЯ ИГРОКА
            _gameCharacterController.StateStart(player, _behaviourPlayerMove);
            _gameCharacterController.StateStart(player, _behaviourPlayerAttack);
            _gameCharacterController.StateStart(player, _behaviourPlayerInteract);
            
            _gameManager.SetGameplayLocked(false);
        }

        private Player CreatePlayer(Transform spawnPoint)
        {
            GameObject goPlayer = _gameManager.CreateCharacter("Warrior", prefab, spawnPoint.position, spawnPoint.rotation * prefab.transform.rotation, SideType.Player);
            Player player = goPlayer.GetComponent<Player>();
            
            // TODO. Как минимум отказаться от добавления прямо в список.
            _behaviourAttackPlayer.players.Add(player);
            _behaviourFollowPlayer.players.Add(player);

            return player;
        }

        void GetEntranceData(bool isFirstAppear, string locationName, string lastLocation, out Transform spawnPoint, out SpecifiedPath path)
        {
            spawnPoint = null;
            path = null;
            
            if (isFirstAppear)
            {
                spawnPoint = entrances[0].spawnPoint;
                path = entrances[0].path;
                Debug.Log("1");
            }
            else if (locationName != lastLocation)
            {
                Debug.Log("2");
                for (int i = 0; i < entrances.Count; i++)
                {
                    Entrance entrance = entrances[i];
                    if (entrance.fromLocationName == lastLocation)
                    {
                        spawnPoint = entrance.spawnPoint;
                        path = entrance.path;
                        Debug.Log(spawnPoint);
                        Debug.Log(path);
                        Debug.Log(entrance);
                        return;
                    }
                }
            }
            else
            {
                Debug.Log("4");
                Entrance entrance = entrances[0];
                spawnPoint = entrance.path ? entrance.path.GetFinishWayPoint() : entrance.spawnPoint;
            }
        }
    }
}