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
        
        if (logicalActionName == "Attack" && context.FloatValue == 0)
        {
            if (_attacker == null || _attacker.IsDead)
                return;

            if (!_attacker.IsAttacking)
            {
                _attacker.IsAttacking = true;
            }
        }
        
        if (logicalActionName == "Spell" && context.FloatValue == 0)
        {
            if (_spellcaster == null || _spellcaster.IsDead || _spellcaster.AvailableSpells.Count == 0)
                return;

            if (!_spellcaster.IsSpellCast)
            {
                _spellcaster.IsSpellCast = true;
                _spellcaster.SelectedSpell = _spellcaster.AvailableSpells[0];
            }
        }
    }
}