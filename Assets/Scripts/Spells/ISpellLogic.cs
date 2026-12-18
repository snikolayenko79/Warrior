using UnityEngine;

public interface ISpellLogic
{
    void Execute(ISpellCaster caster, SpellData spellData, SpellDlg onSpellReady, SpellDlg onSpellEnd);
}

public delegate void SpellDlg(ISpellEntity spellEntity, ISpellCaster caster, SpellData spellData, SpellLogic spellLogic);

public abstract class SpellLogic : MonoBehaviour, ISpellLogic
{
    public abstract void Execute(ISpellCaster caster, SpellData spellData, SpellDlg onSpellReady, SpellDlg onSpellEnd);
}