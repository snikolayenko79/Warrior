using UnityEngine;
using System.Collections.Generic;

public class AttackController : MonoBehaviour, IAttackController
{
    public LayerMask playerLayer;
    public LayerMask enemyLayer;
    public List<Weapon> allWeapons = new List<Weapon>();
    public List<Armor> allArmors = new List<Armor>();
    public float attackDistance = 0.3f;
    [SerializeField] private GameObject hitEffectPrefab;
    
    private List<IAttacker> _attackers = new List<IAttacker>();
    private List<IAttackable> _attackables = new List<IAttackable>();

    public void RegisterAttacker(IAttacker attacker)
    {
        _attackers.Add(attacker);
    }

    public void UnregisterAttacker(IAttacker attacker)
    {
        _attackers.Remove(attacker);
    }

    public void RegisterAttackable(IAttackable attackable)
    {
        _attackables.Add(attackable);
    }

    public void UnregisterAttackable(IAttackable attackable)
    {
        _attackables.Remove(attackable);
    }

    public void UpdateAttack(IAttacker attacker)
    {
        if (attacker is { IsAttacking: true})
        {
            if (CanAttack(attacker))
                DoAttack(attacker);
            
            attacker.IsAttacking = false;
        }
    }

    public bool CanAttack(IAttacker attacker)
    {
        if (attacker.SelectedWeapon.IsUnityNull())
            return  false;
        
        bool bCanAttack = false;
        
        foreach (var attackable in _attackables)
        {
            if (CanAttack(attacker, attackable))
            {
                bCanAttack = true;
                break;
            }
        }
        
        return bCanAttack;
    }
    
    public bool CanAttack(IAttacker attacker, IAttackable attackable)
    {
        if (attackable.IsDead)
            return false;
        
        if (attacker.Side == SideType.Player && attackable.Side != SideType.Enemy)
            return false;
        
        if (attacker.Side == SideType.Enemy && attackable.Side != SideType.Player)
            return false;
        
        // TODO sqrMagnitude
        return Vector3.Distance(attacker.Position, attackable.Position) <= attackDistance;
    }

    private void DoAttack(IAttacker attacker)
    {
        if (attacker is { IsAttackStarted: true })
        {
            return;
        }

        if (attacker.SelectedWeapon == null)
            return;
        
        attacker.IsAttackStarted = true;
        attacker.Attack();

        WeaponBehaviour instantiatedWeaponBehaviour = Instantiate(attacker.SelectedWeapon.BehaviourPrefab, attacker.WeaponPoint.position, attacker.SelectedWeapon.BehaviourPrefab.transform.rotation);
        instantiatedWeaponBehaviour.transform.SetParent(attacker.WeaponPoint, true);
        instantiatedWeaponBehaviour.Execute(attacker, attacker.SelectedWeapon, OnAttack, OnAttackEnd);
        // {
        //     
        //     
        //     Destroy(instantiatedWeaponBehaviour.gameObject);
        //     instantiatedWeaponBehaviour = null;
        //     
        //     if (attacker != null)
        //         attacker.IsAttackStarted = false;
        // });
    }

    private void OnAttack(IAttacker attacker, IWeapon weapon, Collider attackZone)
    {
        // 1. Получаем размеры и координаты зоны
        Vector3 center = attackZone.bounds.center;
        Vector3 halfExtents = attackZone.bounds.extents;
        Quaternion orientation = attackZone.transform.rotation;

        // 2. Находим все коллайдеры врагов в зоне
        Collider[] hitColliders = Physics.OverlapBox(center, halfExtents, orientation, attacker is Enemy ? playerLayer : enemyLayer);

        // 3. Перебираем им и наносим урон через интерфейс
        foreach (Collider enemyCollider in hitColliders)
        {
            // TODO. Здесь можно развивать логику поражения. Например, проверять попадание в защиту - щит.
            // Пока здесь простая логика. Любая защита просто уменьшает урон.
            if (enemyCollider.TryGetComponent<IAttackable>(out var attackable))
            {
                if (!attackable.IsDead)
                {
                    float defense = 0;
                    if (!attackable.SelectedArmor.IsUnityNull())
                        defense += attackable.SelectedArmor.Defense;
                        
                    attackable.ApplyAttack(weapon.Damage - defense);

                    Instantiate(hitEffectPrefab, center, Quaternion.identity);
                }
            }
        }
    }
    
    private void OnAttackEnd(IAttacker attacker, WeaponBehaviour weaponBehaviour)
    {
        if (!attacker.IsUnityNull())
            attacker.IsAttackStarted = false;
        
        if (!weaponBehaviour.IsUnityNull())
            Destroy(weaponBehaviour.gameObject);
    }
    
    public IWeapon GetWeapon(string weaponName)
    {
        foreach (var weapon in allWeapons)
        {
            if (weapon.Name == weaponName)
                return weapon;
        }

        return null;
    }
    
    public void SelectWeapon(IAttacker attacker, IWeapon weapon)
    {
        if (attacker.IsUnityNull() || weapon.IsUnityNull())
            return;
        
        attacker.SelectedWeapon = weapon;
        
        if (attacker.CurrentWeaponObject)
            Destroy(attacker.CurrentWeaponObject);
        
        attacker.CurrentWeaponObject = Instantiate(attacker.SelectedWeapon.Prefab, attacker.WeaponPoint);
    }

    public IArmor GetArmor(string armorName)
    {
        foreach (var armor in allArmors)
        {
            if (armor.Name == armorName)
                return armor;
        }

        return null;
    }
    
    public void SelectArmor(IAttackable attackable, IArmor armor)
    {
        if (attackable.IsUnityNull() || armor.IsUnityNull())
            return;
        
         attackable.SelectedArmor = armor;
         
        // if (attacker.CurrentWeaponObject)
        //     Destroy(attacker.CurrentWeaponObject);
        
        // attacker.CurrentWeaponObject = Instantiate(attacker.SelectedWeapon.Prefab, attacker.WeaponPoint);
    }
}