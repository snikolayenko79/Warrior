using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;

namespace Scenario
{
    public class FightLogic : ScenarioStageLogic
    {
[SerializeField]private string _fightEndedVar = "_AllEnemiesDie";
        private ScenarioManager _scenarioManager;
        private IGameManager _gameManager;
        private ISceneLoader _sceneLoader;
        
        List<Character> enemies = new List<Character>();
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            IGameManager gameManager,
            ISceneLoader sceneLoader)
        {
            _scenarioManager = scenarioManager;
            _gameManager = gameManager;
            _sceneLoader = sceneLoader;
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

            Profile.SetVar<bool>(_sceneLoader.GetActiveSceneName() + _fightEndedVar, true);
        }

        private void InitEnemiesList()
        {
            enemies.Clear();
            
            foreach (var enemy in _gameManager.GetCharactersBySide(SideType.Enemy))
            {
                if (enemy.TryGetComponent<Character>(out var ch))
                {
                    if (ch.IsDead)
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
    }
}