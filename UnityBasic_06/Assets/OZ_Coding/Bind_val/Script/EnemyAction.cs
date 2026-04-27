using UnityEngine;

public class EnemyAction : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        if (player != null) 
        {
            transform.LookAt(player);
        }

    }
}