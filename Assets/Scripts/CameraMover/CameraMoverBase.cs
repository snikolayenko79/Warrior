using UnityEngine;

public class CameraMoverBase : MonoBehaviour
{
    // [Header("Настройки плавности")]
    // [SerializeField, Min(0f)] protected float moveSpeed = 5f;     // Скорость перемещения
    [Header("Позиция камеры относительно игрока")]
    [SerializeField] protected Vector3 offset = new Vector3(0f, 0f, 0f);
    
    private IMovable _target;
    private Transform _targetTransform;
    private Transform _cameraTransform;
    private Quaternion _initialRotation;
    private Transform _initialParent;
    
    // [Header("Настройки задержки")]
    // [Tooltip("Время сглаживания (0 = жёсткая привязка, 0.1 - 0.2 = лёгкая инерция)")]
    // [SerializeField] private float _smoothTime = 0.12f;
    //
    // [Tooltip("Максимальное отставание камеры от игрока в метрах")]
    // [SerializeField] private float _maxLagDistance = 1.5f;
    //
    // [Tooltip("Сила отставания от скорости игрока")]
    // [SerializeField] private float _velocityInfluence = 0.15f;
    //
    // private Vector3 _currentWorldOffset;
    // private Vector3 _offsetVelocity;
    // private Vector3 _lastParentPos;
    

    protected void Awake()
    {
        // Кэшируем собственный трансформ камеры для исключения нативных вызовов
        _cameraTransform = transform;
        _initialParent = _cameraTransform.parent;
    }

    public void SetTarget(IMovable newTarget)
    {
        _target = newTarget;
        if (_target == null)
        {
            _cameraTransform.SetParent(_initialParent, true);
            _targetTransform = null;
        }
        else
        {
            if (_target is Player player)
            {
                _targetTransform = player.transform;
                _cameraTransform.position = player.Position + offset;
                _cameraTransform.SetParent(player.transform, true);
                // _currentWorldOffset = offset;
                // _lastParentPos = TargetTransform.position;
                _initialRotation = _cameraTransform.rotation;
            }
        }
    }

    protected void LateUpdate()
    {
        if (_targetTransform)
        {
            // 4. Переводим в localPosition с компенсацией поворота и фиксируем угол камеры
            _cameraTransform.localPosition = Quaternion.Inverse(_targetTransform.rotation) * offset;
            _cameraTransform.rotation = _initialRotation;
        }

        // // 1. Вычисляем текущую скорость игрока за кадр
        // Vector3 parentVelocity = (TargetTransform.position - _lastParentPos) / Time.deltaTime;
        // _lastParentPos = TargetTransform.position;
        //
        // // 2. Считаем целевое смещение с лёгким отставанием против хода движения
        // Vector3 lag = Vector3.ClampMagnitude(parentVelocity * _velocityInfluence, _maxLagDistance);
        // Vector3 targetWorldOffset = offset - lag;
        //
        // // 3. Плавно подтягиваем текущее смещение к целевому
        // _currentWorldOffset = Vector3.SmoothDamp(_currentWorldOffset, targetWorldOffset, ref _offsetVelocity, _smoothTime);
        //
        // // 4. Переводим в localPosition с компенсацией поворота и фиксируем угол камеры
        // CameraTransform.localPosition = Quaternion.Inverse(TargetTransform.rotation) * _currentWorldOffset;
        // CameraTransform.rotation = _initialRotation;
    }

    // protected void LateUpdate()
    // {
    //     // Быстрая C# проверка на null (работает мгновенно)
    //     if (Target == null ||  Target.IsDead)
    //         return;
    //
    //     float dt = Time.deltaTime;
    //     float moveLerpFactor = 1f - Mathf.Exp(-moveSpeed * dt);
    //     
    //     Vector3 targetWorldPosition = Target.Position + offset;
    //     CameraTransform.position = Vector3.Lerp(CameraTransform.position, targetWorldPosition, moveLerpFactor);
    //     
    //     // Вариант, если Target.Rotation - кватернион.
    //     // // --- ЛОГИКА ПЕРЕМЕЩЕНИЯ ---
    //     // // Умножаем кватернион поворота цели на локальный оффсет. 
    //     // // Это заставляет камеру автоматически залетать за спину персонажу при его разворотах.
    //     // Vector3 targetWorldPosition = Target.Position + (Target.Rotation * offset);
    //     //
    //     // // Плавно интерполируем позицию
    //     // CameraTransform.position = Vector3.Lerp(CameraTransform.position, targetWorldPosition, moveLerpFactor);
    //     //
    //     // // --- ЛОГИКА ПОВОРОТА ---
    //     // // Плавно интерполируем вращение камеры вслед за вращением персонажа
    //     // CameraTransform.rotation = Quaternion.Slerp(CameraTransform.rotation, Target.Rotation, rotLerpFactor);
    // }
}