using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/Loot/Simple Loot Table")]
public class LootTable : ScriptableObject, ILootTable
{
    public List<GameObject> lootPrefabs;
    
    public IEnumerable<LootDrop> Roll()
    {
        foreach (var lootPrefab in lootPrefabs)
        {
            yield return new LootDrop(lootPrefab, 1);
        }
    }
}