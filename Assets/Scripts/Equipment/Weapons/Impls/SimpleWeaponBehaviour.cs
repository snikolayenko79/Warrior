using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleWeaponBehaviour : WeaponBehaviour
{
    [Tooltip("Время от начала атаки до момента применения. Синхронизировать с анимацией удара.")]
    public float timeToApplyAttack = 0;
    [Tooltip("Время от начала атаки до момента завершения. Синхронизировать с анимацией удара.")]
    public float timeToAttackEnd = 0;
    
    public override void Execute(IAttacker attacker, IWeapon weapon, OnAttack onAttack, OnAttackEnd onAttackEnd)
    {
        StartCoroutine(ExecuteCoroutine(attacker, weapon, onAttack, onAttackEnd));
    }

    private IEnumerator ExecuteCoroutine(IAttacker attacker, IWeapon weapon, OnAttack onAttack, OnAttackEnd onAttackEnd)
    {
        Collider collider = attacker.CurrentWeaponObject.GetComponent<Collider>();
        
        yield return new WaitForSeconds(timeToApplyAttack);
        
        onAttack(attacker, weapon, collider);
        
        yield return new WaitForSeconds(timeToAttackEnd);
        
        onAttackEnd(attacker, this);
    }
}
