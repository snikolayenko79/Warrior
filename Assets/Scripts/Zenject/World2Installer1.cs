using Scenario;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

public class World2Installer : MonoInstaller
{
    [Header("Блокиратор выхода из уровня.")]
    [SerializeField] private Collider exitBlocker1;
    [SerializeField] private Collider exitBlocker2;
    
    public override void InstallBindings()
    {
        Container.Bind<Collider>().FromInstance(exitBlocker1);
        Container.Bind<Collider>().FromInstance(exitBlocker2);
        Debug.Log("Binded");
    }
}