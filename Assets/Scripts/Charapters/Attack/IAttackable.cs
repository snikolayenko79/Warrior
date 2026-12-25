using UnityEngine;

public interface IAttackable
{
    void OnEntityCreate();
    void OnEntityDestroy();
    
    Vector3 Position { get; }
    bool IsDead { get; }
    SideType Side { get; }
    
    IArmor SelectedArmor { get; set; }
    
    void ApplyAttackEffect(IWeapon weapon);
}