using System.Collections;
using UnityEngine;
using System.IO;

public class LoadFromBundle : MonoBehaviour
{
    void Start()
    {
        string bundlePath = Path.Combine(Application.streamingAssetsPath, "AssetBundles/mybundle");
        AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);

        GameObject prefab = bundle.LoadAsset<GameObject>("MyCube");
        Instantiate(prefab, Vector3.zero, Quaternion.identity);

        bundle.Unload(false);
    }
}
