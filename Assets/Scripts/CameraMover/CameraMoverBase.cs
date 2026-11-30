using UnityEngine;

public class CameraMoverBase : MonoBehaviour
{
    [Header("Настройки плавности")]
    [SerializeField, Min(0f)] protected float moveSpeed = 5f;     // Скорость перемещения
    [Header("Позиция камеры относительно игрока")]
    [SerializeField] protected Vector3 offset = new Vector3(0f, 0f, 0f);
    
    protected IMovable Target;
    protected Transform CameraTransform;

    protected void Start()
    {
        
    }

    public void SetTarget(IMovable newTarget)
    {
        // Кэшируем собственный трансформ камеры для исключения нативных вызовов
        CameraTransform = this.transform;
        Target = newTarget;
        
        // if (!Target.IsUnityNull())
        // {
        //     CameraTransform.position = Target.Position + offset;
        // }
    }

    protected void LateUpdate()
    {
        // Быстрая C# проверка на null (работает мгновенно)
        if (Target == null ||  Target.IsDead)
            return;

        float dt = Time.deltaTime;
        float moveLerpFactor = 1f - Mathf.Exp(-moveSpeed * dt);
        
        Vector3 targetWorldPosition = Target.Position + offset;
        CameraTransform.position = Vector3.Lerp(CameraTransform.position, targetWorldPosition, moveLerpFactor);
        
        // Вариант, если Target.Rotation - кватернион.
        // // --- ЛОГИКА ПЕРЕМЕЩЕНИЯ ---
        // // Умножаем кватернион поворота цели на локальный оффсет. 
        // // Это заставляет камеру автоматически залетать за спину персонажу при его разворотах.
        // Vector3 targetWorldPosition = Target.Position + (Target.Rotation * offset);
        //
        // // Плавно интерполируем позицию
        // CameraTransform.position = Vector3.Lerp(CameraTransform.position, targetWorldPosition, moveLerpFactor);
        //
        // // --- ЛОГИКА ПОВОРОТА ---
        // // Плавно интерполируем вращение камеры вслед за вращением персонажа
        // CameraTransform.rotation = Quaternion.Slerp(CameraTransform.rotation, Target.Rotation, rotLerpFactor);
    }
}