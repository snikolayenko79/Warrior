using UnityEngine;

public delegate void OnWeaponReadyToDamage(Collider damageZone);

public interface IWeaponBehaviour
{
    void Execute(IAttacker caster, OnWeaponReadyToDamage  onWeaponReadyToDamage);
}