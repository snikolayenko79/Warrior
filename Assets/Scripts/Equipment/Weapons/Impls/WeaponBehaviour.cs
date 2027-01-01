using UnityEngine;

public abstract class WeaponBehaviour : MonoBehaviour, IWeaponBehaviour
{
    public abstract void Execute(IAttacker attacker, IWeapon weapon, OnAttack onAttack, OnAttackEnd onAttackEnd);
}