using System;
using FCS_LifeSupportSolutions.Spawnables;
using UnityEngine;

namespace FCS_LifeSupportSolutions.Mods.EnergyPillVendingMachine.mono
{
    internal class PlayerAdrenaline : MonoBehaviour
    {
        public float Percentage { get; set; }
        public bool HasAdrenaline => Percentage > 0f;
        public float AdrenalineLevel { get; set; }
        const float MaxAdrenaline = 120f;
        public Action OnAdrenalineAdded { get; set; }

        private const float SpeedMultiplier = 1.7f;
        private UnderwaterMotor _motor;
        private bool _invincibleOwned;

        /// <summary>
        /// This component is only enabled while a pill is active. The moment the
        /// timer reaches zero Update stops itself, so there is no per-frame cost
        /// when no adrenaline is running. AddAdrenaline re-enables it.
        /// </summary>
        public void Update()
        {
            AdrenalineLevel = Mathf.Clamp(AdrenalineLevel - DayNightCycle.main.deltaTime, 0, MaxAdrenaline);
            Percentage = AdrenalineLevel / MaxAdrenaline;

            ApplySpeedBoost();
            ApplyInvincibility();

            if (AdrenalineLevel <= 0f) enabled = false;
        }

        /// <summary>
        /// UnderwaterMotor.playerSpeedModifier is 1 everywhere in the game, so
        /// raising it while adrenaline is active is safe. AlterMaxSpeed applies it
        /// after choosing the swim or seaglide base speed, so both modes benefit.
        /// </summary>
        private void ApplySpeedBoost()
        {
            if (Player.main == null) return;

            if (_motor == null && Player.main.playerController != null)
            {
                _motor = Player.main.playerController.underWaterController as UnderwaterMotor;
            }

            if (_motor == null) return;

            float target = HasAdrenaline ? SpeedMultiplier : 1f;
            if (Mathf.Abs(_motor.playerSpeedModifier - target) > 0.0001f)
            {
                _motor.playerSpeedModifier = target;
            }
        }

        /// <summary>
        /// The pill must block every damage source (gas pods included), and
        /// GetWeaknessSpeedScalar is not called every frame, so the flag is
        /// maintained here. Only a flag set by this component is cleared again,
        /// so god mode or another mod's invincibility is left alone.
        /// </summary>
        private void ApplyInvincibility()
        {
            if (Player.main == null || Player.main.liveMixin == null) return;

            if (HasAdrenaline)
            {
                if (!Player.main.liveMixin.invincible)
                {
                    Player.main.liveMixin.invincible = true;
                    _invincibleOwned = true;
                }
            }
            else if (_invincibleOwned)
            {
                Player.main.liveMixin.invincible = false;
                _invincibleOwned = false;
            }
        }

        private void OnDisable()
        {
            Restore();
        }

        private void OnDestroy()
        {
            Restore();
        }

        private void Restore()
        {
            if (_motor != null) _motor.playerSpeedModifier = 1f;

            if (_invincibleOwned && Player.main != null && Player.main.liveMixin != null)
            {
                Player.main.liveMixin.invincible = false;
            }

            _invincibleOwned = false;
        }

        public void AddAdrenaline(PillComponent pill)
        {
            AdrenalineLevel = Mathf.Clamp(pill.Amount + AdrenalineLevel, 0, MaxAdrenaline);
            Percentage = AdrenalineLevel / MaxAdrenaline;
            enabled = true;
            OnAdrenalineAdded?.Invoke();
        }
    }
}
