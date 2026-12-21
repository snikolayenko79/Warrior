using UnityEngine;
using System;
using System.Collections.Generic;

public interface ISpellCaster
{
    float Mana { get; set; }
    IReadOnlyList<SpellData> KnownSpells { get; }
    void KnowSpell(SpellData spell);
    event Action<SpellData> OnSpellKnow;
    Transform SpellSpawnPoint { get; }
    void Spell(SpellData spell = null);
    bool IsSpellCast { get; set; }
    SpellData SelectedSpell { get; set; }
    bool IsSpellCastStarted { get; set; }
    bool IsDead { get; }
    Vector3 Position { get; set; }
    float LockSpellCounter { get; set; }
    SideType Side { get; }
}