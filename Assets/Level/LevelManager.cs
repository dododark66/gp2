
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    [ SerializeField, AssetsOnly ]
    List<GameObject> m_levelPrefabs = new();

    
}