using DeepEngineMod.BO.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace DeepEngineMod.BO.Patch.DeepEngine;

public class DeepEngineAnim : MonoBehaviour
{
    public bool IsEnabled;

    public Button btnActivate;

    public GameObject engine;

    private Animation anim;

    public void Start()
    {
        IsEnabled = false;
        engine = GameObjectFinder.FindByName(gameObject, "Engine");
        if (engine != null)
        {
            anim = engine.GetComponent<Animation>();
            if (anim != null)
            {
                AssetBundle bundle = Helper.Bundle;
                AnimationClip clip = bundle != null ? bundle.LoadAsset<AnimationClip>("Drilling") : null;
                if (clip != null)
                {
                    anim.AddClip(clip, "Drilling");
                }
            }
        }

        GameObject buttonObject = GameObjectFinder.FindByName(gameObject, "btnActivate");
        btnActivate = buttonObject != null ? buttonObject.GetComponent<Button>() : null;
        if (btnActivate != null)
        {
            btnActivate.onClick.AddListener(StartNStop);
        }

        StartNStop();
    }

    public void StartNStop()
    {
        IsEnabled = !IsEnabled;
        if (anim == null)
        {
            return;
        }
        if (IsEnabled)
        {
            anim.Play("Drilling");
        }
        else
        {
            anim.Stop();
        }
    }
}
