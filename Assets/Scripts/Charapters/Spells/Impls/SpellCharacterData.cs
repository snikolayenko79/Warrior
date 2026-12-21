using UnityEngine;
using System.Collections.Generic;

public class SpellCharacterData : AttackCharacterData, ISpellCharacterData
{
    [SerializeField]protected float manaInit;
    
    protected float _currentMana;
    
    public float Mana
    {
        get => _currentMana;
        set
        {
            _currentMana = value;
            RaiseDataChanged();
        }
    }
    
    protected List<SpellData> _knownSpells = new List<SpellData>();
    
    public IReadOnlyList<SpellData> KnownSpells => _knownSpells;

    public void KnowSpell(SpellData spell)
    {
        if (!_knownSpells.Contains(spell))
        {
            _knownSpells.Add(spell);
            RaiseDataChanged();
        }
    }
    
    public override void OnInitialize()
    {
        base.OnInitialize();
        
        _currentMana = manaInit;
    }
}