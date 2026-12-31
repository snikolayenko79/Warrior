using UnityEngine;
using System.Collections.Generic;
using Zenject;

public class SpellController : MonoBehaviour, ISpellController
{   
    //public LayerMask playerLayer;
    //public LayerMask enemyLayer;
    public List<SpellData> allSpells = new List<SpellData>();

    private IGameManager _gameManager;
    
    [Inject]
    public void Construct(IGameManager gameManager)
    {
        _gameManager = gameManager;
    }
    
    public void UpdateSpellCast(ISpellCaster caster)
    {
        if (caster is { IsSpellCast: true})
        {
            DoSpellCast(caster, caster.SelectedSpell);
            caster.IsSpellCast = false;
            caster.SelectedSpell = null;
        }
    }

    protected void DoSpellCast(ISpellCaster caster, SpellData spell)
    {
        if (caster is { IsSpellCastStarted: true})
            return;
        
        if (caster.Mana < spell.spellCost)
            return;
        
        caster.Mana -= spell.spellCost;
        caster.IsSpellCastStarted = true;
        caster.Spell();
        
        SpellLogic currentSpellLogic = Instantiate(spell.spellLogicPrefab, this.transform);
        currentSpellLogic.Execute(caster, spell, OnSpellReady, OnSpellEnd);
    }
    
    private void OnSpellReady(ISpellEntity spellEntity, ISpellCaster caster, SpellData spell, SpellLogic spellLogic)
    {
        IReadOnlyList<ICharacter> chatacters = _gameManager.GetCharactersBySide(caster.Side == SideType.Player ? SideType.Enemy : SideType.Player);
        Vector3 p;
        for (int i = chatacters.Count - 1; i >= 0; i--)
        {
            ICharacter character = chatacters[i];
            if (character is IMovable movable)
            {
                p = spellEntity.Position;
                p.y = movable.Position.y;
                if ((movable.Position - p).sqrMagnitude > spellEntity.SqrRadius)
                    continue;
            }
            
            if (!character.IsDead && character is ISpellTarget spellTarget)
                spellTarget.ApplySpell(spell);
        }
    }
    
    private void OnSpellEnd(ISpellEntity spellEntity, ISpellCaster caster, SpellData spell, SpellLogic spellLogic)
    {
        if (caster != null)
        {
            caster.IsSpellCastStarted = false;
        }

        if (!spellLogic.IsUnityNull())
        {
            Destroy(spellLogic.gameObject);
            spellLogic = null;
        }
    }

    public SpellData GetSpell(string spellName)
    {
        foreach (var spell in allSpells)
        {
            if (spell.spellName == spellName)
                return spell;
        }

        return null;
    }
    
    public void KnowSpell(ISpellCaster caster, SpellData spell)
    {
        caster.KnowSpell(spell);
    }
    
    public bool CanUseSpell(ISpellCaster caster, IAttackable attackable, out SpellData spell)
    {
        spell = null;
        
        if (attackable.IsDead)
            return false;
        
        if (caster.Side == SideType.Player && attackable.Side != SideType.Enemy)
            return false;
        
        if (caster.Side == SideType.Enemy && attackable.Side != SideType.Player)
            return false;
        
        // TODO sqrMagnitude и for
        foreach (SpellData currSpell in caster.KnownSpells)
        {
            float dist = Vector3.Distance(caster.Position, attackable.Position);
            if (dist > currSpell.castMinDistance && dist < currSpell.castMaxDistance)
            {
                spell = currSpell;
                return true;
            }
        }
        return false;
    }
}