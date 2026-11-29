using CellLevel = LargeWorldEntity.CellLevel;
using ECCLibrary.Data;
using UWE;

namespace ECCLibrary;

/// <summary>
/// Utility methods related to using the <see cref="T:ECCLibrary.Data.CreatureTemplate" /> class more efficiently. An alternative to setting all properties manually.
/// </summary>
public static class CreatureTemplateUtils
{
	public static void SetCreatureDataEssentials(CreatureTemplate template, CellLevel cellLevel, float mass, float eyeFov = 0f, BehaviourLODData behaviourLod = default(BehaviourLODData), float bioReactorCharge = 200f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		template.CellLevel = cellLevel;
		template.BioReactorCharge = bioReactorCharge;
		template.Mass = mass;
		template.EyeFOV = eyeFov;
		template.BehaviourLODData = behaviourLod;
	}

	/// <summary>
	/// <para>Sets the most commonly used properties relating to creature motion.</para>
	/// <para>Assigns the following properties so that you don't have to:</para>
	/// <list type="bullet">
	/// <item><see cref="P:ECCLibrary.Data.CreatureTemplate.SwimRandomData" /></item>
	/// <item><see cref="P:ECCLibrary.Data.CreatureTemplate.StayAtLeashData" /></item>
	/// </list>
	/// </summary>
	/// <param name="template">The creature template to modify.</param>
	/// <param name="swimRandom">Contains data pertaining to the <see cref="T:SwimRandom" /> action.</param>
	/// <param name="stayAtLeash">Contains data pertaining to the <see cref="T:StayAtLeashPosition" /> action. This component keeps creatures from wandering too far.</param>
	public static void SetCreatureMotionEssentials(CreatureTemplate template, SwimRandomData swimRandom, StayAtLeashData stayAtLeash)
	{
		template.SwimRandomData = swimRandom;
		template.StayAtLeashData = stayAtLeash;
	}

	/// <summary>
	/// <para>Sets properties related to generic prey creatures. Adds basic fear elements and allows it to be picked up and eaten.</para>
	/// <para>Assigns the following properties so that you don't have to:</para>
	/// <list type="bullet">
	/// <item><see cref="P:ECCLibrary.Data.CreatureTemplate.ScareableData" /></item>
	/// <item><see cref="P:ECCLibrary.Data.CreatureTemplate.FleeWhenScaredData" /></item>
	/// <item><see cref="P:ECCLibrary.Data.CreatureTemplate.PickupableFishData" /></item>
	/// <item><see cref="P:ECCLibrary.Data.CreatureTemplate.EdibleData" /></item>
	/// </list>
	/// </summary>
	/// <param name="template">The creature template to modify.</param>
	/// <param name="fleeVelocity">The velocity in m/s at which the creature swims away from the player and other perceived threats.</param>
	/// <param name="pickupable">Contains data pertaining to picking up and/or holding fish in your hands.</param>
	/// <param name="edible">Contains data pertaining to the <see cref="T:Eatable" /> [sic] component.</param>
	public static void SetPreyEssentials(CreatureTemplate template, float fleeVelocity, PickupableFishData pickupable, EdibleData edible)
	{
		template.ScareableData = new ScareableData((EcoTargetType)2030);
		template.FleeWhenScaredData = new FleeWhenScaredData(0.8f, fleeVelocity);
		template.PickupableFishData = pickupable;
		template.EdibleData = edible;
	}
}
