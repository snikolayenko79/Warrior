using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceBlockLogic : SpellLogic
{
    public GameObject iceBlockPrefab;
    public float delay = 0;
    public float speed;
    public float startY;
    public float endY = 0;
    public float radius = 0;
    
    public override void Execute(ISpellCaster caster, SpellData spellData, SpellDlg onSpellReady, SpellDlg onSpellEnd)
    {
        StartCoroutine(ExecuteCoroutine(caster, spellData, onSpellReady, onSpellEnd));
    }

    private IEnumerator ExecuteCoroutine(ISpellCaster caster, SpellData spellData, SpellDlg onSpellReady, SpellDlg onSpellEnd)
    {
        yield return null;
        yield return  new WaitForSeconds(delay);

        Vector3 pos = caster.SpellSpawnPoint.position;
        pos.y = startY;
        GameObject iceBlock = Instantiate(iceBlockPrefab, pos, caster.SpellSpawnPoint.rotation * iceBlockPrefab.transform.rotation);
        iceBlock.transform.SetParent(this.transform, true);// отвязываем от персонажа, чтобы не влияло перемещение персонажа
        
        yield return null;
        
         while (pos.y < endY)
         {
             pos.y += (speed * Time.deltaTime);
             iceBlock.transform.position = pos;
             yield return null;
         }
         
         SpellEntity spellEntity = new SpellEntity(iceBlock.transform.position, radius);
         onSpellReady(spellEntity, caster, spellData, this);
         
         yield return  new WaitForSeconds(1);
         
         onSpellEnd(spellEntity, caster, spellData, this);
    }
}