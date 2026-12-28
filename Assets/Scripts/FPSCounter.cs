using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    private float _deltaTime;
    private GUIStyle _style;

    private void Awake()
    {
        // Гарантированно снимаем все программные ограничения FPS для теста
        //QualitySettings.vSyncCount = 0;
        //Application.targetFrameRate = -1;

        _style = new GUIStyle
        {
            fontSize = 16,
            fontStyle = FontStyle.Bold
        };
        _style.normal.textColor = Color.green;
    }

    private void Update()
    {
        // Сглаженное время кадра за последние ~0.1 сек
        _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
    }

    private void OnGUI()
    {
        float msec = _deltaTime * 1000.0f;
        float fps = 1.0f / _deltaTime;
        GUI.Label(new Rect(1000, 20, 400, 50), $"{fps:F0} FPS ({msec:F1} ms)", _style);
    }
}