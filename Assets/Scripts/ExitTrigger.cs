using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Zenject;
using Scenario;

public class ExitTrigger : MonoBehaviour
{
    [SerializeField] private string scenarioTriggerName = "Exit";
    
    private ScenarioManager _scenarioManager;
    
    [Inject]
    public void Construct(ScenarioManager scenarioManager)
    {
        _scenarioManager = scenarioManager;
    }

    // Вызывается, например, при входе игрока в триггер-коллайдер двери перехода
    private void OnTriggerEnter(Collider other)
    {
        if (_scenarioManager.IsUnityNull())
            return;
        
        // Проверяем, что это именно игрок
        if (other.CompareTag("Player"))
            _scenarioManager.SetTrigger(scenarioTriggerName, true);
    }
}