using UnityEngine;
using System;
using System.Collections.Generic;

public class SpellCharacter : AttackCharacter, ISpellCaster
{
    [SerializeField] Transform spellSpawnPoint;
    
    private ISpellCharacterData _currentSpellCharacterData;

    public ISpellCharacterData CurrentSpellCharacterData
    {
        get
        {
            if (_currentSpellCharacterData == null)
                _currentSpellCharacterData = CharacterData as ISpellCharacterData;
            
            return _currentSpellCharacterData;
        }
    }
    
    public float Mana
    {
        get => _currentSpellCharacterData.Mana;
        set => _currentSpellCharacterData.Mana = value;
    }
    
    public IReadOnlyList<SpellData> KnownSpells => CurrentSpellCharacterData.KnownSpells;
    public void KnowSpell(SpellData spell)
    {
        CurrentSpellCharacterData.KnowSpell(spell);
        OnSpellKnow?.Invoke(spell);
    }
    
    public event Action<SpellData> OnSpellKnow;

    public Transform SpellSpawnPoint => spellSpawnPoint;

    public void Spell(SpellData spell = null)
    {
        if (MyAnimator != null)
            MyAnimator.SetTrigger("Spell");
    }
    
    private bool _isSpellCast = false;
    public bool IsSpellCast
    {
        get => _isSpellCast;
        set => _isSpellCast = value;
    }

    private SpellData _selectedSpell = null;
    public SpellData SelectedSpell
    {
        get => _selectedSpell;
        set => _selectedSpell = value;
    }

    private bool _isSpellCastStarted  = false;
    public bool IsSpellCastStarted
    {
        get => _isSpellCastStarted;
        set => _isSpellCastStarted = value;
    }
    
    private float _lockSpellCounter = 0;
    
    public float LockSpellCounter
    {
        get => _lockSpellCounter;
        set  => _lockSpellCounter = value;
    }
}
