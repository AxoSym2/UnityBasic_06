using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject Prefab_Player;

    private void Update()
    {
        SpawnPrefab();
    }
    public void SpawnPrefab()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(Prefab_Player);
        }
    }
}
