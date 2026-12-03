using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Scenario
{
    public class ExitLogicBase : ScenarioStageLogic
    {
        [SerializeField] private string moveToSceneName = "";
        [SerializeField] private SpecifiedPath path;
        
        private ScenarioManager _scenarioManager;
        protected ISceneLoader _sceneLoader;
        private IReadOnlyList<Collider> _blockers;
        private BehaviourBase _behaviourFollowPath;
        private GameCharacterController _gameCharacterController;
        private IGameManager _gameManager;
        private CameraMoverBase _cameraMover;
        private BehaviourBase _behaviourPlayerInput;
        private BehaviourBase _behaviourPlayerInteract;
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            ISceneLoader sceneLoader,
            List<Collider> blockers,
            BehaviourFollowPath behaviourFollowPath,
            GameCharacterController gameCharacterController,
            IGameManager gameManager,
            CameraMoverBase cameraMover,
            BehaviourPlayerInput behaviourPlayerInput,
            BehaviourPlayerInteract behaviourPlayerInteract)
        {
            _scenarioManager = scenarioManager;
            _sceneLoader = sceneLoader;
            _blockers = blockers;
            _behaviourFollowPath = behaviourFollowPath;
            _gameCharacterController = gameCharacterController;
            _gameManager = gameManager;
            _cameraMover = cameraMover;
            _behaviourPlayerInput = behaviourPlayerInput;
            _behaviourPlayerInteract = behaviourPlayerInteract;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            ICharacter character = _gameManager.PlayerCharacter;
            if (character is Player player)
            {
                // ОТВЯЗКА КАМЕРЫ ОТ ИГРОКА
                _cameraMover.SetTarget(null);
            
                // ВЫКЛЮЧАЕМ ИНПУТ ДЛЯ ИГРОКА
                _gameCharacterController.StateEnd(player, _behaviourPlayerInput);
                _gameCharacterController.StateEnd(player, _behaviourPlayerInteract);
            
                // ПЕРЕХОД НА СЛЕД. СЦЕНУ
                _gameManager.SetGameplayLocked(true);
                foreach (var blocker in  _blockers)
                    blocker.gameObject.SetActive(false);
                if (path)
                {
                    player.CurrentPath = path;
                    _gameCharacterController.StateStart(player, _behaviourFollowPath);
                    yield return null;
                    while (player.IsMoving)
                    {
                        yield return null;
                    
                    }
                }
                _gameManager.SetGameplayLocked(false);
            }
            
            // ЗАГРУЗКА НОВОЙ СЦЕНЫ
            _sceneLoader.LoadScene(moveToSceneName);
        }
    }
}