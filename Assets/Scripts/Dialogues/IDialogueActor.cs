using UnityEngine;

public interface IDialogueActor
{
    void OnEntityCreate();
    void OnEntityDestroy();
    
    string ActorId { get; }
    string DisplayName { get; }
    Vector3 SpeechBubbleAnchor { get; }
}