using UnityEngine;

public class LevelManagerAPI : MonoBehaviour
{
    public static void SpawnNextLevel()
    {
        LevelManager.Instance.SpawnNextLevel();
    }

    public static void DespawnOldestLevel()
    {
        LevelManager.Instance.DespawnOldestLevel();
    }
}