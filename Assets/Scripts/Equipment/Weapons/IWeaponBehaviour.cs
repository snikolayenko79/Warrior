using UnityEngine;

public interface IWeaponBehaviour
{
    void Execute(IAttacker attacker, IWeapon weapon, OnAttack onAttack, OnAttackEnd onAttackEnd);
}