using UnityEngine;

namespace ArmorSuit.Mono;

public class SuitColors : MonoBehaviour
{
	public Renderer[] renderers;

	private Color _lastAppliedColor = Color.black;

	private Color _currentColor = Color.black;

	private Gradient _gradient;

	private float _timeColorLastChanged;

	private float _transitionDuration = 0.5f;

	private void Update()
	{
		if (_timeColorLastChanged > 0f)
		{
			_currentColor = _gradient.Evaluate(Mathf.Clamp01((Time.time - _timeColorLastChanged) / _transitionDuration));
		}

		if (_currentColor.Equals(_lastAppliedColor))
		{
			return;
		}

		Renderer[] array = renderers;
		for (int i = 0; i < array.Length; i++)
		{
			Material[] materials = array[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				materials[j].color = _currentColor;
			}
		}

		_lastAppliedColor = _currentColor;
	}

	public void SetColor(Color newColor)
	{
		_timeColorLastChanged = Time.time;
		Gradient gradient = new Gradient();
		gradient.colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(_currentColor, 0f),
			new GradientColorKey(newColor, 1f)
		};
		_gradient = gradient;
	}
}
