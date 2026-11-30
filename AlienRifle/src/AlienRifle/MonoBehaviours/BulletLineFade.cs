using UnityEngine;

namespace AlienRifle.MonoBehaviours;

public class BulletLineFade : MonoBehaviour
{
    public LineRenderer line;
    public float lineWidth = 0.1f;
    public float timeToFade = 1f;
    public float vibrateInterval = 1f / 30f;
    public float nextVibrate;
    public float vibrateSize = 0.1f;
    public bool vibrate;

    private float fadeProgress;

    public void Awake()
    {
        line = GetComponent<LineRenderer>();
        nextVibrate = Time.time + vibrateInterval;
    }

    public void Update()
    {
        fadeProgress += Time.deltaTime;
        if (nextVibrate < Time.time)
        {
            vibrate = !vibrate;
            nextVibrate = Time.time + vibrateInterval;
        }

        if (line != null)
        {
            line.widthMultiplier = Mathf.Lerp(lineWidth + (vibrate ? vibrateSize : 0f), 0f, fadeProgress / timeToFade);
        }

        if (fadeProgress >= timeToFade)
        {
            Object.Destroy(gameObject);
        }
    }
}
