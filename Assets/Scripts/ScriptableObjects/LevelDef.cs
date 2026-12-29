using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDef", menuName = "Scriptable Objects/LevelDef")]
public class LevelDef : ScriptableObject
{
    public GameMode mode;
    public int[] availableIds;
    public string levelName;
    public int backgroundId;   
}
