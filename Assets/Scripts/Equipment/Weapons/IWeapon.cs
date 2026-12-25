using UnityEngine;

public interface IWeapon : IEquipment
{
    float Damage { get;}
    float Chance { get;}
    GameObject Prefab { get;}
    WeaponBehaviour BehaviourPrefab { get;}
}