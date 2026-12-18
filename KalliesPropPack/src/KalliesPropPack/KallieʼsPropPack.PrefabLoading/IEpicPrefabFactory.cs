using System.Collections;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace KallieʼsPropPack.PrefabLoading;

public interface IEpicPrefabFactory
{
	MaterialModifier[] MaterialModifiers { get; }

	IEnumerator BuildVariant(GameObject prefab, LoadedPrefabRegistrationData.Parameter[] parameters);
}
