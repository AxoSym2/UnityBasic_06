using UnityEngine;

public class BridgeData
{
    public string name;
    public int unBreaking;

    public BridgeData(string name, int unBreaking)
    {
        this.name = name;
        this.unBreaking = unBreaking;
    }
    public void ShowBridgeInfo()
    {
        UnityEngine.Debug.Log($"이름: {name}");
        UnityEngine.Debug.Log($"내구도: {unBreaking}");
    }
}
