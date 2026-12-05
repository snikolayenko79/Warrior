using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class UIManager : IUIManager, IInitializable, IDisposable
{
    private readonly IUIViewFactory _factory;
    private readonly ISceneLoader _sceneLoader;
    private readonly Dictionary<string, GameObject> _uiConfigs;
    
    private readonly Stack<IUIView> _screenStack = new Stack<IUIView>();
    private IUIView _activeWindow;
    private string _currentSceneName;
    
    private DiContainer _currentSceneContainer;
    private readonly CoroutineRunner _coroutineRunner;
    
    public void SetCurrentSceneContainer(DiContainer sceneContainer)
    {
        _currentSceneContainer = sceneContainer;
    }

    public UIManager(
        IUIViewFactory factory,
        ISceneLoader sceneLoader,
        CoroutineRunner coroutineRunner,
        Dictionary<string, GameObject> uiConfigs)
    {
        _factory = factory;
        _sceneLoader = sceneLoader;
        _coroutineRunner = coroutineRunner;
        _uiConfigs = uiConfigs;
    }

    public void Initialize()
    {
        _sceneLoader.OnSceneLoaded += OnSceneLoaded;

        string startSceneName = _sceneLoader.GetActiveSceneName();
        if (!string.IsNullOrEmpty(startSceneName))
        {
            _coroutineRunner.StartCoroutine(OnSceneLoadedRoutine(startSceneName));
        }
    }

    public void Dispose()
    {
        _sceneLoader.OnSceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(string sceneName)
    {
        _coroutineRunner.StartCoroutine(OnSceneLoadedRoutine(sceneName));
    }
    
    private IEnumerator OnSceneLoadedRoutine(string sceneName)
    {
        // Пропускаем один кадр. За этот кадр новая сцена полностью 
        // активируется, и локальный SceneContext уровня УСПЕЕТ проинициализироваться!
        yield return null;
        
        _currentSceneName = sceneName;
        CheckAndSpawnUI(sceneName);
    }

    private void CheckAndSpawnUI(string sceneName)
    {
        ClearCurrentUI();

        if (_uiConfigs.TryGetValue(sceneName, out GameObject prefab))
        {
            _activeWindow = _factory.CreateView(prefab, null);
            
            // TODO
            if (sceneName.Contains("Menu"))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }

    public IUIView CreateView(GameObject popupPrefab, params object[] args)
    {
        return _factory.CreateView(popupPrefab, null, args);
    }
    
    public IUIView OpenWindow(GameObject popupPrefab, params object[] args)
    {
        // TODO. переделать IsModal и timeScale. Могут динамически меняться в старт окна.
        // Может в окнах менять. Или вообще отказаться.
        
        // TODO. Может быть 2 немодальных окна, они должны залочиться одним модальным.
        // B потом также разлочиться.
        
        if (popupPrefab == null)
        {
            Debug.LogError("[UIManager] Попытка открыть пустой префаб окна!");
            return null;
        }

        if (_activeWindow != null)
        {
            _screenStack.Push(_activeWindow);
        }

        IUIView newView = CreateView(popupPrefab, args);
        
        // TODO. Логика не совсем правильная. Если модальное новое окно, то лочить нужно все нижние.

        if (newView.IsModal)
        {
            if (!_activeWindow.IsUnityNull())
                _activeWindow.SetInteractable(false);
        }

        // Если новое окно требует паузу — останавливаем время
        if (newView.PauseTime)
            Time.timeScale = 0f;

        _activeWindow = newView;
        
        return _activeWindow;
    }

    public void CloseActiveWindow()
    {
        if (_activeWindow == null)
            return;

        // TODO. Если хотя бы одно из оставшихся окон паузит время, нужно паузить.
        // Если закрыли модальное окно, то нужно пересмотреть все окна в том порядке, как открывали.
        // Могло быть 2 немодальных окна, а они залочились одним модальным.
        
        // Запоминаем, было ли закрывающееся окно модальным, чтобы знать, разблокировать ли нижнее
        bool closedWasModal = _activeWindow.IsModal;

        // Уничтожаем текущий попап
        _activeWindow.Destroy();
        _activeWindow = null;

        // Если в истории (стеке) что-то есть — достаем предыдущее окно
        if (_screenStack.Count > 0)
        {
            _activeWindow = _screenStack.Pop();
        
            // Возвращаем интерактивность нижнему окну, только если закрытое окно его блокировало
            if (closedWasModal)
                _activeWindow.SetInteractable(true);
        }

        
        // Если на экране осталось окно, и оно ТРЕБУЕТ паузу
        if (_activeWindow != null && _activeWindow.PauseTime)
        {
            Time.timeScale = 0f;
        }
        else
        {
            // Если окон на экране больше нет (вернулись к чистому HUD игры) 
            // или оставшееся окно НЕ требует паузы — пускаем время (1f)
            Time.timeScale = 1f;
        }
    }

    public void ClearCurrentUI()
    {
        // Проверяем, существует ли физически активное окно и является ли оно MonoBehaviour
        if (_activeWindow != null)
        {
            // Если это компонент Unity и он уже уничтожен движком при смене сцены
            if (!_activeWindow.IsUnityNull())
                _activeWindow.Destroy();
            
            _activeWindow = null;
        }

        while (_screenStack.Count > 0)
        {
            var screen = _screenStack.Pop();
            if (!screen.IsUnityNull())
                screen.Destroy();
        }

        _activeWindow = null;
        Time.timeScale = 1f; // 
    }
}