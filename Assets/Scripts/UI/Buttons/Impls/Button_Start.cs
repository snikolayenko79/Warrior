using UnityEngine;
using Zenject;

public class Button_Start : MonoBehaviour, IButton
{
    private ISceneLoader _sceneLoader;

    [Inject]
    public void Construct(ISceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    public void OnClick()
    {
        _ = Profile.ResetPlayerAsync(() =>
            _sceneLoader.LoadScene("World1"));
    }
}