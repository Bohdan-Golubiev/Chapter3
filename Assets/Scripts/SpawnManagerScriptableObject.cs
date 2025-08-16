using UnityEngine;

[CreateAssetMenu(fileName = "MyData", menuName = "ScriptableObjects/SpawnManagerScriptableObject", order = 1)]
public class SpawnManagerScriptableObject : ScriptableObject
{
    public string PrefabName;

    public Vector3[] SpawnPoints;
}