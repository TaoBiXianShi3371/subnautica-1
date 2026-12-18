using UnityEngine;

namespace IceDragon.MonoBehaviours.FreezeEffect;

public class IceCubeFreezeAnimator : MonoBehaviour
{
	public float animSpeed = 1f;

	private const float expandTimeLength = 0.75f;

	private const float sitTimeLength = 6f;

	private const float thawTimeLength = 5f;

	private const float fadeStartTime = 3.5f;

	private static readonly float fadeTotalTime = GetTotalAnimationTime() - 3.5f;

	public float targetScale;

	private float animTime;

	private Renderer render;

	public void Start()
	{
		render = ((Component)this).GetComponentInChildren<Renderer>();
	}

	public void Update()
	{
		animTime += Time.deltaTime * animSpeed;
		UpdateScale();
		UpdateFade();
	}

	public void UpdateScale()
	{
		float num;
		if (animTime <= 0.75f)
		{
			num = Mathf.Lerp(0f, 1f, animTime / 0.75f);
		}
		else if (animTime <= 6.75f)
		{
			num = 1f;
		}
		else if (animTime >= 6.75f)
		{
			float num2 = animTime - 6.75f;
			num = Mathf.Lerp(1f, 0f, num2 / 5f);
		}
		else
		{
			num = 0f;
		}
		((Component)this).transform.localScale = Vector3.one * (targetScale * num);
	}

	public void UpdateFade()
	{
		float num = 0.001f;
		if (animTime >= 3.5f)
		{
			float num2 = animTime - 3.5f;
			num = Mathf.Lerp(0.001f, 0.999f, num2 / fadeTotalTime);
		}
		EditorModifications.SetFadeAmount(render, num);
	}

	public static float GetTotalAnimationTime()
	{
		return 11.75f;
	}
}
