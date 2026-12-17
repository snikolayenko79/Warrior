using UnityEngine;
using System.Collections.Generic;

public interface IGameManager
{
    ICharacter CreateCharacter(string name, GameObject prefab, Vector3 position, Quaternion rotation, SideType side);
    IReadOnlyList<ICharacter> GetCharactersBySide(SideType side);
    IReadOnlyList<ICharacter> GetAllCharacters();
    
    ICharacter PlayerCharacter { get; }
    event System.Action<ICharacter> OnPlayerCreated;

    void SetGameplayLocked(bool bLock);
    bool IsGameplayLocked();
}