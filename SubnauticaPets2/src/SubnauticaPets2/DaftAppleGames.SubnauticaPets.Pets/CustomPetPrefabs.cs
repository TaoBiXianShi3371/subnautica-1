using System.Reflection;
using Nautilus.Assets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal static class CustomPetPrefabs
{
	internal static class CatPetPrefab
	{
		internal static PrefabInfo Info;

		private const string ClassId = "CatPet";

		private const string PrefabAssetName = "PetCat.prefab";

		private const string IconTextureAssetName = "CatIcon_Small.png";

		private const string AudioAssetName = "CatMeow.wav";

		internal static void Register()
		{
			PrefabInfo val = PrefabInfo.WithTechType("CatPet", (string)null, (string)null, "English", true, (Assembly)null);
			Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("CatIcon_Small.png", activeState: true);
			Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
			PetPrefabConfigUtils.RegisterCustomPet(Info, "CatPet", "PetCat.prefab", "CatMeow.wav", Info.TechType, (TechType)0);
		}
	}

	internal static class DogPetPrefab
	{
		internal static PrefabInfo Info;

		private const string ClassId = "DogPet";

		private const string PrefabAssetName = "PetDog.prefab";

		private const string IconTextureAssetName = "DogIcon_Small.png";

		private const string AudioAssetName = "DogBark.wav";

		internal static void Register()
		{
			PrefabInfo val = PrefabInfo.WithTechType("DogPet", (string)null, (string)null, "English", true, (Assembly)null);
			Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("DogIcon_Small.png", activeState: true);
			Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
			PetPrefabConfigUtils.RegisterCustomPet(Info, "DogPet", "PetDog.prefab", "DogBark.wav", Info.TechType, (TechType)0);
		}
	}

	internal static class RabbitPetPrefab
	{
		internal static PrefabInfo Info;

		private const string ClassId = "RabbitPet";

		private const string PrefabAssetName = "PetRabbit.prefab";

		private const string IconTextureAssetName = "RabbitIcon_Small.png";

		private const string AudioAssetName = "RabbitSqueak.wav";

		internal static void Register()
		{
			PrefabInfo val = PrefabInfo.WithTechType("RabbitPet", (string)null, (string)null, "English", true, (Assembly)null);
			Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("RabbitIcon_Small.png", activeState: true);
			Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
			PetPrefabConfigUtils.RegisterCustomPet(Info, "RabbitPet", "PetRabbit.prefab", "RabbitSqueak.wav", Info.TechType, (TechType)0);
		}
	}

	internal static class SealPetPrefab
	{
		internal static PrefabInfo Info;

		private const string ClassId = "SealPet";

		private const string PrefabAssetName = "PetSeal.prefab";

		private const string IconTextureAssetName = "SealIcon_Small.png";

		private const string AudioAssetName = "SealBark.wav";

		internal static void Register()
		{
			PrefabInfo val = PrefabInfo.WithTechType("SealPet", (string)null, (string)null, "English", true, (Assembly)null);
			Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("SealIcon_Small.png", activeState: true);
			Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
			PetPrefabConfigUtils.RegisterCustomPet(Info, "SealPet", "PetSeal.prefab", "SealBark.wav", Info.TechType, (TechType)0);
		}
	}

	internal static class WalrusPetPrefab
	{
		internal static PrefabInfo Info;

		private const string ClassId = "WalrusPet";

		private const string PrefabAssetName = "PetWalrus.prefab";

		private const string IconTextureAssetName = "WalrusIcon_Small.png";

		private const string AudioAssetName = "WalrusSound.wav";

		internal static void Register()
		{
			PrefabInfo val = PrefabInfo.WithTechType("WalrusPet", (string)null, (string)null, "English", true, (Assembly)null);
			Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("WalrusIcon_Small.png", activeState: true);
			Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
			PetPrefabConfigUtils.RegisterCustomPet(Info, "WalrusPet", "PetWalrus.prefab", "WalrusSound.wav", Info.TechType, (TechType)0);
		}
	}

	internal static class FoxPetPrefab
	{
		internal static PrefabInfo Info;

		private const string ClassId = "FoxPet";

		private const string PrefabAssetName = "PetFox.prefab";

		private const string IconTextureAssetName = "FoxIcon_Small.png";

		private const string AudioAssetName = "FoxSound.wav";

		internal static void Register()
		{
			PrefabInfo val = PrefabInfo.WithTechType("FoxPet", (string)null, (string)null, "English", true, (Assembly)null);
			Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("FoxIcon_Small.png", activeState: true);
			Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
			PetPrefabConfigUtils.RegisterCustomPet(Info, "FoxPet", "PetFox.prefab", "FoxSound.wav", Info.TechType, (TechType)0);
		}
	}

	internal static void RegisterAll()
	{
		CatPetPrefab.Register();
		DogPetPrefab.Register();
		RabbitPetPrefab.Register();
		SealPetPrefab.Register();
		WalrusPetPrefab.Register();
		FoxPetPrefab.Register();
	}
}
