using UnityEngine;

namespace DeepEngineMod.BO.Helpers;

public class GameObjectFinder
{
    public static GameObject FindByName(GameObject go, string name)
    {
        Transform[] transforms = go.GetComponentsInChildren<Transform>(true);
        foreach (Transform transform in transforms)
        {
            if (transform.gameObject.name == name)
            {
                return transform.gameObject;
            }
        }
        return null;
    }
}
