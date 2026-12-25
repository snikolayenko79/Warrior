using UnityEngine;

[CreateAssetMenu(fileName = "New Armor", menuName = "Equipment/Armor")]
public class Armor : ScriptableObject, IArmor
{
    public string armorName;
    public float armorDefense;
    
    public string Name => armorName;
    public float Defense => armorDefense;
}