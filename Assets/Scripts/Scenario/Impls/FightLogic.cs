using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Scenario
{
    public class FightLogic : ScenarioStageLogic
    {
        [SerializeField] private string fightEndedVar = "_AllEnemiesDie";
        [SerializeField] private int experience = 5;
        [SerializeField] private UIView textViewPrefab;
        
        private ScenarioManager _scenarioManager;
        private IGameManager _gameManager;
        private ISceneLoader _sceneLoader;
        private IUIManager _uiManager;
        
        List<Character> enemies = new List<Character>();
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            IGameManager gameManager,
            ISceneLoader sceneLoader,
            IUIManager uiManager)
        {
            _scenarioManager = scenarioManager;
            _gameManager = gameManager;
            _sceneLoader = sceneLoader;
            _uiManager = uiManager;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            InitEnemiesList();

            float checkTimer = 0f;
            
            while (enemies.Count > 0)
            {
                checkTimer += Time.deltaTime;
        
                // Проверка на null срабатывает не каждый кадр!
                if (checkTimer >= 1.0f)
                {
                    checkTimer = 0f;
                    for (int i = enemies.Count - 1; i >= 0; i--)
                    {
                        if (enemies[i]?.IsUnityNull() ?? true)
                            enemies.RemoveAt(i);
                    }
                }
                
                yield return null;
            }

            if (!Profile.GetVar<bool>(_sceneLoader.GetActiveSceneName() + fightEndedVar, false))
                AddExpirience();
            Profile.SetVar<bool>(_sceneLoader.GetActiveSceneName() + fightEndedVar, true);
        }

        private void InitEnemiesList()
        {
            enemies.Clear();
            
            foreach (var enemy in _gameManager.GetCharactersBySide(SideType.Enemy))
            {
                if (enemy is Character ch)
                {
                    if (enemy.IsDead)
                        continue;
                    enemies.Add(ch);
                    ch.OnDead += OnDead;
                }
            }
        }

        private void OnDead(Character ch)
        {
            enemies.Remove(ch);
            ch.OnDead -= OnDead;
        }

        private void AddExpirience()
        {
            if (experience <= 0)
                return;
            
            if (_gameManager.PlayerCharacter is IAttacker attacker)
            {
                attacker.Experience += experience;

                if (textViewPrefab)
                {
                    Vector3 screenPos = Vector3.zero;
                    if (_gameManager.PlayerCharacter is IMovable movable)
                        screenPos = Camera.main.WorldToScreenPoint(movable.Position);
                    _uiManager.CreateView(textViewPrefab.gameObject, "+ " + experience.ToString() + " expirience",
                        screenPos.x, screenPos.y);
                }
            }
        }
    }
}