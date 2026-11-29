using System.Collections;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono
{
    [RequireComponent(typeof(WeldablePoint))]
    internal class ElectricalBox : HandTarget, IHandTarget
    {
        internal int Id { get; private set; }
        private LiveMixin _liveMixin;
        private AntennaController _controller;
        private GameObject _plate;
        private GameObject _spark;
        public bool IsRepaired => _liveMixin?.health >= 100;

        internal void Initialize(AntennaController controller, int id)
        {
            Id = id;
            _controller = controller;
            gameObject.SetActive(false);
            _liveMixin = gameObject.AddComponent<LiveMixin>();
            _liveMixin.startHealthPercent = 0;
            _liveMixin.health = 0;
            _liveMixin.data = CustomLiveMixinData.Get();
            gameObject.SetActive(true);
            _plate = GameObjectHelpers.FindGameObject(gameObject, "door_mesh");
            AddSpark();
            StartCoroutine(CheckHealth());
        }

        private void AddSpark()
        {
            var sparkPnt = GameObjectHelpers.FindGameObject(gameObject, "xElecSource");
            if (sparkPnt == null) return;
            StartCoroutine(SpawnSparkWithRetry(sparkPnt.transform));
        }

        /// <summary>
        /// The electric arc is a vanilla prefab fetched through the (async) prefab
        /// database. While a save is loading that request can fail, which left a
        /// broken box with no arc at all - it looked repaired and dead at the same
        /// time. Retry a few times instead of giving up after one attempt.
        /// </summary>
        private IEnumerator SpawnSparkWithRetry(Transform parent)
        {
            for (int attempt = 0; attempt < 6; attempt++)
            {
                bool ok = false;
                yield return SpawnHelper.SpawnUWEPrefab(UWEPrefabID.UnderwaterElecSourceMedium, parent,
                    obj =>
                    {
                        ok = obj != null;
                        if (obj != null) OnEmissionAdded(obj);
                    });

                if (ok) yield break;
                yield return new WaitForSeconds(1.5f);
            }

            QuickLogger.Warning("[FCS] Electrical box arc could not be spawned after retries");
        }

        private void OnEmissionAdded(GameObject obj)
        {
            var fx = obj.GetComponentsInChildren<ParticleSystem>();

            foreach (ParticleSystem particleSystem in fx)
            {
                var main = particleSystem.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            }

            obj.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            _spark = obj;

            if (IsRepaired)
            {
                obj.SetActive(false);
            }
        }

        private IEnumerator CheckHealth()
        {
            while (_liveMixin.health < 100)
            {
                yield return null;
            }

            Fix();
            yield break;
        }

        internal void Fix(bool forceFullHealth = false)
        {
            _controller.OnBoxFixed(Id);
            _plate.SetActive(true);
            _spark?.SetActive(false);
            if (forceFullHealth)
            {
#if SUBNAUTICA_STABLE
                FcsLegacy.Set(_liveMixin, "initialHealth", 1);
#else
                _liveMixin.defaultHealth = 1;
#endif
                _liveMixin.health = 100;
            }
        }

        public void OnHandHover(GUIHand hand)
        {
            if (_liveMixin.health < _liveMixin.maxHealth)
            {
#if SUBNAUTICA
                FcsLegacy.Invoke(HandReticle.main, "SetInteractTextRaw", Language.main.Get("DamagedWires"), Language.main.Get("WeldToFix"));
#else
                HandReticle.main.SetText(HandReticle.TextType.Hand, $"{Language.main.Get("DamagedWires")}\n{Language.main.Get("WeldToFix")}", false);
#endif
            }
        }

        public void OnHandClick(GUIHand hand)
        {
        }

        public void MakeDirty()
        {
            _plate.SetActive(false);
            _spark?.SetActive(true);
#if SUBNAUTICA_STABLE
            FcsLegacy.Set(_liveMixin, "initialHealth", 0);
#else
            _liveMixin.defaultHealth = 0;
#endif
            _liveMixin.health = 0;
        }
    }
}
