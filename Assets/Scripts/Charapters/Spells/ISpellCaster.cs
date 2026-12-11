using UnityEngine;
using System.Collections.Generic;

public interface ISpellCaster
{
    IReadOnlyList<SpellData> KnownSpells { get; }
    void KnowSpell(SpellData spell);
    Transform SpellSpawnPoint { get; }
    void Spell(SpellData spell = null);
    bool IsSpellCast { get; set; }
    SpellData SelectedSpell { get; set; }
    bool IsSpellCastStarted { get; set; }
    bool IsDead { get; }
}