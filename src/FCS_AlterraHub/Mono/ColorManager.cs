using System;
using FCS_AlterraHomeSolutions.Mono.PaintTool;
using FCS_AlterraHub.Extensions;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_AlterraHub.Mono
{
    public class ColorManager : MonoBehaviour
    {
        private string _bodyMaterial;
        private GameObject _gameObject;
        private string _bodySecondary;
        private Color _currentColor = Color.white;
        private Color _currentSecondaryColor = Color.white;
        private Color _currentLumColor = Color.white;
        private string _lumMaterial;
        private ColorTemplate _currentTemplate = new ColorTemplate
        {
            PrimaryColor = Color.white,
            SecondaryColor = Color.white,
            EmissionColor = Color.cyan
        };


        public void Initialize(GameObject gameObject, string bodyMaterial, string secondaryMaterial = "",
            string lumControllerMaterial = "")
        {
            _gameObject = gameObject;
            _bodyMaterial = bodyMaterial;
            _bodySecondary = secondaryMaterial;
            _lumMaterial = lumControllerMaterial;
        }
        
        public Color GetColor(ColorTargetMode mode)
        {
            switch (mode)
            {
                case ColorTargetMode.Primary:
                case ColorTargetMode.Both:
                    return _currentTemplate?.PrimaryColor ?? Color.white;
                case ColorTargetMode.Secondary:
                    return _currentTemplate?.SecondaryColor ?? Color.white;
                case ColorTargetMode.Emission:
                    return _currentTemplate?.EmissionColor ?? Color.white;
            }
            return _currentColor;
        }

        public bool ChangeColor(ColorTemplate template)
        {

            bool result;

            if (template == null) return false;

            try
            {
                _currentTemplate = template;
                MaterialHelpers.ChangeMaterialColor(_bodyMaterial, _gameObject, template.PrimaryColor);
                MaterialHelpers.ChangeMaterialColor(_bodySecondary, _gameObject, template.SecondaryColor);
                MaterialHelpers.ChangeEmissionColor(_lumMaterial, _gameObject, template.EmissionColor);
                result = true;
            }
            catch (Exception e)
            {
                QuickLogger.Error(e.StackTrace);
                QuickLogger.Error(e.Message);
                result = false;
            }
            return result;
        }


        public ColorTemplate GetTemplate()
        {
            return _currentTemplate;
        }

        /// <summary>
        /// True when the stored template carries real colour data. Saves written while
        /// the colour system was not ready contain an all-zero struct; applying it
        /// paints the whole device black, and that black value is then written back on
        /// the next save - one bad write would corrupt the device permanently.
        /// </summary>
        private static bool HasColourData(ColorTemplateSave t)
        {
            return t.PrimaryColor.A > 0.01f
                || t.SecondaryColor.A > 0.01f
                || t.EmissionColor.A > 0.01f;
        }

        public void LoadTemplate(ColorTemplateSave colorTemplate)
        {
            if (!HasColourData(colorTemplate))
            {
                QuickLogger.Debug("[FCS] LoadTemplate: all-zero colour template ignored");
                return;
            }

            ChangeColor(colorTemplate.ToColorTemplate());
        }

        public ColorTemplateSave SaveTemplate()
        {
            var template = _currentTemplate.ToColorTemplate();

            // Never persist a black/empty template - it would come back as the
            // "device turned black after reloading" bug on the next load.
            return HasColourData(template) ? template : new ColorTemplate
            {
                PrimaryColor = Color.white,
                SecondaryColor = Color.white,
                EmissionColor = Color.cyan
            }.ToColorTemplate();
        }
    }
}
