using UnityEngine;
using Zenject;

public class Button_Continue : MonoBehaviour, IButton
{
    private ISceneLoader _sceneLoader;

    [Inject]
    public void Construct(ISceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    public void OnClick()
    {
        _sceneLoader.LoadScene(Profile.GetVar<string>("LastLocationName", "World1"));
    }
}