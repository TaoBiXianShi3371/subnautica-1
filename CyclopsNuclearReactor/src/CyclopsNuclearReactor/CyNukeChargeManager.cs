namespace CyclopsNuclearReactor
{
    using MoreCyclopsUpgrades.API;
    using MoreCyclopsUpgrades.API.Charging;
    using UnityEngine;

    /// <summary>
    /// MCU's CyclopsCharger API is unchanged in the Purple Edition except for
    /// StatusSprite() which now returns UnityEngine.Sprite instead of Atlas.Sprite.
    /// </summary>
    internal class CyNukeChargeManager : CyclopsCharger
    {
        private CyNukeManager cyNukeManager;
        private CyNukeManager CyNukeManager =>
            cyNukeManager ?? (cyNukeManager = MCUServices.Find.AuxCyclopsManager<CyNukeManager>(Cyclops));

        private readonly Sprite indicatorSprite;

        public override float TotalReserveEnergy => CyNukeManager?.TotalEnergyCharge ?? 0f;

        public CyNukeChargeManager(SubRoot cyclops) : base(cyclops)
        {
            indicatorSprite = CyNukReactorBuildable.IndicatorSprite;
        }

        public override Sprite StatusSprite() => indicatorSprite;

        public override string StatusText()
        {
            var mgr = CyNukeManager;
            if (mgr == null || mgr.TrackedBuildablesCount == 0)
            {
                return string.Empty;
            }

            if (mgr.TrackedBuildablesCount == 1)
            {
                return mgr.First.PowerIndicatorString();
            }

            return $"{mgr.Second.PowerIndicatorString()}\n{mgr.First.PowerIndicatorString()}";
        }

        public override Color StatusTextColor()
        {
            var mgr = CyNukeManager;
            if (mgr == null || mgr.TrackedBuildablesCount == 0)
            {
                return Color.white;
            }

            int totalActiveRods = 0;
            int maxRods = 0;
            mgr.ApplyToAll(reactor =>
            {
                totalActiveRods += reactor.ActiveRodCount;
                maxRods += reactor.MaxActiveSlots;
            });

            if (totalActiveRods == maxRods) return Color.green;
            if (totalActiveRods == 0) return Color.white;
            return Color.yellow;
        }

        protected override float GenerateNewEnergy(float requestedPower) => 0f;

        protected override float DrainReserveEnergy(float requestedPower)
        {
            var mgr = CyNukeManager;
            if (mgr == null || mgr.TrackedBuildablesCount == 0)
            {
                return 0f;
            }

            float powerDeficit = requestedPower;
            float producedPower = 0f;

            mgr.ApplyToAll(reactor =>
            {
                if (reactor.HasPower())
                {
                    producedPower += reactor.GetPower(ref powerDeficit);
                }
            });

            return producedPower;
        }
    }
}
