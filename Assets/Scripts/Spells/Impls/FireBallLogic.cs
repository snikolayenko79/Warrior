using System.Collections;
using UnityEngine;

public class FireBallLogic : SpellLogic
{
    public GameObject projectilePrefab;
    public GameObject explosionPrefab;
    public float speed;
    public float distance;
    public float delay = 0;
    public float explosionScaleFactor = 0;
    public float explosionEffectRadius = 0;
    public float fadeDuration = 0.2f;
    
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
            
        GameObject projectile = Instantiate(projectilePrefab, caster.SpellSpawnPoint.position, caster.SpellSpawnPoint.rotation * projectilePrefab.transform.rotation);
        projectile.transform.SetParent(this.transform, true);// отвязываем от персонажа, чтобы не влияло перемещение персонажа
        Renderer meshRenderer = projectile.GetComponentInChildren<Renderer>();
        if (meshRenderer)
        {
            clr = meshRenderer.sharedMaterial.GetColor(BaseColorID);
            clr.a = 0;
            elapsedTime = 0f;
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                clr.a = Mathf.Lerp(0, 0.5f, elapsedTime / fadeDuration);
                
                meshRenderer.GetPropertyBlock(_propBlock);
                _propBlock.SetColor(BaseColorID, clr);
                meshRenderer.SetPropertyBlock(_propBlock);
                
                yield return null;
            }
             clr.a = 0.5f;
             meshRenderer.GetPropertyBlock(_propBlock);
             _propBlock.SetColor(BaseColorID, clr);
             meshRenderer.SetPropertyBlock(_propBlock);
        }
        
        yield return null;
        
         Vector3 moveTotal = Vector3.zero;
         while (moveTotal.magnitude < distance)
         {
             Vector3 move = projectile.transform.forward.normalized * (speed * Time.deltaTime);
             projectile.transform.position += move;
             moveTotal += move;
             yield return null;
         }
         
         GameObject explosion = Instantiate(explosionPrefab, projectile.transform.position, projectile.transform.rotation);
         explosion.transform.SetParent(this.transform, true);// отвязываем от персонажа, чтобы не влияло перемещение персонажа
         
         Destroy(projectile.gameObject);
         
         yield return null;
        
         elapsedTime = 0;
         Vector3 scale = explosion.transform.localScale;
         meshRenderer = explosion.GetComponentInChildren<Renderer>();
         if (meshRenderer)
         {
             clr = meshRenderer.sharedMaterial.GetColor(BaseColorID);
             float currScaleFactor = 1;
             while (elapsedTime < fadeDuration)
             {
                 elapsedTime += Time.deltaTime;
                 currScaleFactor = Mathf.Lerp(1, explosionScaleFactor, elapsedTime / fadeDuration);
                 explosion.transform.localScale = scale * currScaleFactor;
         
                 if (meshRenderer)
                 {
                     clr.a = Mathf.Lerp(0.5f, 0, elapsedTime / fadeDuration);
                  
                     meshRenderer.GetPropertyBlock(_propBlock);
                     _propBlock.SetColor(BaseColorID, clr);
                     meshRenderer.SetPropertyBlock(_propBlock);
                 }
              
                 yield return null;
             }

             meshRenderer.enabled = false;
         }

          SpellEntity spellEntity = new SpellEntity(explosion.transform.position, explosionEffectRadius);
          onSpellReady(spellEntity, caster, spellData, this);

          // Выжидаем паузу, чтобы все эффекты, например частицы завершили работу.
          yield return new WaitForSeconds(0.5f);
          
          onSpellEnd(spellEntity, caster, spellData, this);
    }
}