using System;
using UnityEngine;
using System.Collections;
using UnityEditorInternal;
using Zenject;

namespace  Scenario
{
    public class InteractLogicWorld3 : ScenarioStageLogic
    {
        public Dialogue dialogueWizard;
        public Dialogue dialogue2Wizard;
        public Dialogue dialogueVillager;
        public SpellData iceBlockSpell;
        public UIView TextViewPrefab;
        public ShopWindowUI ShopUIPrefab;
        
        private ScenarioManager _scenarioManager;
        private ISceneLoader _sceneLoader;
        private IGameManager _gameManager;
        private IDialogManager _dialogManager;
        private IUIManager _uiManager;
        private SpellController _spellController;
        private BehaviourPlayerInteract _behaviourInteract;

        private Dialogue _currentDialogue;
        
        private delegate void OnDialogueEnd();
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            ISceneLoader sceneLoader,
            IGameManager gameManager,
            IDialogManager dialogManager,
            IUIManager uiManager,
            SpellController spellController,
            BehaviourPlayerInteract behaviourInteract)
        {
            _scenarioManager = scenarioManager;
            _sceneLoader = sceneLoader;
            _gameManager = gameManager;
            _dialogManager = dialogManager;
            _uiManager = uiManager;
            _spellController = spellController;
            _behaviourInteract = behaviourInteract;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            _behaviourInteract.OnInteract += OnInteract;
            
            while (true)
                yield return null;
        }

        private void OnInteract(IInteractor playerInteractor, IInteractor interactor)
        {
            string locationName = _sceneLoader.GetActiveSceneName();
            
            if (interactor.Name == "Wizard2")
            {
                if (Profile.GetVar<bool>(locationName + "_WizardInteract", false))
                    StartCoroutine(ShowDialogue(dialogue2Wizard, null));
                else
                    StartCoroutine(ShowDialogue(dialogueWizard, () => 
                    {
                        AddSpell(playerInteractor as ISpellCaster);
                        Profile.SetVar<bool>(locationName + "_WizardInteract", true);
                    }));
            }
            else if (interactor.Name == "Villager")
            {
                StartCoroutine(ShowDialogue(dialogueVillager, null));
            }
            else if (interactor.Name == "Seller2")
            {
                ShowStore(playerInteractor as ICustomer);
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

        private void AddSpell(ISpellCaster spellCaster)
        {
            if (spellCaster.IsUnityNull())
                return;
            
            _spellController.AddSpell(spellCaster, iceBlockSpell);

            if (spellCaster is IMovable movable)
            {
                Vector3 screenPos = Camera.main.WorldToScreenPoint(movable.Position);
                _uiManager.CreateView(TextViewPrefab.gameObject, "+ spell", screenPos.x, screenPos.y);
            }
        }
        
        private void ShowStore(ICustomer customer)
        {
            _uiManager.OpenWindow(ShopUIPrefab.gameObject, customer);
        }
    }
}