using System;
using UnityEngine;
using System.Collections;
using Zenject;

namespace  Scenario
{
    public class FinalScreenLogic : ScenarioStageLogic
    {
        public UIView finalScreenViewPrefab;
        public float delay;
        
        private IUIManager _uiManager;
        
        private delegate void OnDialogueEnd();
        
        [Inject]
        public void Construct(IUIManager uiManager)
        {
            _uiManager = uiManager;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            yield return new WaitForSeconds(delay);
            _uiManager.OpenWindow(finalScreenViewPrefab.gameObject);
        }
    }
}