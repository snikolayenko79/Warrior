using System.Collections;
using UnityEngine;

public class ForceLogic : SpellLogic
{
    public GameObject pentagramPrefab;
    public GameObject explosionPrefab;
    public float delay = 0;
    public float pentagramScaleFactor = 0;
    public float explosionScaleFactor = 0;
    public float explosionEffectRadius = 0;
    public float pentagramDuration = 0.2f;
    public float explosionDuration = 0.2f;
    public float startY;
    
    private MaterialPropertyBlock _propBlock;
    // В URP свойство называется "_BaseColor" (если не сработает, замените на "_Color")
    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    
    public override void Execute(ISpellCaster caster, SpellData spellData, SpellDlg onSpellReady, SpellDlg onSpellEnd)
    {
        StartCoroutine(ExecuteCoroutine(caster, spellData, onSpellReady, onSpellEnd));
    }

    private IEnumerator ExecuteCoroutine(ISpellCaster caster, SpellData spellData, SpellDlg onSpellReady, SpellDlg onSpellEnd)
    {
        yield return null;
        yield return  new WaitForSeconds(delay);
        
        float elapsedTime;
        Color clr;
        
        _propBlock = new MaterialPropertyBlock();
            
        Vector3 pos = caster.SpellSpawnPoint.position;
        pos.y = startY;
        
        GameObject pentagram = Instantiate(pentagramPrefab, pos, caster.SpellSpawnPoint.rotation * pentagramPrefab.transform.rotation);
        pentagram.transform.SetParent(this.transform, true);// отвязываем от персонажа, чтобы не влияло перемещение персонажа
        Renderer meshRenderer = pentagram.GetComponentInChildren<Renderer>();
        if (meshRenderer)
        {
            clr = meshRenderer.sharedMaterial.GetColor(BaseColorID);
            clr.a = 0;
            elapsedTime = 0f;
            Vector3 pentagramScale = pentagram.transform.localScale;
            float scaleFactor = 1;
            float k = 1;
            
            while (elapsedTime < pentagramDuration)
            {
                elapsedTime += Time.deltaTime;
                k = elapsedTime / pentagramDuration;
                clr.a = Mathf.Lerp(0, 0.20f, k);
                
                meshRenderer.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorID, clr);
                meshRenderer.SetPropertyBlock(_propBlock);
                
                scaleFactor = Mathf.Lerp(1, pentagramScaleFactor, k);
                pentagram.transform.localScale = pentagramScale * scaleFactor;
                
                yield return null;
            }
             clr.a = 0.20f;
             meshRenderer.GetPropertyBlock(_propBlock);
             _propBlock.SetColor(BaseColorID, clr);
             meshRenderer.SetPropertyBlock(_propBlock);
        }
        
        yield return null;
        
        GameObject explosion = Instantiate(explosionPrefab, pos, explosionPrefab.transform.rotation);
        explosion.transform.SetParent(this.transform, true);
        
        yield return null;
        
         elapsedTime = 0;
         Vector3 explosionScale = explosion.transform.localScale;
         meshRenderer = explosion.GetComponentInChildren<Renderer>();
         if (meshRenderer)
         {
             clr = meshRenderer.sharedMaterial.GetColor(BaseColorID);
             float scaleFactor = 1;
             while (elapsedTime < explosionDuration)
             {
                 elapsedTime += Time.deltaTime;
                 float k = elapsedTime / explosionDuration;
                 
                 clr.a = Mathf.Lerp(0.5f, 0, k);
                 meshRenderer.GetPropertyBlock(_propBlock);
                 _propBlock.SetColor(BaseColorID, clr);
                 meshRenderer.SetPropertyBlock(_propBlock);
                 
                 scaleFactor = Mathf.Lerp(1, explosionScaleFactor, k);
                 explosion.transform.localScale = explosionScale * scaleFactor;
              
                 yield return null;
             }

             meshRenderer.enabled = false;
         }
         
         //Destroy(pentagram.gameObject);

          SpellEntity spellEntity = new SpellEntity(pos, explosionEffectRadius);
          onSpellReady(spellEntity, caster, spellData, this);

          // Выжидаем паузу, чтобы все эффекты, например частицы завершили работу.
          yield return new WaitForSeconds(0.5f);
          
          onSpellEnd(spellEntity, caster, spellData, this);
    }
}