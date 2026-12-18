using System;
using System.Collections;
using DeepEngineMod.BO.Helpers;
using DeepEngineMod.BO.Patch.DeepEngine;
using UnityEngine;
using UnityEngine.UI;

namespace DeepEngineMod.Patch;

public class DeepEngineAction : HandTarget, IHandTarget
{
    public PowerRelay _powerRelay;

    public PowerFX _powerFX;

    public PowerSource _powerSource;

    public AudioClip AudioClip;

    public AudioSource AudioSource;

    public Text lblStatus;

    public Text lblBattery;

    public Text lblEmission;

    public Text lblDepth;

    public float CurrentEmitRate;

    private bool _emissionErrorLogged;

    public Constructable Constructable => gameObject.GetComponent<Constructable>();

    private bool _isEnabled
    {
        get
        {
            DeepEngineAnim anim = GetComponent<DeepEngineAnim>();
            return anim != null && anim.IsEnabled;
        }
    }

    public void Awake()
    {
        PDAEncyclopedia.Add(Constant.PDAKey, true);
    }

    public void Start()
    {
        lblStatus = FindLabel("lblStatus");
        lblBattery = FindLabel("lblBattery");
        lblEmission = FindLabel("lblEmission");
        lblDepth = FindLabel("lblDepth");

        SetEmittedRate();
        if (lblDepth != null)
        {
            lblDepth.text = Mathf.RoundToInt(Mathf.Abs(transform.position.y)) + " m";
        }

        _powerSource = gameObject.AddComponent<PowerSource>();
        _powerSource.maxPower = Helper.Config.MaxPowerAllowed;

        _powerFX = gameObject.AddComponent<PowerFX>();
        _powerFX.attachPoint = transform;
        _powerFX.vfxPrefab = Helper.PowerFXVfxPrefab;

        SetupAudio();
        StartCoroutine(SetupPowerRelay());
    }

    private Text FindLabel(string objectName)
    {
        GameObject labelObject = GameObjectFinder.FindByName(gameObject, objectName);
        return labelObject != null ? labelObject.GetComponent<Text>() : null;
    }

    private IEnumerator SetupPowerRelay()
    {
        if (_powerFX.vfxPrefab == null)
        {
            CoroutineTask<GameObject> request = CraftData.GetPrefabForTechTypeAsync(TechType.SolarPanel, true);
            yield return request;
            GameObject solarPanelPrefab = request.GetResult();
            if (solarPanelPrefab != null)
            {
                PowerRelay solarPowerRelay = solarPanelPrefab.GetComponent<PowerRelay>();
                if (solarPowerRelay == null)
                {
                    solarPowerRelay = solarPanelPrefab.GetComponentInChildren<PowerRelay>(true);
                }
                if (solarPowerRelay != null && solarPowerRelay.powerFX != null)
                {
                    _powerFX.vfxPrefab = solarPowerRelay.powerFX.vfxPrefab;
                    Helper.PowerFXVfxPrefab = solarPowerRelay.powerFX.vfxPrefab;
                }
            }
        }

        _powerRelay = gameObject.AddComponent<PowerRelay>();
        _powerRelay.powerFX = _powerFX.vfxPrefab != null ? _powerFX : null;
        _powerRelay.maxOutboundDistance = 15;
        _powerRelay.internalPowerSource = _powerSource;

        StartCoroutine(EmitEnergy());
        StartCoroutine(UpdateUI());
    }

