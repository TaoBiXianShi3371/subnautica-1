using System;
using Nautilus.Extensions;
using Nautilus.Utility;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

public class TessopatherioMeleeAttack : MeleeAttack
{
    private readonly FMODAsset _genericAttackSound = AudioUtils.GetFmodAsset("tessopatherio_bite", (string)null);

    private readonly FMODAsset _playerAttackSound = AudioUtils.GetFmodAsset("tessopatherio_playerdeath", (string)null);

    private PlayerCinematicController _playerDeathCinematic;

    private float _timeCanPlayCinematicAgain;

    private FMOD_CustomEmitter _emitter;

    private static readonly int Bite = Animator.StringToHash("bite");

    public void Start()
    {
        _playerDeathCinematic = gameObject.AddComponent<PlayerCinematicController>();
        _playerDeathCinematic.animatedTransform = gameObject.SearchChild("AttachPoint").transform;
        _playerDeathCinematic.animator = creature.GetAnimator();
        _playerDeathCinematic.animParamReceivers = Array.Empty<GameObject>();
        _playerDeathCinematic.playerViewAnimationName = "seadragon_attack";
        _playerDeathCinematic.animParam = "player_death";
        _playerDeathCinematic.sound = _playerAttackSound;
        _emitter = gameObject.AddComponent<FMOD_CustomEmitter>();
        _emitter.followParent = true;
    }

    public override void OnTouch(Collider collider)
    {
        if (gameObject.GetComponent<TessopatherioVoidBehavior>() != null || frozen || !isActiveAndEnabled || !liveMixin.IsAlive() || !(Time.time > timeLastBite + biteInterval))
        {
            return;
        }

        GameObject target = GetTarget(collider);
        if (target == null)
        {
            return;
        }

        LiveMixin live = target.GetComponent<LiveMixin>();
        if (live == null)
        {
            return;
        }
        EcoTarget ecoTarget = target.GetComponent<EcoTarget>();
        Player player = target.GetComponent<Player>();
        Creature targetCreature = target.GetComponent<Creature>();

        if (player != null && player.CanBeAttacked())
        {
            if (live.health <= biteDamage && Time.time > _timeCanPlayCinematicAgain && !player.cinematicModeActive && !_playerDeathCinematic.cinematicModeActive)
            {
                timeLastBite = Time.time;
                _playerDeathCinematic.StartCinematicMode(player);
                Invoke("KillPlayer", 2.425f);
                creature.Aggression.Value = 0f;
                _timeCanPlayCinematicAgain = Time.time + 4f;
            }
            else
            {
                live.TakeDamage(GetBiteDamage(target), default(Vector3), DamageType.Normal, null);
                timeLastBite = Time.time;
                _emitter.SetAsset(_genericAttackSound);
                _emitter.Play();
                creature.GetAnimator().SetTrigger(Bite);
                creature.Aggression.Value = 0f;
            }
            return;
        }

        if (targetCreature != null && live.IsAlive() && CanAttackTargetFromPosition(target) && creature.Aggression.Value >= 0.2f)
        {
            if (ecoTarget != null)
            {
                if ((int)ecoTarget.type == (int)EcoTargetType.SmallFish)
                {
                    Object.Destroy(target.gameObject);
                    timeLastBite = Time.time - biteInterval + 2.5f;
                    _emitter.SetAsset(_genericAttackSound);
                    _emitter.Play();
                    creature.GetAnimator().SetTrigger(Bite);
                    creature.Aggression.Value = 0.15f;
                    return;
                }
                if ((int)ecoTarget.type == (int)EcoTargetType.Shark || (int)ecoTarget.type == (int)EcoTargetType.MediumFish)
                {
                    live.TakeDamage(GetBiteDamage(target), default(Vector3), DamageType.Normal, null);
                    timeLastBite = Time.time;
                    _emitter.SetAsset(_genericAttackSound);
                    _emitter.Play();
                    creature.GetAnimator().SetTrigger(Bite);
                    creature.Aggression.Value = 0f;
                    return;
                }
            }
        }

        if (target.GetComponentInParent<Vehicle>() != null)
        {
            live.TakeDamage(80f, default(Vector3), DamageType.Normal, null);
            timeLastBite = Time.time;
            _emitter.SetAsset(_genericAttackSound);
            _emitter.Play();
            creature.GetAnimator().SetTrigger(Bite);
            creature.Aggression.Value = 0f;
        }
    }

    private bool CanAttackTargetFromPosition(GameObject target)
    {
        Vector3 val = target.transform.position - transform.position;
        float magnitude = val.magnitude;
        int num = UWE.Utils.RaycastIntoSharedBuffer(transform.position, val, magnitude, -5, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < num; i++)
        {
            Collider collider = UWE.Utils.sharedHitBuffer[i].collider;
            GameObject val2 = ((collider.attachedRigidbody != null) ? collider.attachedRigidbody.gameObject : collider.gameObject);
            if (val2 != target && val2 != gameObject && val2.GetComponent<Creature>() == null)
            {
                return false;
            }
        }
        return true;
    }

    public void KillPlayer()
    {
        uGUI_PlayerDeath val = Object.FindObjectOfType<uGUI_PlayerDeath>();
        if (val != null)
        {
            val.TriggerDeathVignette(uGUI_PlayerDeath.DeathTypes.CutToBlack);
        }
        Player.main.liveMixin.Kill(DamageType.Normal);
        _playerDeathCinematic.OnPlayerCinematicModeEnd();
    }

    public void OnVehicleReleased()
    {
        timeLastBite = Time.time;
    }
}
