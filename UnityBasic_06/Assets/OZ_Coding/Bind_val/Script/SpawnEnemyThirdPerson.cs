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

    private void OnClickSpawnEnemy()
    {

    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            var gObj = Instantiate(Prefab_Sample);
            gObj.transform.position = SpawnPosition_A.transform.position;
            gObj.transform.SetParent(this.gameObject.transform);
        }
    }
}
