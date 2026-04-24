using UnityEngine;

public class EnemyAction : MonoBehaviour
{
    public Transform player;

    private void Update()
    {
        transform.LookAt(player);
    }
}
