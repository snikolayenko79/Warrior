using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class Button_Input : MonoBehaviour, IButton, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private string hardwareActionName = "";
    [SerializeField] private float contextVal = 1f;
    private IInputEventSource _inputSource;

    [Inject]
    public void Construct(IInputEventSource inputSource)
    {
        _inputSource = inputSource;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _inputSource.ActionTriggered(hardwareActionName, new InputContext(contextVal));
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _inputSource.ActionTriggered(hardwareActionName, new InputContext(0f));
    }
    
    public void OnClick() {}
}