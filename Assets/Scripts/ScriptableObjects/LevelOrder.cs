using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelOrder", menuName = "Scriptable Objects/LevelOrder")]
public class LevelOrder : ScriptableObject
{
    [ReorderableList] public List<LevelDef> levels;
}
