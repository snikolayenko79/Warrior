using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Equipment/Weapon")]
public class Weapon : ScriptableObject, IWeapon
{
    [SerializeField]private string weaponName;
    [SerializeField]private float weaponDamage;
    [SerializeField]private float damageChance;
    [SerializeField]private GameObject weaponPrefab;
    [SerializeField]private WeaponBehaviour weaponBehaviourPrefab;
    
    public string Name => weaponName;
    public float Damage => weaponDamage;
    public float Chance => damageChance;
    public GameObject Prefab => weaponPrefab;
    public WeaponBehaviour BehaviourPrefab => weaponBehaviourPrefab;
}