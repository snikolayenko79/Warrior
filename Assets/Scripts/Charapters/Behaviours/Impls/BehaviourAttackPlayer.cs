using UnityEngine;
using System.Collections.Generic;
using Zenject;

public class BehaviourAttackPlayer : BehaviourBase
{
    public List<Player> players = new List<Player>();
    
    const float PauseBetweenAttacks = 2f;

    private IAttackController _attackController;
    private ISpellController _spellController;

    [Inject]
    public void Construct(IAttackController attackController, ISpellController spellController)
    {
        _attackController = attackController;
        _spellController = spellController;
    }
    
    public override void StateStart(ICharacter character)
    {
        
    }
    
    public override void StateUpdate(ICharacter character)
    {
        if (character.IsDead)
            return;
        
        ISpellCaster caster = character as ISpellCaster;
        IAttacker attacker = character as IAttacker;
        
        bool isCaster = !caster.IsUnityNull();
        bool isAttacker = !attacker.IsUnityNull();
        
        if ((isAttacker && attacker.IsAttacking) || (isCaster && caster.IsSpellCast))
            return;
        
        if (isAttacker && attacker.LockAttackCounter > 0)
            attacker.LockAttackCounter -= Time.deltaTime;
        if (isCaster && caster.LockSpellCounter > 0)
            caster.LockSpellCounter -= Time.deltaTime;
        
        if ((isAttacker && attacker.LockAttackCounter > 0) || (isCaster && caster.LockSpellCounter > 0))
            return;
        
        foreach (var player in  players)
        {
            if (player.IsDead)
                continue;

            SpellData spell = null;
            if (isCaster && _spellController.CanUseSpell(caster, player, out spell) && TryUseSpell(caster, spell))
            {
                caster.LockSpellCounter = PauseBetweenAttacks;
                if (attacker is IMovable movable)
                {
                    RotateTowards(movable, player.Position);
                    movable.MovingPauseForAWhile(1f);
                }
                break;
            }
            if (isAttacker && _attackController.CanAttack(attacker, player) && TryToAttack(attacker))
            {
                attacker.LockAttackCounter = PauseBetweenAttacks;
                if (attacker is IMovable movable)
                {
                    RotateTowards(movable, player.Position);
                    movable.MovingPauseForAWhile(1f);
                }
                break;
            }
        }
    }
    
    private bool TryToAttack(IAttacker attacker)
    {
        if (attacker.SelectedWeapon.IsUnityNull())
            return false;
        
        float t = attacker.Experience / 100f;
        float currentChance = Mathf.Lerp(1f, attacker.SelectedWeapon.Chance, t);
        if (Random.value <= (currentChance / 100f))
        {
            attacker.IsAttacking = true;
            return  true;
        }

        return  false;
    }
    
    private bool TryUseSpell(ISpellCaster caster, SpellData spell)
    {
        if (Random.Range(0f, 100f) < spell.spellChance)
        {
            caster.IsSpellCast = true;
            caster.SelectedSpell = spell;
            return  true;
        }

        return  false;
    }
    
    private void RotateTowards(IMovable target, Vector3 targetPos)
    {
        Vector3 directionToPlayer = targetPos - target.Position;
        directionToPlayer.y = 0;

        float forwardDot = Vector3.Dot(target.Orientation, directionToPlayer.normalized);
        float angle = Mathf.Acos(forwardDot) * Mathf.Rad2Deg;
        if (angle > 1)
        {
            float sideDot = Vector3.Dot(target.Right, directionToPlayer.normalized);
            float direction = Mathf.Sign(sideDot);
            target.Rotation += new Vector3(0, 0, angle * direction);
        }
    }
    
    public override void StateEnd(ICharacter character)
    {
    }
}