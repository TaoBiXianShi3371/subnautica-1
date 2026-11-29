using System.Collections;
using UnityEngine;

namespace FCS_AlterraHub.Helpers
{
    /// <summary>
    /// A ping restored from save data keeps the PingType value it was stored with.
    /// When that id no longer matches a registered type (or the label came from an
    /// older build) the HUD shows an anonymous coloured square instead of the icon
    /// and name. Re-apply both a few times after loading to heal it.
    /// </summary>
    internal class FcsBeaconLabel : MonoBehaviour
    {
        private PingInstance _ping;
        private PingType _type;
        private string _label;

        public void Configure(PingInstance ping, PingType type, string label)
        {
            _ping = ping;
            _type = type;
            _label = label;
            Apply();
        }

        private void Start()
        {
            Apply();
            StartCoroutine(ApplyLater());
        }

        private void OnEnable()
        {
            Apply();
        }

        private IEnumerator ApplyLater()
        {
            yield return new WaitForSeconds(2f);
            Apply();

            yield return new WaitForSeconds(5f);
            Apply();
        }

        private void Apply()
        {
            if (_ping == null) return;

            // Only touch a valid type: PingType.None means registration failed and
            // assigning it would remove the icon entirely. SetType also refreshes
            // the HUD icon, which a direct field write never does.
            if (_type != PingType.None && _ping.pingType != _type)
            {
                _ping.SetType(_type);
            }

            if (!string.IsNullOrEmpty(_label))
            {
                _ping.SetLabel(_label);
            }
        }
    }
}
