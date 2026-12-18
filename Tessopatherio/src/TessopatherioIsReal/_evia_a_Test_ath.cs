using Story;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

public class _evia_a_Test_ath : MonoBehaviour
{
    private Creature creatureTest;

    private bool hasTriggeredTest = false;

    private bool isTest = true;

    private void Awake()
    {
        if (gameObject.GetComponent<TessopatherioRandomBehavior>() == null)
        {
            isTest = false;
            if (gameObject.GetComponent<TessopatherioVoidBehavior>() != null)
            {
                return;
            }
            Renderer[] allComponentsInChildren = gameObject.GetAllComponentsInChildren<Renderer>();
            foreach (Renderer val in allComponentsInChildren)
            {
                Material[] materials = val.materials;
                foreach (Material val2 in materials)
                {
                    val2.SetTexture("_MainTex", (Texture)Plugin.AssetBundle.LoadAsset<Texture2D>("\u25a0\u2599\u259c\u259b\u259f\u25a0"));
                    val2.SetTexture("_Illum", (Texture)Plugin.AssetBundle.LoadAsset<Texture2D>("\u25a0"));
                }
            }
        }
        creatureTest = gameObject.GetComponent<Creature>();
    }

    private void Update()
    {
        if (!hasTriggeredTest && isTest && creatureTest != null && creatureTest.liveMixin != null && !creatureTest.liveMixin.IsAlive())
        {
            hasTriggeredTest = true;
            TriggerMessage();
        }
    }

    private void TriggerMessage()
    {
        if (StoryGoalManager.main != null && !StoryGoalManager.main.completedGoals.Contains("myMessage"))
        {
            Plugin.tessoDeath.Trigger();
            ErrorMessage.AddMessage(Localization.Translate("A special message awaits you at your local radio!"));
            Plugin.logger.LogWarning("It's not what you think.");
        }
    }
}
