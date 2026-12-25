using UnityEngine;
using System.Collections.Generic;

public interface IAttackController
{
    void RegisterAttacker(IAttacker attacker);
    void UnregisterAttacker(IAttacker attacker);
    
    void RegisterAttackable(IAttackable attackable);
    void UnregisterAttackable(IAttackable attackable);
    
    IWeapon GetWeapon(string weaponName);
    void SelectWeapon(IAttacker attacker, IWeapon weapon);

    IArmor GetArmor(string armorName);
    void SelectArmor(IAttackable attackable, IArmor armor);
    
    void UpdateAttack(IAttacker attacker);
    
    bool CanAttack(IAttacker attacker);
    bool CanAttack(IAttacker attacker, IAttackable attackable);
}
