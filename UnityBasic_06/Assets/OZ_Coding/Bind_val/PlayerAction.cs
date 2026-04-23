using Unity.VisualScripting;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    bool isStartMove = false;
    int moveSpeed = 3;
    Vector3 moveDirection;


    private void Update()
    {
        if (isStartMove == false)
        {
            moveDirection = Vector3.zero;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            isStartMove = true;
            moveDirection = Vector3.forward;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            isStartMove = true;
            moveDirection = Vector3.left;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            isStartMove = true;
            moveDirection = Vector3.back;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            isStartMove = true;
            moveDirection = Vector3.right;
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            this.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, -45f, 0));
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            this.gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 45f, 0));
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            var rigidbody = this.gameObject.GetComponent<Rigidbody>();
            if (rigidbody != null)
            {
                rigidbody.AddForce(Vector3.up * 5, ForceMode.VelocityChange);
            }
        }

        this.gameObject.transform.Translate((moveDirection * Time.deltaTime) * moveSpeed);
    }
}
