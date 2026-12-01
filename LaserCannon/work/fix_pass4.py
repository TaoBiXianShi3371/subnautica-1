"""Fix pass 4 for LaserCannon: give the cannon a real shot cadence.

Upstream applied damage every frame while the beam followed a global 0.4 s flicker cycle, so a quick tap
did several hits and click spamming beat holding the button. A shot is now one damage event, a beam that
stays visible for a fixed time, and a cooldown; holding the button repeats at that cooldown.
"""
from pathlib import Path

D = Path(__file__).resolve().parents[1] / "work" / "decompiled"
p = D / "LaserCannon" / "LaserCannonControl.cs"
t = p.read_text(encoding="utf-8")


def sub(old, new):
    global t
    if old not in t:
        print("  MISS", repr(old[:70]))
    t = t.replace(old, new, 1)


# 1. Fields: drop the flicker flag, add the shot timers.
sub("""	private bool isShoot;

	private bool isRepeat;""",
    """	private bool isShoot;

	private float nextShotTime;

	private float beamEndTime;

	/// <summary>Seconds between two shots while the fire button is held.</summary>
	private const float ShotInterval = 0.5f;

	/// <summary>Seconds a single shot stays visible, so a tap shows one full beam.</summary>
	private const float BeamDuration = 0.3f;""")

# 2. Low power branch no longer resets a flicker flag; also guard a missing PDA.
sub("""		if (((Behaviour)IngameMenu.main).isActiveAndEnabled || (int)PdaMain.state == 2)""",
    """		if (((Behaviour)IngameMenu.main).isActiveAndEnabled || (PdaMain != null && (int)PdaMain.state == 2))""")
sub("""				isToggle = false;
				isShoot = false;
				isRepeat = false;""",
    """				isToggle = false;
				isShoot = false;""")

# 3. Input: tap fires once, holding repeats at the cooldown; releasing lets the last beam finish.
sub("""		if (isToggle)
		{
			if (GameInput.GetButtonDown((GameInput.Button)4))
			{
				isShoot = true;
			}
			if (GameInput.GetButtonUp((GameInput.Button)4))
			{
				isShoot = false;
				SetLaserState(value: false);
			}
			if (isShoot)
			{
				RepeatCycle(Time.time, 0.4f);
			}
		}""",
    """		if (isToggle)
		{
			if (GameInput.GetButtonDown((GameInput.Button)4))
			{
				isShoot = true;
			}

			if (GameInput.GetButtonUp((GameInput.Button)4))
			{
				isShoot = false;
			}

			if (isShoot)
			{
				Fire();
			}
		}""")

# 4. LateUpdate: the visible beam follows the crosshair but never hits again.
sub("""	public void LateUpdate()
	{
		if (isActive)
		{
			// Beam objects come from an async load that can fail; never touch them before they exist.
			if (rightBeam == null || leftBeam == null)
			{
				return;
			}

			if (isShoot && isRepeat)
			{
				SetBeamTarget();
				rightBeam.SetPositions(right_beamPositions);
				leftBeam.SetPositions(left_beamPositions);
				SetLaserState(value: true);
				((FMOD_CustomEmitter)loopingEmitter).Play();
				energyMixin.ConsumeEnergy(powerConsumption * Time.deltaTime);
			}
			else
			{
				((FMOD_CustomEmitter)loopingEmitter).Stop((STOP_MODE)0);
				SetLaserState(value: false);
			}
		}
	}""",
    """	public void LateUpdate()
	{
		if (!isActive)
		{
			return;
		}

		// Beam objects come from an async load that can fail; never touch them before they exist.
		if (rightBeam == null || leftBeam == null)
		{
			return;
		}

		if (Time.time < beamEndTime)
		{
			SetBeamTarget(applyDamage: false);
			rightBeam.SetPositions(right_beam_positions);
			leftBeam.SetPositions(left_beam_positions);
			SetLaserState(value: true);
		}
		else if (laserRight != null && laserRight.activeSelf)
		{
			SetLaserState(value: false);
			((FMOD_CustomEmitter)loopingEmitter).Stop((STOP_MODE)0);
		}
	}""")

# 5. Replace the flicker cycle with a shot.
sub("""	private void RepeatCycle(float value, float length)
	{
		float num = Mathf.Repeat(value, length);
		if (num < 0.3f && num > 0f)
		{
			isRepeat = true;
		}
		else
		{
			isRepeat = false;
		}
	}""",
    """	/// <summary>
	/// One shot: aim, hit once, show both beams for BeamDuration and play the shot sound. Holding the
	/// button repeats this every ShotInterval; a tap is exactly one shot.
	/// </summary>
	private void Fire()
	{
		if (Time.time < nextShotTime)
		{
			return;
		}

		nextShotTime = Time.time + ShotInterval;
		beamEndTime = Time.time + BeamDuration;
		SetBeamTarget(applyDamage: true);
		rightBeam.SetPositions(right_beam_positions);
		leftBeam.SetPositions(left_beam_positions);
		SetLaserState(value: true);
		((FMOD_CustomEmitter)loopingEmitter).Play();
		energyMixin.ConsumeEnergy(powerConsumption);
	}""")

# 6. Damage only on the shot frame.
sub("	private void SetBeamTarget()", "	private void SetBeamTarget(bool applyDamage)")
sub("""				CalculateBeamVectors(targetDist);
				AddDamageToTarget(targetGameobject);
				AddForceToTarget();
				return;""",
    """				CalculateBeamVectors(targetDist);
				if (applyDamage)
				{
					AddDamageToTarget(targetGameobject);
					AddForceToTarget();
				}

				return;""")

# 7. Balance: damage per shot, energy per shot (was per frame).
sub("""		laserDamage = LaserCannonConfig.Damage * 0.1f;
		powerConsumption = 1f + laserDamage * 1f;""",
    """		laserDamage = LaserCannonConfig.Damage * 0.5f;
		powerConsumption = 1f + LaserCannonConfig.Damage * 0.05f;""")

# 8. OnDisable: cancel the pending shot window.
sub("""		isActive = false;
		isShoot = false;
		isRepeat = false;""",
    """		isActive = false;
		isShoot = false;
		beamEndTime = 0f;""")

p.write_text(t, encoding="utf-8")
print("patched", p.name)
