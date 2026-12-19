using System;
using System.Collections.Generic;
using Nautilus.Handlers;
using Nautilus.Json;
using UnityEngine;

namespace ForcefieldHatches;

internal static class ForcefieldRegistry
{
	private static ForcefieldHatchSaveData data;

	private static readonly HashSet<string> faces = new HashSet<string>();

	public static bool Loaded { get; private set; }

	public static void Init()
	{
		data = SaveDataHandler.RegisterSaveDataCache<ForcefieldHatchSaveData>();
		ForcefieldHatchSaveData forcefieldHatchSaveData = data;
		forcefieldHatchSaveData.OnStartedLoading = (EventHandler<JsonFileEventArgs>)Delegate.Combine(forcefieldHatchSaveData.OnStartedLoading, (EventHandler<JsonFileEventArgs>)delegate
		{
			Loaded = false;
			faces.Clear();
		});
		ForcefieldHatchSaveData forcefieldHatchSaveData2 = data;
		forcefieldHatchSaveData2.OnFinishedLoading = (EventHandler<JsonFileEventArgs>)Delegate.Combine(forcefieldHatchSaveData2.OnFinishedLoading, (EventHandler<JsonFileEventArgs>)delegate
		{
			faces.Clear();
			if (data.Faces != null)
			{
				foreach (string face in data.Faces)
				{
					faces.Add(face);
				}
			}
			Loaded = true;
			Plugin.Log.LogInfo($"Loaded {faces.Count} forcefield hatch face(s) for this save.");
		});
		ForcefieldHatchSaveData forcefieldHatchSaveData3 = data;
		forcefieldHatchSaveData3.OnStartedSaving = (EventHandler<JsonFileEventArgs>)Delegate.Combine(forcefieldHatchSaveData3.OnStartedSaving, (EventHandler<JsonFileEventArgs>)delegate
		{
			data.Faces = new List<string>(faces);
		});
	}

	private static string BaseId(Base b)
	{
		UniqueIdentifier uniqueIdentifier = ((b != null) ? b.GetComponent<UniqueIdentifier>() : null);
		if (!(uniqueIdentifier != null))
		{
			return null;
		}
		return uniqueIdentifier.Id;
	}

	private static string Key(string baseId, Base.Face anchoredFace)
	{
		return $"{baseId}|{anchoredFace.cell.x},{anchoredFace.cell.y},{anchoredFace.cell.z}|{(int)anchoredFace.direction}";
	}

	public static void Set(Base b, Base.Face anchoredFace, bool forcefield)
	{
		string text = BaseId(b);
		if (text != null)
		{
			string item = Key(text, anchoredFace);
			string item2 = Key(text, Base.GetAdjacentFace(anchoredFace));
			if (forcefield)
			{
				faces.Add(item);
			}
			else
			{
				faces.Remove(item);
				faces.Remove(item2);
			}
			if (data != null)
			{
				data.Faces = new List<string>(faces);
			}
		}
	}

	public static bool IsForcefield(Component hatch)
	{
		Base componentInParent = hatch.GetComponentInParent<Base>();
		string text = BaseId(componentInParent);
		if (text == null)
		{
			return false;
		}
		Base.Face? face = null;
		Transform transform = hatch.transform;
		while (transform != null && !face.HasValue)
		{
			BaseDeconstructable component = transform.GetComponent<BaseDeconstructable>();
			if (component != null && component.face.HasValue)
			{
				face = component.face;
			}
			transform = transform.parent;
		}
		if (!face.HasValue)
		{
			return false;
		}
		Base.Face face2 = new Base.Face(face.Value.cell - componentInParent.GetAnchor(), face.Value.direction);
		if (!faces.Contains(Key(text, face2)))
		{
			return faces.Contains(Key(text, Base.GetAdjacentFace(face2)));
		}
		return true;
	}
}
