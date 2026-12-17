using UnityEngine;

public interface ISpellEntity
{
    Vector3 Position { get; }
    float Radius { get; }
    float SqrRadius { get; }
}