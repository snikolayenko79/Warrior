using UnityEngine;

public class SpellEntity : ISpellEntity
{
    private Vector3 _position;
    private float _radius;
    private float _sqrRadius;
    
    public Vector3 Position => _position;
    public float Radius => _radius;
    public float SqrRadius => _sqrRadius;

    public SpellEntity(Vector3 pos, float radius)
    {
        _position = pos;
        _radius = radius;
        _sqrRadius = radius * radius;
    }
}