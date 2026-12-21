using UnityEngine;

public interface ISpellController
{
    void UpdateSpellCast(ISpellCaster caster);
    SpellData GetSpell(string spellName);
    void KnowSpell(ISpellCaster caster, SpellData spell);
    
    bool CanUseSpell(ISpellCaster caster, IAttackable attackable, out SpellData spell);
}