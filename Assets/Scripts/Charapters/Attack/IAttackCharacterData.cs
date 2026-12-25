using UnityEngine;
using System.Collections.Generic;

public interface IAttackCharacterData
{
    float Health { get; set; }
    float MaxHealth { get; set; }
    int Experience { get; set; }
    
    IWeapon SelectedWeapon { get; set; }
    IArmor SelectedArmor { get; set; }
}