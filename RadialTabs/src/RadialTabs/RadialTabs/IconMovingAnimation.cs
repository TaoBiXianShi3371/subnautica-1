using Common.Animation;
using UnityEngine;
using UnityEngine.UI;

namespace RadialTabs;

internal sealed class IconMovingAnimation : ObjectAnimation<uGUI_ItemIcon>
{
	private readonly float _speed;

	private readonly float _fadeDistance;

	private Vector2 _targetPosition;

	public IconMovingAnimation(float speed, float fadeDistance, Vector2 targetPosition)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		_speed = speed;
		_targetPosition = targetPosition;
		_fadeDistance = fadeDistance;
	}

	protected override void OnStart(uGUI_ItemIcon actor)
	{
		if (actor != null)
		{
			actor.SetAlpha(0f, 0f, 0f);
			((Behaviour)actor).enabled = false;
		}
	}

	protected override bool OnUpdate(uGUI_ItemIcon actor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (actor == null)
		{
			return false;
		}
		Vector2 anchoredPosition = ((Graphic)actor).rectTransform.anchoredPosition;
		anchoredPosition = Vector2.MoveTowards(anchoredPosition, _targetPosition, _speed * Time.deltaTime);
		((Graphic)actor).rectTransform.anchoredPosition = anchoredPosition;
		Vector2 val = anchoredPosition - _targetPosition;
		float magnitude = val.magnitude;
		float num = Mathf.Max(1f - magnitude / _fadeDistance, 0f);
		num = Mathf.Pow(num, Settings.AnimationFadePower.Value);
		actor.SetAlpha(num, num, num);
		if (magnitude < 0.001f)
		{
			((Behaviour)actor).enabled = true;
			return false;
		}
		return true;
	}

	protected override void OnStop(uGUI_ItemIcon actor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (actor != null)
		{
			((Graphic)actor).rectTransform.anchoredPosition = _targetPosition;
			actor.SetAlpha(1f, 1f, 1f);
			((Behaviour)actor).enabled = true;
		}
	}
}
