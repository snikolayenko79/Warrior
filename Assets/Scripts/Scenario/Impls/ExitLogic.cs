using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Scenario
{
    public class ExitLogic : ScenarioStageLogic
    {
        [SerializeField] protected Dialogue cantLeaveMonsters = null;
        [SerializeField] private string moveToSceneName = "";
        [SerializeField] private SpecifiedPath path;
        
        private ScenarioManager _scenarioManager;
        protected IDialogManager _dialogueManager;
        protected ISceneLoader _sceneLoader;
        private IReadOnlyList<Collider> _blockers;
        private BehaviourBase _behaviourFollowPath;
        private GameCharacterController _gameCharacterController;
        private IGameManager _gameManager;
        private CameraMoverBase _cameraMover;
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            IDialogManager dialogueManager, 
            ISceneLoader sceneLoader,
            List<Collider> blockers,
            BehaviourFollowPath behaviourFollowPath,
            GameCharacterController gameCharacterController,
            IGameManager gameManager,
            CameraMoverBase cameraMover)
        {
            _scenarioManager = scenarioManager;
            _dialogueManager = dialogueManager;
            _sceneLoader = sceneLoader;
            _blockers = blockers;
            _behaviourFollowPath = behaviourFollowPath;
            _gameCharacterController = gameCharacterController;
            _gameManager = gameManager;
            _cameraMover = cameraMover;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            // ЕЩЕ НЕ УБИЛИ ВСЕХ МОНСТРОВ
            if (!Profile.GetVar<bool>(_sceneLoader.GetActiveSceneName()+"_AllEnemiesDie", false))
            {
                _dialogueManager.StartDialogue(cantLeaveMonsters);
                yield break;
            }
            
            // ОТВЯЗКА КАМЕРЫ ОТ ИГРОКА
            _cameraMover.SetTarget(null);
            
            // ПЕРЕХОД НА СЛЕД. СЦЕНУ
            _gameManager.SetGameplayLocked(true);
            foreach (var blocker in  _blockers)
                blocker.gameObject.SetActive(false);
            if (path)
            {
                ICharacter character = _gameManager.PlayerCharacter;
                if (character is Player player)
                {
                    player.CurrentPath = path;
                    _gameCharacterController.StateStart(player, _behaviourFollowPath);
                    yield return null;
                    while (player.IsMoving)
                        yield return null;
                }
            }
            _gameManager.SetGameplayLocked(false);
            
            // ЗАГРУЗКА НОВОЙ СЦЕНЫ
            _sceneLoader.LoadScene(moveToSceneName); 
        }
    }
}