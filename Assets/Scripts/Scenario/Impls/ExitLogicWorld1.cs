using System;
using UnityEngine;
using System.Collections;

namespace Scenario
{
    public class ExitLogicWorld1 : ExitLogic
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
            if (!Profile.GetVar<bool>("VillagerInteract", false) || !Profile.GetVar<bool>("SellerInteract", false))
            {
                _dialogueManager.StartDialogue(cantLeaveVillagers);
                yield break;
            }

            yield return base.ExecuteCoroutine();
        }
    }
}