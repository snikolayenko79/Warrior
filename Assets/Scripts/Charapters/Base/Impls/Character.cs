using UnityEngine;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class Character : MonoBehaviour, ICharacter, IDataContainer, IMovable, IInteractor
{
    public Animator MyAnimator;

    private List<IBehaviour> _behaviours = new List<IBehaviour>();
    
    public List<IBehaviour> Behaviours
    {
        get => _behaviours;
        set => _behaviours = value;
    }

    public virtual void OnEntityCreate() {}
    public virtual void OnEntityDestroy() {}
    
    protected ICharacterData CharacterData;
    
    public IData Data => CharacterData;

    public virtual void InitializeData()
    {
        if (!Data.IsUnityNull())
        {
            Data.Container = this;
            Data.Initialize();
        }
    }

    public Rigidbody MyRigidbody;
    
    [SerializeField] private float MyMoveSpeed = 0.5f;

    private float _currentMoveSpeed = 0;
    
    public float MoveSpeed
    {
        get => _currentMoveSpeed;
        set  => _currentMoveSpeed = value;
    }

    public float MaxMoveSpeed => MyMoveSpeed;

    public Vector3 Orientation
    {
        // TODO. настраивать в редакторе.
        get => -this.transform.up;
    }
    
    public Vector3 Right
    {
        // TODO. настраивать в редакторе.
        get => this.transform.right;
    }
    
    private bool isMoving = false;

    public bool IsMoving
    {
        get => isMoving;
        set
        {
            isMoving = value;
            
            if (MyAnimator)
                MyAnimator.SetBool("IsMoving", IsMoving);
        }
    }
    
    private bool _isMovingPause = false;
    private float _movingPauseCounter = 0;

    public bool IsMovingPause => _isMovingPause;

    public void MovingPauseForAWhile(float pauseTime)
    {
        if (_isMovingPause)
        {
            _movingPauseCounter = Mathf.Max(_movingPauseCounter, pauseTime);
            return;
        }
        
        _isMovingPause = true;
        _movingPauseCounter = pauseTime;

        if (MyAnimator)
            MyAnimator.SetBool("IsMoving", _isMovingPause ? false : IsMoving);
    }

    public Vector3 Position
    {
        get => transform.position;
        set
        {
            MyRigidbody.MovePosition(value);
        }
    }
    
    private INavigationPath path;

    public INavigationPath CurrentPath
    {
        get => path;
        set => path = value;
    }
    
    public Vector3 Rotation
    {
        get => MyRigidbody.rotation.eulerAngles;
        set  => MyRigidbody.MoveRotation(Quaternion.Euler(value));
    }
    
    [SerializeField] private float MyRotateSpeed = 100;
    
    private float _currentRotateSpeed = 0;

    public float RotationSpeed
    {
        get => _currentRotateSpeed;
        set  => _currentRotateSpeed = value;
    }

    public float MaxRotationSpeed => MyRotateSpeed;

    private float _rotateDirection = 0;

    public float RotationDirection
    {
        get => _rotateDirection;
        set => _rotateDirection = value;
    }

    public bool IsRotating => RotationDirection != 0;
    
    public Transform MyTransform => this.transform;

    protected void Awake()
    {
        if (!MyAnimator)
            MyAnimator = this.GetComponent<Animator>();
        
        if (!MyRigidbody)
            MyRigidbody = this.GetComponent<Rigidbody>();
        
        if (CurrentPath == null)
            CurrentPath = GetComponent<INavigationPath>();
    }

    protected void OnEnable() { }
    
    protected void OnDisable() { }

    protected void Update()
    {
        if (_isMovingPause)
        {
            if (_movingPauseCounter > 0)
                _movingPauseCounter -= Time.deltaTime;
            else
            {
                _isMovingPause = false;
                
                if (MyAnimator)
                    MyAnimator.SetBool("IsMoving", IsMoving);
            }
        }
    }
    
    public virtual bool IsDead => false;
    
    public Action<Character> OnDead;

    public string Name => name;
}