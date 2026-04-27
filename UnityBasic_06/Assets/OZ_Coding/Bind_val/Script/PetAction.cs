using UnityEngine;

public class PetAction : MonoBehaviour
{
    public Transform player;

    private void Update()
    {
        transform.LookAt(player);
    }
}
