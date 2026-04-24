using UnityEngine;
using System.Collections.Generic;

public class SpawnEnemyThirdPerson : MonoBehaviour
{
    public GameObject Prefab_Sample;

    public Transform SpawnPosition_A;
    public Transform SpawnPosition_B;
    public Transform SpawnPosition_C;
    public Transform SpawnPosition_D;
    public Transform SpawnPosition_E;
    
    private List<GameObject> _gEnemyObjList = new List<GameObject>();
    private Transform[] spawnPoints;

    public void OnClickSpawnEnemy()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform spawnPos = spawnPoints[randomIndex];

        GameObject gObj = Instantiate(Prefab_Sample);
        gObj.transform.position = spawnPos.position;
        gObj.transform.SetParent(this.transform);

        _gEnemyObjList.Add(gObj);
    }

    private void Start()
    {
        spawnPoints = new Transform[]
        {
            SpawnPosition_A,
            SpawnPosition_B,
            SpawnPosition_C,
            SpawnPosition_D,
            SpawnPosition_E
        };
    }
}