    private IEnumerator EmitEnergy()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            if (_isEnabled)
            {
                Emission();
            }
        }
    }

    private IEnumerator UpdateUI()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);
            if (_isEnabled && _powerSource != null)
            {
                int power = Mathf.RoundToInt(_powerSource.GetPower());
                int powerMax = Mathf.RoundToInt(_powerSource.GetMaxPower());
                if (lblStatus != null)
                {
                    lblStatus.text = string.Format(Localization.Translate("Power Status : <color={0}>{1}</color>"), "green",
                        Localization.Translate("True"));
                }
                if (lblBattery != null)
                {
                    lblBattery.text = string.Format(Localization.Translate("Power {0}/{1} Kw"), power, powerMax);
                }
                if (lblEmission != null)
                {
                    lblEmission.text = string.Format(Localization.Translate("{0} w/sec"), Math.Round(CurrentEmitRate, 2));
                }
            }
            else
            {
                if (lblStatus != null)
                {
                    lblStatus.text = Localization.Translate("Power Status : N/A");
                }
                if (lblBattery != null)
                {
                    lblBattery.text = Localization.Translate("Power 0/0");
                }
                if (lblEmission != null)
                {
                    lblEmission.text = Localization.Translate("0.0 w/sec");
                }
            }
        }
    }

    private void Emission()
    {
        try
        {
            Constructable constructable = Constructable;
            if (constructable != null && constructable.constructed && _powerRelay != null && _powerSource != null)
            {
                float modified;
                _powerRelay.ModifyPower(CurrentEmitRate, out modified);
                int power = Mathf.RoundToInt(_powerSource.GetPower());
                int powerMax = Mathf.RoundToInt(_powerSource.GetMaxPower());
                if (lblBattery != null)
                {
                    lblBattery.text = string.Format(Localization.Translate("Power {0}/{1}"), power, powerMax);
                }
            }
        }
        catch (Exception ex)
        {
            if (!_emissionErrorLogged)
            {
                _emissionErrorLogged = true;
                QPatch.Log?.LogWarning("Error while emitting power: " + ex.Message);
            }
        }
    }

    private void SetupAudio()
    {
        if (!Helper.Config.MakesNoise)
        {
            return;
        }

        AssetBundle bundle = Helper.Bundle;
        AudioClip = bundle != null ? bundle.LoadAsset<AudioClip>("Engine_FX") : null;
        if (AudioClip == null)
        {
            return;
        }

        AudioSource = gameObject.AddComponent<AudioSource>();
        AudioSource.clip = AudioClip;
        AudioSource.loop = true;
        AudioSource.maxDistance = 15f;
        AudioSource.spatialBlend = 1f;
        if (!AudioSource.isPlaying)
        {
            AudioSource.Play();
        }
    }

    private void SetEmittedRate()
    {
        float y = transform.position.y;
        const float baseRate = 1f;
        float multiplier = 4f * Helper.Config.PowerMultiplier;
        CurrentEmitRate = y >= 0f ? 0f : baseRate + y * -1f / 1000f * multiplier;
    }

    public void OnHandHover(GUIHand hand)
    {
        Constructable constructable = Constructable;
        if (constructable == null || !constructable.constructed)
        {
            return;
        }

        HandReticle reticle = HandReticle.main;
        if (reticle == null)
        {
            return;
        }

        if (transform.position.y <= 0f)
        {
            int power = _powerSource != null ? Mathf.RoundToInt(_powerSource.GetPower()) : 0;
            int powerMax = _powerSource != null ? Mathf.RoundToInt(_powerSource.GetMaxPower()) : 0;
            string primary = string.Format(Localization.Translate("Deep Engine: Current {0}/{1}"), power, powerMax);
            string secondary = string.Format(Localization.Translate("Producing {0} w/sec"), Math.Round(CurrentEmitRate, 2));
            reticle.SetText(HandReticle.TextType.Hand, primary, false);
            reticle.SetText(HandReticle.TextType.HandSubscript, secondary, false);
            reticle.SetIcon(HandReticle.IconType.Info, 1.25f);
        }
        else
        {
            reticle.SetText(HandReticle.TextType.Hand, Localization.Translate("Deep Engine: ERROR"), false);
            reticle.SetText(HandReticle.TextType.HandSubscript,
                Localization.Translate("Notice: The engine need to be submerged, please relocate"), false);
            reticle.SetIcon(HandReticle.IconType.HandDeny, 1f);
        }
    }

    public void OnHandClick(GUIHand hand)
    {
    }
}
