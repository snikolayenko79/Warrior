using UnityEngine;
using System.Collections.Generic;

public abstract class AttackCharacterData : CharacterData, IAttackCharacterData
{
    [Header("Init data")]
    [SerializeField]protected float maxHealthInit;
    [SerializeField]protected int experienceInit;
    
    protected float _currentHealth;
    protected float _currentMaxHealth;
    protected int _currentExperience;
    protected WeaponData _selectedWeapon;
    protected List<SpellData> _knownSpells = new List<SpellData>();
    
    public float Health
    {
        get => _currentHealth;
        set
        {
            _currentHealth = Mathf.Clamp(value, 0, _currentMaxHealth);
            RaiseDataChanged();
        }
    }

    public float MaxHealth
    {
        get => _currentMaxHealth;
        set
        {
            _currentMaxHealth = value;
            RaiseDataChanged();
        }
    }

    public int Experience
    {
        get => _currentExperience;
        set
        {
            _currentExperience = value;
            RaiseDataChanged();
        }
    }
    
    public WeaponData SelectedWeapon
    {
        get => _selectedWeapon;
        set
        {
            _selectedWeapon = value;
            RaiseDataChanged();
        }
    }
    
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
        _currentMaxHealth = maxHealthInit;
        _currentHealth = _currentMaxHealth;
        _currentExperience = experienceInit;
    }
}