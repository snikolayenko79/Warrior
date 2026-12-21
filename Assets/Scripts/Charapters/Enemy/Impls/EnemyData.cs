using System.Collections.Generic;

public class EnemyData : SpellCharacterData, IEnemyData
{
    public WeaponData selectedWeapon;
    public List<SpellData> knownSpells = new List<SpellData>();
    
    public override void OnInitialize()
    {
        base.OnInitialize();
        
        _selectedWeapon = selectedWeapon;
        foreach (var spell in knownSpells)
            _knownSpells.Add(spell);
            
    }
}