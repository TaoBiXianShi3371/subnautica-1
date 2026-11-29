using UnityEngine;

namespace FCS_EnergySolutions.Mods.PowerStorage.Mono
{
    /// <summary>
    /// The shipped PowerStorage prefab has no information screen - only a
    /// BarFill image that is invisible at 0% charge, which reads as a dead
    /// black panel. This adds a small charge readout in front of the bar, always
    /// billboarded towards the player camera so the text can never appear
    /// mirrored regardless of the anchor's orientation.
    /// </summary>
    internal class PowerStorageDisplay : MonoBehaviour
    {
        private static Font _font;
        private static bool _fontTried;

        private PowerStorageController _mono;
        private TextMesh _text;
        private float _timer;

        internal void Initialize(PowerStorageController mono, Transform anchor)
        {
            _mono = mono;
            Font font = GetFont();
            if (font == null || anchor == null) return;

            var host = new GameObject("FCS_PowerStorageDisplay");
            host.transform.SetParent(transform, false);
            host.transform.position = anchor.position + anchor.up * 0.02f;

            _text = host.AddComponent<TextMesh>();
            _text.font = font;
            _text.fontSize = 64;
            _text.characterSize = 0.06f;
            _text.anchor = TextAnchor.MiddleCenter;
            _text.alignment = TextAlignment.Center;
            _text.color = new Color(0.35f, 1f, 1f, 1f);

            var renderer = host.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sharedMaterial = font.material;

            FaceCamera();
        }

        private void LateUpdate()
        {
            if (_text == null) return;

            FaceCamera();

            _timer -= Time.deltaTime;
            if (_timer > 0f) return;
            _timer = 0.5f;

            if (_mono == null || _mono.PowerSource == null) return;
            float max = Mathf.Max(1f, _mono.PowerSource.maxPower);
            float percent = Mathf.Clamp01(_mono.PowerSource.power / max);
            _text.text = string.Format("{0:P0}", percent);
        }

        private void FaceCamera()
        {
            Camera cam = Camera.main;
            if (cam == null || _text == null) return;
            // TextMesh draws its front face towards +Z, so point +Z away from the
            // camera; the result reads correctly from the player's point of view.
            _text.transform.rotation = Quaternion.LookRotation(
                _text.transform.position - cam.transform.position, Vector3.up);
        }

        private static Font GetFont()
        {
            if (_fontTried) return _font;
            _fontTried = true;
            try
            {
                _font = Font.CreateDynamicFontFromOSFont(
                    new[] { "Microsoft YaHei", "SimHei", "Arial" }, 64);
            }
            catch
            {
                _font = null;
            }
            return _font;
        }
    }
}
