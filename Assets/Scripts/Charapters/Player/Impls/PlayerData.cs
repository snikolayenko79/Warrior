using UnityEngine;
using Zenject;

public class PlayerData : SpellCharacterData, ICustomerData, ISavable
{
    [SerializeField]private int coinsInit;
    
    private int _currentCoins;
    
    private IAttackController _attackController;
    private ISpellController _spellController;

    public int Coins
    {
        get => _currentCoins;
        set
        {
            _currentCoins = value;
            RaiseDataChanged();
        }
    }

    [Inject]
    public void Construct(IAttackController attackController, ISpellController spellController)
    {
        _attackController = attackController;
        _spellController = spellController;
    }
    
    public override void OnInitialize()
    {
        Load();
    }

    public override void OnDataChanged()
    {
        Save();
    }

    public void Save()
    {
        Profile.SetVar<float>(Container.Name + "_maxHealth", _currentMaxHealth);
        Profile.SetVar<float>(Container.Name  + "_health", _currentHealth);
        Profile.SetVar<int>(Container.Name  + "_coins", _currentCoins);
        Profile.SetVar<int>(Container.Name  + "_experience", _currentExperience);
        Profile.SetVar<string>(Container.Name  + "_selWeapon", SelectedWeapon.IsUnityNull() ? "" : SelectedWeapon.Name);
        Profile.SetVar<string>(Container.Name  + "_selArmor_0", SelectedArmor.IsUnityNull() ? "" : SelectedArmor.Name);
        Profile.SetVar<int>(Container.Name  + "_knownSpellCount", _knownSpells.Count);
        Profile.SetVar<float>(Container.Name  + "_mana", _currentMana);
        for (int i = 0; i < _knownSpells.Count; i++)
        {
            SpellData spell = _knownSpells[i];
            Profile.SetVar<string>(Container.Name  + "_knownSpell_" + i.ToString(), spell.IsUnityNull() ? "" : spell.spellName);
        }
        Profile.SetVar<bool>(Container.Name  + "_isNewData", false);
    }
    
    public void Load()
    {
        _currentMaxHealth = Profile.GetVar<float>(Container.Name  + "_maxHealth", maxHealthInit);
        _currentHealth = Profile.GetVar<float>(Container.Name  + "_health", _currentMaxHealth);
        _currentCoins = Profile.GetVar<int>(Container.Name  + "_coins", coinsInit);
        _currentExperience = Profile.GetVar<int>(Container.Name  + "_experience", experienceInit);
        
        string selWeapon = Profile.GetVar<string>(Container.Name  + "_selWeapon");
        if (!string.IsNullOrEmpty(selWeapon))
            _selectedWeapon = _attackController.GetWeapon(selWeapon);
        
        string selArmor = Profile.GetVar<string>(Container.Name  + "_selArmor_0");
        if (!string.IsNullOrEmpty(selArmor))
            _selectedArmor = _attackController.GetArmor(selArmor);
        
        _currentMana = Profile.GetVar<float>(Container.Name  + "_mana", manaInit);
        int spellsCount = Profile.GetVar<int>(Container.Name  + "_knownSpellCount", 0);
        for (int i = 0; i < spellsCount; i++)
        {
            string spellName = Profile.GetVar<string>(Container.Name  + "_knownSpell_" + i.ToString());
            if (!string.IsNullOrEmpty(selWeapon))
            {
                SpellData spell = _spellController.GetSpell(spellName);
                if (spell)
                    _knownSpells.Add(spell);
            }
        }
    }
}