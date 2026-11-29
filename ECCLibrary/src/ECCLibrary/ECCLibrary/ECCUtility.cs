using System.IO;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary;

/// <summary>
/// Contains various utilities of no particular category.
/// </summary>
public static class ECCUtility
{
	private static PhysicMaterial noFrictionPhysicMaterial;

	/// <summary>
	/// Returns an instance of the PhysicMaterial class that should be used for creatures. The dynamicFriction and staticFriction fields are set to 0 and the combine mode is set to multiply. Please do not modify fields on this class.
	/// </summary>
	/// <returns></returns>
	public static PhysicMaterial FrictionlessPhysicMaterial
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected O, but got Unknown
			if ((Object)(object)noFrictionPhysicMaterial == (Object)null)
			{
				noFrictionPhysicMaterial = new PhysicMaterial("NoFriction")
				{
					dynamicFriction = 0f,
					staticFriction = 0f,
					frictionCombine = (PhysicMaterialCombine)1,
					bounceCombine = (PhysicMaterialCombine)1
				};
			}
			return noFrictionPhysicMaterial;
		}
	}

	/// <summary>
	/// Helps in the loading of AssetBundles from an "Assets" folder in your mod folder root. An example of an AssetBundle path: `...Subnautica\QMods\DeExtinction\Assets\deextinctionassets`.
	/// </summary>
	/// <param name="modAssembly">The assembly to grab the mod from. See <see cref="M:System.Reflection.Assembly.GetExecutingAssembly" />.</param>
	/// <param name="assetsFileName">The name of the AssetBundle file in your assets folder, that will be loaded. For De-Extinction, it is `deextinctionassets`.</param>
	/// <returns>A loaded AssetBundle.</returns>
	public static AssetBundle LoadAssetBundleFromAssetsFolder(Assembly modAssembly, string assetsFileName)
	{
		return AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(modAssembly.Location), "Assets", assetsFileName));
	}

	/// <summary>
	/// Compares two strings using the simplified ECCStringComparison.
	/// </summary>
	/// <param name="original"></param>
	/// <param name="compareTo"></param>
	/// <param name="comparisonMode"></param>
	/// <returns></returns>
	public static bool CompareStrings(string original, string compareTo, ECCStringComparison comparisonMode)
	{
		return comparisonMode switch
		{
			ECCStringComparison.Equals => original.ToLower() == compareTo.ToLower(), 
			ECCStringComparison.EqualsCaseSensitive => original == compareTo, 
			ECCStringComparison.StartsWith => original.ToLower().StartsWith(compareTo.ToLower()), 
			ECCStringComparison.StartsWithCaseSensitive => original.StartsWith(compareTo), 
			ECCStringComparison.Contains => original.ToLower().Contains(compareTo.ToLower()), 
			ECCStringComparison.ContainsCaseSensitive => original.Contains(compareTo), 
			_ => original == compareTo, 
		};
	}

	/// <summary>
	/// Creates an FMODAsset with the given parameters.
	/// </summary>
	/// <param name="path"></param>
	/// <param name="id"></param>
	/// <returns></returns>
	public static FMODAsset GetFmodAsset(string path, string id = null)
	{
		FMODAsset val = ScriptableObject.CreateInstance<FMODAsset>();
		val.path = path;
		val.id = id ?? path;
		return val;
	}

	internal static Transform SearchChildRecursive(Transform transform, string byName, ECCStringComparison stringComparison)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		foreach (Transform item in transform)
		{
			Transform val = item;
			if (CompareStrings(((Object)((Component)val).gameObject).name, byName, stringComparison))
			{
				return val;
			}
			Transform val2 = SearchChildRecursive(val, byName, stringComparison);
			if (val2 != null)
			{
				return val2;
			}
		}
		return null;
	}
}
