using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private string Name = "유령이오";
    private int Hp = 100;
    private float Speed = 5f;

    private void Awake()
    {
        Debug.Log($"이름: {Name} 체력: {Hp} 속도: {Speed}");
    }
}
