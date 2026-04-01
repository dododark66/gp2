using UnityEngine;

public class LevelManagerAPI : MonoBehaviour
{
    public void SpawnNextLevel()
    {
        LevelManager.Instance.SpawnNextLevel();
    }

    public void DespawnOldestLevel()
    {
        LevelManager.Instance.DespawnOldestLevel();
    }
}