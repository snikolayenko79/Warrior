using UnityEngine;
using System.Collections;

namespace Scenario
{
    public class ExitLogicWillagers : ExitLogicEnemies
    {
        [SerializeField] private Dialogue cantLeaveVillagers = null;
        
        protected override IEnumerator ExecuteCoroutine()
        {
            // ЕЩЕ НЕ УБИЛИ ВСЕХ МОНСТРОВ
            if (!Profile.GetVar<bool>(_sceneLoader.GetActiveSceneName()+"_AllEnemiesDie", false))
            {
                _dialogueManager.StartDialogue(cantLeaveMonsters);
                yield break;
            }
            
            // ЕЩЕ НЕ ПОГОВОРИЛИ С ЖИТЕЛЯМИ
            string locationName = _sceneLoader.GetActiveSceneName();
            if (!Profile.GetVar<bool>(locationName + "_WizardInteract", false) || !Profile.GetVar<bool>(locationName + "_SellerInteract", false))
            {
                _dialogueManager.StartDialogue(cantLeaveVillagers);
                yield break;
            }

            yield return base.ExecuteCoroutine();
        }
    }
}