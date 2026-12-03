using System;
using UnityEngine;
using System.Collections;
using Zenject;

namespace  Scenario
{
    public class DialogWithFrostYodan: ScenarioStageLogic
    {
        public Dialogue dialogueFrostYodan;
        
        private ScenarioManager _scenarioManager;
        private ISceneLoader _sceneLoader;
        private IGameManager _gameManager;
        private IDialogManager _dialogManager;
        private GameCharacterController _gameCharacterController;
        private BehaviourPlayerInteract _behaviourPlayerInteract;
        private BehaviourPlayerAttack _behaviourPlayerAttack;
        private BehaviourAttackPlayer _behaviourEnemyAttack;
        private BehaviourFollowPlayer _behaviourFollowPlayer;
        private BehaviourFollowPath _behaviourFollowPath;

        private Dialogue _currentDialogue;
        
        private delegate void OnDialogueEnd();

        private bool _dialogEnded = false;
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            ISceneLoader sceneLoader,
            IGameManager gameManager,
            IDialogManager dialogManager,
            GameCharacterController gameCharacterController,
            BehaviourPlayerInteract behaviourPlayerInteract,
            BehaviourPlayerAttack behaviourPlayerAttack,
            BehaviourAttackPlayer behaviourEnemyAttack,
            BehaviourFollowPlayer behaviourFollowPlayer,
            BehaviourFollowPath behaviourFollowPath)
        {
            _scenarioManager = scenarioManager;
            _sceneLoader = sceneLoader;
            _gameManager = gameManager;
            _dialogManager = dialogManager;
            _gameCharacterController = gameCharacterController;
            _behaviourPlayerInteract = behaviourPlayerInteract;
            _behaviourPlayerAttack = behaviourPlayerAttack;
            _behaviourEnemyAttack = behaviourEnemyAttack;
            _behaviourFollowPlayer = behaviourFollowPlayer;
            _behaviourFollowPath = behaviourFollowPath;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            ICharacter character = _gameManager.PlayerCharacter;
            if (_gameManager.PlayerCharacter is Player player)
            {
                // ВЫКЛЮЧАЕМ ВОЗМОЖНОСТЬ ДЛЯ ИГРОКА АТАКОВАТЬ (чтобы не мешала диалогу с ледяным монстром)
                _gameCharacterController.StateEnd(player, _behaviourPlayerAttack);
                _behaviourPlayerInteract.OnInteract += OnInteract;
                
                while (!_dialogEnded)
                    yield return null;
                
                // ВКЛЮЧАЕМ ВОЗМОЖНОСТЬ ДЛЯ ИГРОКА АТАКОВАТЬ
                _gameCharacterController.StateStart(player, _behaviourPlayerAttack);
                _behaviourPlayerInteract.OnInteract -= OnInteract;
                
                // ДАЕМ ВОЗМОЖНОСТИ ЛЕДЯНОМУ МОНСТРУ ПРЕСЛЕДОВАТЬ ИГРОКА И АТАКОВАТЬ
                foreach (var obj in _gameManager.GetCharactersBySide(SideType.Enemy))
                {
                    if (obj.TryGetComponent<Enemy>(out Enemy enemy))
                    {
                        _gameCharacterController.StateStart(enemy, _behaviourEnemyAttack);
                        _gameCharacterController.StateStart(enemy, _behaviourFollowPlayer);
                        _gameCharacterController.StateStart(enemy, _behaviourFollowPath);
                    }
                    
                }
            }
        }

        private void OnInteract(IInteractor playerInteractor, IInteractor interactor)
        {
            if (interactor is IMovable movable)
            {
                if (movable.IsMoving)
                    return;
            }
            
            if (interactor.Name == "FrostYodan")
            {
                StartCoroutine(ShowDialogue(dialogueFrostYodan, () => _dialogEnded = true));
            }
        }

        private IEnumerator ShowDialogue(Dialogue dialogue, OnDialogueEnd onEnded)
        {
            _gameManager.SetGameplayLocked(true);
            
            _dialogManager.StartDialogue(dialogue);
            
            while (_dialogManager.IsDialogueRunning)
                yield return null;

            yield return new WaitForSeconds(0.3f);
            
            _gameManager.SetGameplayLocked(false);
            
            onEnded?.Invoke();
        }
    }
}