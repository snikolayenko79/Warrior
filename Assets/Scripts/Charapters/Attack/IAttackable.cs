using UnityEngine;

public interface IAttackable
{
    void OnEntityCreate();
    void OnEntityDestroy();
    
    Vector3 Position { get; }
    bool IsDead { get; }
    SideType Side { get; }
    
    float EquipmentDefense { get; set; }
    
    void ApplyAttackEffect(WeaponData weapon);
}