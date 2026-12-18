using TMPro;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.UserInterface;

public class AboutCanvas : MonoBehaviour
{
	[SerializeField]
	private GameObject aboutPanel;

	[SerializeField]
	private TMP_Text versionText;

	[SerializeField]
	private float delayBeforeInput = 0.5f;

	[SerializeField]
	private float distanceFromCamera = 1f;

	private AudioSource _audioSource;

	private bool _visible;

	private float _counter;

	private void Awake()
	{
		_audioSource = ((Component)this).GetComponent<AudioSource>();
		_counter = 0f;
		versionText.text = "v2.13.0";
		Hide();
	}

	internal void Show()
	{
		aboutPanel.SetActive(true);
		_audioSource.Play();
		_visible = true;
	}

	private void Hide()
	{
		aboutPanel.SetActive(false);
		_visible = false;
	}

	private void Update()
	{
		if (_visible)
		{
			if (_counter < delayBeforeInput)
			{
				_counter += Time.unscaledDeltaTime;
			}
			else if (Input.anyKeyDown)
			{
				Hide();
			}
		}
	}
}
