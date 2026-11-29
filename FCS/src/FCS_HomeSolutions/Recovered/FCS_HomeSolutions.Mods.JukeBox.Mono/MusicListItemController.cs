using FCS_AlterraHub.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_HomeSolutions.Mods.JukeBox.Mono;

internal class MusicListItemController : MonoBehaviour
{
	private BaseJukeBox _baseJukeBox;

	private Image _playingIcon;

	private TrackData _data;

	internal void Set(TrackData data, BaseJukeBox baseJuke, JukeBoxController controller)
	{
		_baseJukeBox = baseJuke;
		_data = data;
		GetComponentInChildren<Text>().text = data.Path;
		_playingIcon = GameObjectHelpers.FindGameObject(base.gameObject, "NowPlayingIcon", (SearchOption)0)?.GetComponent<Image>();
		GetComponentInChildren<Button>().onClick.AddListener(delegate
		{
			FcsLegacy.Invoke(baseJuke, "PlayTrack", data);
		});
		InvokeRepeating("CheckIsPlaying", 0.3f, 0.3f);
	}

	private void CheckIsPlaying()
	{
		bool active = _baseJukeBox?.CurrentTrack.AudioClip != null && _baseJukeBox.CurrentTrack.AudioClip == _data.AudioClip;
		_playingIcon?.gameObject?.SetActive(active);
	}
}
