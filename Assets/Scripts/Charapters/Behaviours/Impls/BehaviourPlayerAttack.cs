using UnityEngine;

public class BehaviourPlayerAttack : BehaviourBase
{
    private IAttacker _attacker;
    private ISpellCaster _spellcaster;
    private IInputListener _inputListener;
    
    public void SetInputListener(IInputListener inputListener)
    {
    }
    
    public override void StateStart(ICharacter character)
    {
        _attacker = character as IAttacker;
        _spellcaster  = character as ISpellCaster;
        
        TryGetComponent<IInputListener>(out _inputListener);

        if (_inputListener != null)
        {
            _inputListener.OnInputAction += OnInputAction;
        }
    }
    
    public override void StateEnd(ICharacter character)
    {
        if (_inputListener != null)
        {
            _inputListener.OnInputAction -= OnInputAction;
        }
    }

    public override void StateUpdate(ICharacter character)
    {
    }

    private void OnInputAction(string logicalActionName, InputContext context)
    {
        if (_gameManager.IsUnityNull() || _gameManager.IsGameplayLocked())
            return;

        if (context.FloatValue == 0)
        {
            if (logicalActionName == "Attack")
            {
                if (_attacker == null || _attacker.IsDead)
                    return;

                if (!_attacker.IsAttacking)
                {
                    _attacker.IsAttacking = true;
                }
            }
            
            if (logicalActionName == "Fireball" || logicalActionName == "IceBlock")
            {
                if (_spellcaster == null || _spellcaster.IsDead || _spellcaster.IsSpellCast)
                    return;
                
                SpellData spell = GetKnownSpell(_spellcaster, logicalActionName);
                if (spell)
                {
                    _spellcaster.IsSpellCast = true;
                    _spellcaster.SelectedSpell = spell;
                }
            }
        }
    }
    
    private SpellData GetKnownSpell(ISpellCaster spellcaster, string spellName)
    {
        foreach (var spell in spellcaster.KnownSpells)
        {
            if (spell && spell.spellName == spellName)
                return spell;
        }
        return null;
    }
}