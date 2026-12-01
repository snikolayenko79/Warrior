using Scenario;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

public class World1Installer : MonoInstaller
{
    [Header("Дверь волшебника, который дает заклинание.")]
    [SerializeField] private Door doorWizard;
    
    [Header("Дверь торговца.")]
    [SerializeField] private Door doorSeller;
    
    [Header("Блокиратор выхода из уровня.")]
    [SerializeField] private Collider exitBlocker;
    
    public override void InstallBindings()
    {
        Container.Bind<Door>().WithId("doorWizard").FromInstance(doorWizard);
        Container.Bind<Door>().WithId("doorSeller").FromInstance(doorSeller);
        
        Container.Bind<Collider>().FromInstance(exitBlocker);
    }
}