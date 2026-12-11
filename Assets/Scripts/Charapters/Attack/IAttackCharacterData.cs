using UnityEngine;
using System.Collections.Generic;

public interface IAttackCharacterData
{
    float Health { get; set; }
    float MaxHealth { get; set; }
    int Experience { get; set; }
    
    WeaponData SelectedWeapon { get; set; }
    
    IReadOnlyList<SpellData> KnownSpells { get; }
    void KnowSpell(SpellData spell);
}