using UnityEngine;

public interface ISpellController
{
    void UpdateSpellCast(ISpellCaster caster);
    SpellData GetSpell(string spellName);
    void KnowSpell(ISpellCaster caster, SpellData spell);
}