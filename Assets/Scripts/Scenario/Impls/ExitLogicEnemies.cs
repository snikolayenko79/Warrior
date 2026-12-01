using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Scenario
{
    public class ExitLogicEnemies : ExitLogicBase
    {
        [SerializeField] protected Dialogue cantLeaveMonsters = null;
        
        protected IDialogManager _dialogueManager;
        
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
            _dialogueManager = dialogueManager;
            base.Construct(scenarioManager, sceneLoader, blockers, behaviourFollowPath, gameCharacterController, gameManager, cameraMover);
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            Debug.Log("1");
            // ЕЩЕ НЕ УБИЛИ ВСЕХ МОНСТРОВ
            if (!Profile.GetVar<bool>(_sceneLoader.GetActiveSceneName()+"_AllEnemiesDie", false))
            {
                Debug.Log("2");
                _dialogueManager.StartDialogue(cantLeaveMonsters);
                yield break;
            }
            Debug.Log("3");
            yield return base.ExecuteCoroutine();
        }
    }
}