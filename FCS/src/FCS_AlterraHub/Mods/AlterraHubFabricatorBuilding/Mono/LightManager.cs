using UnityEngine;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono
{
    /// <summary>
    /// The original implementation set Light.enabled straight from
    /// PlayerDistanceTracker.playerNearby (a single 25 m boolean sampled every
    /// 0.4 s). Every station light therefore switched at exactly the same frame,
    /// and a player moving near the boundary made the whole base strobe.
    /// We fade each light with hysteresis and a small per-light phase offset.
    /// </summary>
    internal class LightManager : MonoBehaviour
    {
        public PlayerDistanceTracker DistanceTracker { get; set; }
        public Light Light { get; set; }

        private float _target;
        private float _current;
        private float _maxIntensity;
        private readonly float _onDistance = 27f;
        private readonly float _offDistance = 32f;
        private float _nextCheck;

        private void Awake()
        {
            if (Light == null) Light = GetComponent<Light>();
            if (Light != null)
            {
                _maxIntensity = Mathf.Min(Light.intensity, FcsVisualTuning.MaxLightIntensity);
                if (_maxIntensity < 0.05f) _maxIntensity = FcsVisualTuning.MaxLightIntensity;
                FcsVisualTuning.ClampLights(gameObject);
                Light.intensity = _maxIntensity;
                Light.enabled = true;
                _current = 0f;
                Light.intensity = 0f;
            }
        }

        private void Update()
        {
            if (Light == null) return;

            if (FcsVisualTuning.StationLightsAlwaysOn)
            {
                _target = 1f;
            }
            else if (Time.time >= _nextCheck && Player.main != null)
            {
                _nextCheck = Time.time + 0.25f;
                float distance = (transform.position - Player.main.transform.position).magnitude;

                // Hysteresis: switching on happens closer than switching off.
                if (distance < _onDistance) _target = 1f;
                else if (distance > _offDistance) _target = 0f;
            }

            _current = Mathf.MoveTowards(_current, _target, Time.deltaTime * 1.6f);
            Light.intensity = _maxIntensity * _current;
            Light.enabled = _current > 0.001f;
        }
    }
}
