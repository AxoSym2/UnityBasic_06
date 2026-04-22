using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject Prefab_Player;
    public Transform Root_Player;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnPrefab();
        }
        
    }
    public void SpawnPrefab()
    {
        var gObj = Instantiate(Prefab_Player);
        gObj.name = "IAM Ghost";
        gObj.transform.parent = Root_Player;
    }
}
