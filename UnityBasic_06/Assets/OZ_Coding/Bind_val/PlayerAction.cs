using Unity.VisualScripting;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    public GameObject PlayerObject;
    public Rigidbody PlayerRigidBody;

    float moveSpeed = 6.5f;
    float ratateSpeed = 150f;
    float zumpSpeed = 4f;
    Vector3 moveDirection;


    private void Update()
    {
        moveDirection = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.A))
        {
            moveDirection += Vector3.left;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveDirection += Vector3.back;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveDirection += Vector3.right;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            this.gameObject.transform.Rotate(Vector3.up * -ratateSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.E))
        {
            this.gameObject.transform.Rotate(Vector3.up * ratateSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        { 
            PlayerRigidBody.linearVelocity = Vector3.zero;

            var rigidbody = this.gameObject.GetComponent<Rigidbody>();
            if (rigidbody != null)
            {
                rigidbody.AddForce(Vector3.up * zumpSpeed, ForceMode.VelocityChange);
            }
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            RaycastHit hit;

            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 15f))
            {
                if (hit.collider.CompareTag("enemy"))
                {
                    Destroy(hit.collider.gameObject);
                }
            }
        }

        this.gameObject.transform.Translate((moveDirection * Time.deltaTime) * moveSpeed);
    }
}
