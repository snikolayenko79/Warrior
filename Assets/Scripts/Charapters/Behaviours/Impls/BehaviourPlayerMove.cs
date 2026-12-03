using UnityEngine;

public class BehaviourPlayerMove : BehaviourBase
{
    private IMovable _movable;
    private IInputListener _inputListener;
    
    public void SetInputListener(IInputListener inputListener)
    {
    }
    
    public override void StateStart(ICharacter character)
    {
        _movable = character as IMovable;
        
        TryGetComponent<IInputListener>(out _inputListener);

        if (_inputListener != null)
        {
            _inputListener.OnInputAction += OnInputAction;
        }
    }
    
    public override void StateEnd(ICharacter character)
    {
        if (_inputListener != null)
        {
            _inputListener.OnInputAction -= OnInputAction;
        }
    }

    public override void StateUpdate(ICharacter character)
    {
    }

    private void OnInputAction(string logicalActionName, InputContext context)
    {
        if (_gameManager.IsUnityNull() || _gameManager.IsGameplayLocked())
        {
            if (!_movable.IsUnityNull())
            {
                _movable.IsMoving = false;
                _movable.RotationDirection = 0;
            }
            return;
        }

        if (logicalActionName == "Move")
        {
            if (_movable == null || _movable.IsDead)
                return;
            
            bool bMove= context.FloatValue != 0;

            if (bMove && !_movable.IsMoving)
            {
                _movable.IsMoving = true;
                _movable.MoveSpeed = 0;
            }
            else if (!bMove && _movable.IsMoving)
            {
                _movable.IsMoving = false;
            }
        }
            
        if (logicalActionName == "Rotate")
        {
            if (_movable == null || _movable.IsDead)
                return;
            
            bool bRotate = context.FloatValue != 0;

            if (bRotate && !_movable.IsRotating)
            {
                _movable.RotationDirection = context.FloatValue;
                _movable.RotationSpeed = 0;
            }
            else if (!bRotate && _movable.IsRotating)
            {
                _movable.RotationDirection = 0;
            }
        }
    }
}