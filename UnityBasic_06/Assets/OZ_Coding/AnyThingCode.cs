using UnityEngine;

public class AnyThingCode : MonoBehaviour
{
    BridgeData bridgeData = new BridgeData("사장교", 100);

    private void Awake()
    {
        //Debug.Log($"{this.gameObject.name}저는 Awake입니다.");
        bridgeData.ShowBridgeInfo();
    }

    //private void OnEnable()
    //{
    //    Debug.Log($"{this.gameObject.name}저는 OnEnalbe입니다.");
    //}

    //private void Start()
    //{
    //    Debug.Log($"{this.gameObject.name}저는 Start입니다.");
    //}

    //private void FixedUpdate()
    //{
    //    Debug.Log($"{this.gameObject.name}저는 FixedUpdate입니다.");
    //}

    //private void Update()
    //{
    //    Debug.Log($"{this.gameObject.name}저는 Update입니다.");
    //}

    //private void LateUpdate()
    //{
    //    Debug.Log($"{this.gameObject.name} 저는 LateUpdate입니다.");
    //}

    //private void OnDisable()
    //{
    //    Debug.Log($"{this.gameObject.name} 저는 OnDisable입니다.");
    //}

    //private void OnDestroy()
    //{
    //    Debug.Log($"{this.gameObject.name} 저는 OnDestroy입니다..");
    //}
}
