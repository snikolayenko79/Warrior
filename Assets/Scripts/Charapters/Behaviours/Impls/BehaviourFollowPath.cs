using UnityEngine;

public class BehaviourFollowPath : MovableBehaviourBase
{
    private const float Treshold = 0.01f;
    private const float SqrTreshold = Treshold*Treshold;
    private const float OvershootRadius = 0.5f;
    private const float SqrOvershootRadius = OvershootRadius * OvershootRadius;
    
    public override void StateStart(ICharacter character)
    {
        if (character is IMovable movable)
        {
            movable.IsMoving = true;
            movable.MoveSpeed = 0;
        }
    }

    protected override void MovableUpdate(IMovable movable)
    {
        if (movable.IsDead)
            return;
        
        if (movable.CurrentPath == null)
        {
            movable.IsMoving = false;
            movable.RotationDirection = 0;
            return;
        }
        
        Vector3? targetPosition = movable.CurrentPath.GetCurrentTarget();
        if (!targetPosition.HasValue)
        {
            movable.IsMoving = false;
            movable.RotationDirection = 0;
            return;
        }

        if (!movable.IsMoving)
        {
            movable.IsMoving = true;
            movable.MoveSpeed = 0;
        }
        
        // TODO. Временно. Пока не переделан MoveController под перемещение к заданной точке.
        Vector3 toTarget = targetPosition.Value - movable.Position;
        float sqrDistance = toTarget.sqrMagnitude;
        float moveSpeed = Mathf.Lerp(movable.MoveSpeed, movable.MaxMoveSpeed, 20 * Time.deltaTime);
        float step = moveSpeed * 50 * Time.deltaTime;
        
        float currDelta = (movable.Position - movable.CurrentPath.PrevPosition).sqrMagnitude;
        float currSpeed = currDelta / Time.deltaTime;
        movable.CurrentPath.PrevPosition = movable.Position;
        movable.CurrentPath.Speed += (currSpeed - movable.CurrentPath.Speed) * 0.1f;
        Debug.Log(movable.CurrentPath.Speed);

        bool isStopped = movable.CurrentPath.Speed < movable.MoveSpeed/2;
        bool isReached = sqrDistance <= SqrTreshold || sqrDistance <= step*step;
        bool isOvershotClose = sqrDistance <= SqrOvershootRadius && Vector3.Dot(movable.Orientation, toTarget) <= 0;
        
        if (isStopped || isReached ||  isOvershotClose)
        {
            // Дошли до точки на маршруте
            movable.CurrentPath.NextTarget();
        }
        
        // Вращение в направлении точки на маршруте
        RotateTowards(movable, targetPosition.Value);
    }

    public override void StateEnd(ICharacter character)
    {
    }
    
    private void RotateTowards(IMovable target, Vector3 targetPos)
    {
        Vector3 directionToPlayer = targetPos - target.Position;
        directionToPlayer.y = 0;
        
        float forwardDot = Vector3.Dot(target.Orientation, directionToPlayer.normalized);
        float angle = Mathf.Acos(forwardDot) * Mathf.Rad2Deg;
        if (angle > 1)
        {
            float sideDot = Vector3.Dot(target.Right, directionToPlayer.normalized);
            float direction = Mathf.Sign(sideDot);
            
            if (!target.IsRotating || target.RotationDirection != direction)
            {
                target.RotationSpeed = 0;
                target.RotationDirection = direction;
            }
        }
        else
        {
            if (target.IsRotating)
            {
                target.RotationDirection = 0;
            }
        }
    }
}