using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "New Weapon Data", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public float weaponDamage;
    public float damageChance;
    public GameObject weaponPrefab;
    public WeaponBehaviour weaponBehaviourPrefab;
}