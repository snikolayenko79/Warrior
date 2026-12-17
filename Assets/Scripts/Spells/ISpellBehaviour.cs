using UnityEngine;

public interface ISpellBehaviour
{
    void Execute(ISpellCaster caster, OnSpellReady  onSpellReady);
}

public delegate void OnSpellReady(ISpellEntity spellEntity);

public abstract class SpellBehaviour : MonoBehaviour, ISpellBehaviour
{
    public abstract void Execute(ISpellCaster caster, OnSpellReady  onSpellReady);
}