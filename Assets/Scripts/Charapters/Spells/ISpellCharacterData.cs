using System.Collections.Generic;

public interface ISpellCharacterData
{
    float Mana { get; set; }
    
    IReadOnlyList<SpellData> KnownSpells { get; }
    void KnowSpell(SpellData spell);
}