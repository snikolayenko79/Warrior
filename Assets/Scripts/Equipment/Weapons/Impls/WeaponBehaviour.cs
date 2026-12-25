using UnityEngine;

public abstract class WeaponBehaviour : MonoBehaviour, IWeaponBehaviour
{
    public abstract void Execute(IAttacker caster, OnWeaponReadyToDamage  onWeaponReadyToDamage);
}