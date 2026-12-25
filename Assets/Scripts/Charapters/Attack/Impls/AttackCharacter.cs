using UnityEngine;
using System.Collections.Generic;
using Zenject;

public class AttackCharacter : ActorCharacter, IAttacker, IAttackable, ISpellTarget, IDamageable
{
    public AudioSource attackSound;
    public AudioSource damageSound;
    public AudioSource deadSound;
    
    private IAttackController _attackController;

    private IAttackCharacterData _currentAttackCharacterData;

    public IAttackCharacterData CurrentAttackCharacterData
    {
        get
        {
            if (_currentAttackCharacterData == null)
                _currentAttackCharacterData = CharacterData as IAttackCharacterData;
            
            return _currentAttackCharacterData;
        }
    }

    [Inject]
    public void Construct(IAttackController attackController)
    {
        _attackController = attackController;
    }

    public override void OnEntityCreate()
    {
        base.OnEntityCreate();
        
        _attackController.RegisterAttacker(this);
        _attackController.RegisterAttackable(this);
    }

    public override void OnEntityDestroy()
    {
        base.OnEntityDestroy();
        
        _attackController.UnregisterAttacker(this);
        _attackController.UnregisterAttackable(this);
    }
    
    private IWeapon _selectedWeapon;
    [SerializeField] Transform weaponPoint;
    private GameObject _currentWeaponObject;
    
    public IWeapon SelectedWeapon
    {
        get => CurrentAttackCharacterData.SelectedWeapon;
        set  => CurrentAttackCharacterData.SelectedWeapon = value;
    }
    
    public Transform WeaponPoint => weaponPoint;
    public GameObject CurrentWeaponObject
    {
        get => _currentWeaponObject;
        set  => _currentWeaponObject = value;
    }

    private bool _isAttacking  = false;
    public bool IsAttacking
    {
        get => _isAttacking;
        set => _isAttacking = value;
    }
    
    private bool _isAttackStarted  = false;
    public bool IsAttackStarted
    {
        get => _isAttackStarted;
        set => _isAttackStarted = value;
    }
    
    public void Attack()
    {
        if (MyAnimator != null)
            MyAnimator.SetTrigger("Attack");
        
        if (attackSound)
            attackSound.Play();
    }
    
    [SerializeField] private SideType side;

    public SideType Side => side;

    public int Experience
    {
        get => CurrentAttackCharacterData.Experience;
        set => CurrentAttackCharacterData.Experience = value;
    }
    
    private float _lockAttackCounter = 0;
    
    public float LockAttackCounter
    {
        get => _lockAttackCounter;
        set  => _lockAttackCounter = value;
    }
    
    public override bool IsDead => CurrentAttackCharacterData.Health <= 0;

    public float Health
    {
        get => CurrentAttackCharacterData.Health;
        set => CurrentAttackCharacterData.Health = value;
    }
    
    public float MaxHealth
    {
        get => CurrentAttackCharacterData.MaxHealth;
        set => CurrentAttackCharacterData.MaxHealth = value;
    }

    [Range(0, 50f)]
    [SerializeField] private float baseDefense = 0;

    public IArmor SelectedArmor
    {
        get => CurrentAttackCharacterData.SelectedArmor;
        set  => CurrentAttackCharacterData.SelectedArmor = value;
    }
    
    public void ApplyAttackEffect(IWeapon weapon)
    {
        float defense = baseDefense;
        if (!SelectedArmor.IsUnityNull())
            defense += SelectedArmor.Defense;
        
        // Меньше 100%, чтобы в любом случае хоть какой-то урон наносился
        defense = Mathf.Min(defense, 90);

        float damageMultiplier = 1f - (defense / 100f);
        TakeDamage(weapon.Damage * damageMultiplier);
    }
    
    [System.Serializable]
    public struct SpellResistance
    {
        public SpellData spell;
        [Range(-100f, 200f)]
        public float resistancePercent; // 100 = иммунитет, 50 = резист 50%, -50 = уязвимость
    }
    
    [SerializeField] private List<SpellResistance> baseSpellResistances = new List<SpellResistance>();

    private float GetSpellResistance(SpellData spell)
    {
        float total = 0f;

        // 1. Суммируем базовые резисты существа
        foreach (var res in baseSpellResistances)
        {
            if (res.spell == spell)
                total += res.resistancePercent;
        }

        // // 2. TODO. Прибавляем резисты от экипировки
        // foreach (var eqRes in _equipmentResistances)
        // {
        //     if (eqRes.element == element) total += eqRes.resistancePercent;
        // }

        return total;
    }
    
    public void ApplySpellEffect(SpellData spellData)
    {
        float resistance = GetSpellResistance(spellData);

        // 100% сопротивления = полный иммунитет
        if (Mathf.Approximately(resistance, 100f))
        {
            Debug.Log($"{gameObject.name}: Иммунитет к {spellData}!");
            return;
        }

        // Переводим проценты в множитель: 0% -> 1.0, 50% -> 0.5, 120% -> -0.2
        float damageMultiplier = 1f - (resistance / 100f);
        TakeDamage(spellData.spellDamage * damageMultiplier);
    }
    
    public void TakeDamage(float damageAmount)
    {
        Debug.Log(this.name + ": -" + damageAmount + " health points");
        
        CurrentAttackCharacterData.Health -= damageAmount;
        
        if (MyAnimator)
            MyAnimator.SetTrigger("TakeDamage");

        if (damageSound)
            damageSound.Play();
        
        if (Health <= 0)
            Dead();
    }
    
    public virtual void Dead()
    {
        if (MyAnimator)
        {
            MyAnimator.SetBool("IsMoving", false);
            MyAnimator.SetTrigger("IsDead");
        }
        
        if (deadSound)
            deadSound.Play();

        MyRigidbody.isKinematic = true;
        
        Profile.SetVar<bool>(name + "_dead", true);
        
        OnDead?.Invoke(this);
    }
}