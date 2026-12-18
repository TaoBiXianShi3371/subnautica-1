using System.Collections;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BuildingTweaks;

/// <summary>
/// Accessors for members that the upstream mod reached through a publicized Assembly-CSharp.
/// FieldRef delegates are created once and compile to direct field accesses.
/// </summary>
internal static class GameAccess
{
	// ---- Builder (static fields) ----
	public static readonly AccessTools.FieldRef<GameObject> BuilderPrefab =
		AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "prefab"));

	public static readonly AccessTools.FieldRef<GameObject> BuilderGhostModel =
		AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "ghostModel"));

	public static readonly AccessTools.FieldRef<Material> BuilderGhostStructureMaterial =
		AccessTools.StaticFieldRefAccess<Material>(AccessTools.Field(typeof(Builder), "ghostStructureMaterial"));

	public static readonly AccessTools.FieldRef<Vector3> BuilderGhostModelScale =
		AccessTools.StaticFieldRefAccess<Vector3>(AccessTools.Field(typeof(Builder), "ghostModelScale"));

	public static readonly AccessTools.FieldRef<Vector3> BuilderPlacePosition =
		AccessTools.StaticFieldRefAccess<Vector3>(AccessTools.Field(typeof(Builder), "placePosition"));

	public static readonly AccessTools.FieldRef<Quaternion> BuilderPlaceRotation =
		AccessTools.StaticFieldRefAccess<Quaternion>(AccessTools.Field(typeof(Builder), "placeRotation"));

	public static readonly AccessTools.FieldRef<GameObject> BuilderPlacementTarget =
		AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "placementTarget"));

	public static readonly AccessTools.FieldRef<TechType> BuilderConstructableTechType =
		AccessTools.StaticFieldRefAccess<TechType>(AccessTools.Field(typeof(Builder), "constructableTechType"));

	public static readonly AccessTools.FieldRef<bool> BuilderForceUpright =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "forceUpright"));

	public static readonly AccessTools.FieldRef<bool> BuilderRotationEnabled =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "rotationEnabled"));

	public static readonly AccessTools.FieldRef<float> BuilderPlaceMaxDistance =
		AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(Builder), "placeMaxDistance"));

	public static readonly AccessTools.FieldRef<LayerMask> BuilderPlaceLayerMask =
		AccessTools.StaticFieldRefAccess<LayerMask>(AccessTools.Field(typeof(Builder), "placeLayerMask"));

	public static readonly AccessTools.FieldRef<Color> BuilderPlaceColorAllow =
		AccessTools.StaticFieldRefAccess<Color>(AccessTools.Field(typeof(Builder), "placeColorAllow"));

	public static readonly AccessTools.FieldRef<Color> BuilderPlaceColorDeny =
		AccessTools.StaticFieldRefAccess<Color>(AccessTools.Field(typeof(Builder), "placeColorDeny"));

	public static readonly AccessTools.FieldRef<System.Collections.Generic.List<SurfaceType>> BuilderAllowedSurfaceTypes =
		AccessTools.StaticFieldRefAccess<System.Collections.Generic.List<SurfaceType>>(AccessTools.Field(typeof(Builder), "allowedSurfaceTypes"));

	public static readonly AccessTools.FieldRef<bool> BuilderAllowedOnConstructables =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "allowedOnConstructables"));

	public static readonly AccessTools.FieldRef<bool> BuilderAllowedInBase =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "allowedInBase"));

	public static readonly AccessTools.FieldRef<bool> BuilderAllowedInSub =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "allowedInSub"));

	public static readonly AccessTools.FieldRef<bool> BuilderAllowedOutside =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "allowedOutside"));

	// ---- Builder ----
	public delegate bool CheckAsSubModuleDelegate(out Collider hitCollider);

	public static readonly CheckAsSubModuleDelegate BuilderCheckAsSubModule =
		AccessTools.MethodDelegate<CheckAsSubModuleDelegate>(AccessTools.Method(typeof(Builder), "CheckAsSubModule"));

	// ---- Base ----
	public static readonly AccessTools.FieldRef<Base, bool> BaseWaitingForWorld =
		AccessTools.FieldRefAccess<Base, bool>("waitingForWorld");

	// ---- GrowingPlant ----
	public static readonly AccessTools.FieldRef<GrowingPlant, Transform> GrowingPlantGrowingTransform =
		AccessTools.FieldRefAccess<GrowingPlant, Transform>("growingTransform");

	public static readonly AccessTools.FieldRef<GrowingPlant, VFXPassYboundsToMat> GrowingPlantPassYbounds =
		AccessTools.FieldRefAccess<GrowingPlant, VFXPassYboundsToMat>("passYbounds");

	public static readonly AccessTools.FieldRef<GrowingPlant, VFXScaleWaving> GrowingPlantWavingScaler =
		AccessTools.FieldRefAccess<GrowingPlant, VFXScaleWaving>("wavingScaler");

	// ---- PowerConsumer ----
	public static readonly AccessTools.FieldRef<PowerConsumer, Base> PowerConsumerBase =
		AccessTools.FieldRefAccess<PowerConsumer, Base>("baseComp");

	public static readonly AccessTools.FieldRef<PowerConsumer, PowerRelay> PowerConsumerRelay =
		AccessTools.FieldRefAccess<PowerConsumer, PowerRelay>("powerRelay");

	// ---- LargeWorldEntity ----
	public static readonly AccessTools.FieldRef<LargeWorldEntity, LargeWorldEntity.CellLevel> LargeWorldInitialCellLevel =
		AccessTools.FieldRefAccess<LargeWorldEntity, LargeWorldEntity.CellLevel>("initialCellLevel");

	// ---- DevConsole ----
	public static readonly AccessTools.FieldRef<DevConsole> DevConsoleInstance =
		AccessTools.StaticFieldRefAccess<DevConsole>(AccessTools.Field(typeof(DevConsole), "instance"));

	public static readonly AccessTools.FieldRef<DevConsole, bool> DevConsoleState =
		AccessTools.FieldRefAccess<DevConsole, bool>("state");

	// ---- Player ----
	public static readonly AccessTools.FieldRef<Player, SubRoot> PlayerLastValidSub =
		AccessTools.FieldRefAccess<Player, SubRoot>("lastValidSub");

	public static readonly MethodInfo PlayerCheckSubValidMethod =
		AccessTools.Method(typeof(Player), "CheckSubValid", new[] { typeof(SubRoot) });

	// ---- UseableDiveHatch ----
	public static readonly MethodInfo DiveHatchStartCinematicModeMethod =
		AccessTools.Method(typeof(UseableDiveHatch), "StartCinematicMode", new[] { typeof(PlayerCinematicController), typeof(Player) });

	// ---- ErrorMessage (private nested _Message) ----
	private static readonly System.Type ErrorMessageType = typeof(ErrorMessage);
	private static readonly System.Type ErrorMessageEntryType = ErrorMessageType.GetNestedType("_Message", BindingFlags.NonPublic);

	public static readonly AccessTools.FieldRef<ErrorMessage> ErrorMessageMain =
		AccessTools.StaticFieldRefAccess<ErrorMessage>(AccessTools.Field(ErrorMessageType, "main"));

	public static readonly FieldInfo ErrorMessageMessagesField = AccessTools.Field(ErrorMessageType, "messages");

	public static readonly AccessTools.FieldRef<object, string> ErrorMessageText =
		AccessTools.FieldRefAccess<object, string>(ErrorMessageEntryType.GetField("messageText"));

	public static readonly AccessTools.FieldRef<object, float> ErrorMessageTimeEnd =
		AccessTools.FieldRefAccess<object, float>(ErrorMessageEntryType.GetField("timeEnd"));

	public static readonly AccessTools.FieldRef<object, TextMeshProUGUI> ErrorMessageEntry =
		AccessTools.FieldRefAccess<object, TextMeshProUGUI>(ErrorMessageEntryType.GetField("entry"));

	public static bool CheckSubValid(Player player, SubRoot sub)
	{
		if (PlayerCheckSubValidMethod == null)
		{
			return true;
		}

		return (bool)PlayerCheckSubValidMethod.Invoke(player, new object[] { sub });
	}

	public static bool DiveHatchStartCinematicMode(UseableDiveHatch hatch, PlayerCinematicController controller, Player player)
	{
		if (DiveHatchStartCinematicModeMethod == null)
		{
			return false;
		}

		return (bool)DiveHatchStartCinematicModeMethod.Invoke(hatch, new object[] { controller, player });
	}

	public static IList GetMessages(ErrorMessage main)
	{
		if (main == null || ErrorMessageMessagesField == null)
		{
			return null;
		}

		return ErrorMessageMessagesField.GetValue(main) as IList;
	}
}
