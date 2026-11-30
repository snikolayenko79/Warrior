using System.Reflection.Emit;
using UnityEngine;
using Zenject;

public class ActorCharacter : Character, IDialogueActor
{
    public Transform speechBubbleAnchor;
    
    public string ActorId => gameObject.name;
    public string DisplayName => gameObject.name;
    public Vector3 SpeechBubbleAnchor => speechBubbleAnchor != null? speechBubbleAnchor.position : Vector3.zero;

    private IDialogueActorsRegistry _dialogueActorsRegistry;
    
    [Inject]
    public void Construct(IDialogueActorsRegistry registry)
    {
        _dialogueActorsRegistry  = registry;
    }
    
    public override void OnEntityCreate()
    {
        base.OnEntityCreate();
        _dialogueActorsRegistry.Register(this);
    }

    public override void OnEntityDestroy()
    {
        base.OnEntityDestroy();
        _dialogueActorsRegistry.Unregister(this);
    }
    
}