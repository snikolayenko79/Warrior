using UnityEngine;
using System;
using System.Threading.Tasks;
using Zenject;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] private GameObject loadingPrefab;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private ISceneLoader _sceneLoader;
    private UIManager _uiManager;

    private IUIView _loadingView;
    
    [Inject]
    public void Construct(ISceneLoader sceneLoader,  UIManager uiManager)
    {
        _sceneLoader = sceneLoader;
        _uiManager = uiManager;
    }
    
    private void Awake()
    {
        BeforeInitialize();
        _ = InitializeAsync(
            AfterInitialize);
    }

    private async Task InitializeAsync(Action onComplete)
    {
        try
        {
            await Profile.InitializeAsync();
            await Task.Delay(1000);
            onComplete?.Invoke();
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
    }

    private void BeforeInitialize()
    {
        CreateLoadingView();
        InitRender();
    }
    
    private void AfterInitialize()
    {
        DestroyLoadingView();
        _sceneLoader.LoadScene(mainMenuSceneName);
    }

    private void CreateLoadingView()
    {
        _loadingView = _uiManager.CreateView(loadingPrefab);
    }
    
    private void DestroyLoadingView()
    {
        if (!_loadingView.IsUnityNull())
            _loadingView.Destroy();
    }

    private void InitRender()
    {
#if UNITY_ANDROID || UNITY_IOS
    // Для мобильных устройств: жёстко ставим плавные 60 FPS
    QualitySettings.vSyncCount = 0;
    Application.targetFrameRate = 60;
#else
        // Для ПК (редактор и билд): включаем плавную синхронизацию с монитором
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;
#endif
    }
}