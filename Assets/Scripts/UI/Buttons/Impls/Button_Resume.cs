using UnityEngine;
using Zenject;

public class Button_Resume : MonoBehaviour, IButton
{
    private IUIManager _uiManager;

    [Inject]
    public void Construct(IUIManager uiManager)
    {
        _uiManager = uiManager;
    }

    public void OnClick()
    {
        _uiManager.CloseActiveWindow();
    }
}