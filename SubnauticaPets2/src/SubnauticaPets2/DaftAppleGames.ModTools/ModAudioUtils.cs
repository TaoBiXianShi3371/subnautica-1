using System;
using System.Reflection;
using FMOD;
using FMOD.Studio;
using Nautilus.Extensions;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.ModTools;

internal class ModAudioUtils
{
	public static void ConfigureEmitter(FMOD_CustomEmitter emitter, FMODAsset fmodAsset, ModLog modLog)
	{
		modLog.LogDebug("Configuring FMOD emitter: " + ((Object)((Component)emitter).gameObject).name);
		emitter.SetAsset(fmodAsset);
		modLog.LogDebug("Configured emitter done!");
	}

	public static void RegisterSound(string clipName, string bus, ModAssetBundleUtils assetBundleUtils, ModLog modLog, float minDistance = 10f, float maxDistance = 200f, float fadeDuration = 0f, bool loop = false)
	{
		modLog.LogDebug("Registering new sound clip: " + clipName);
		MODE val = (MODE)((maxDistance >= 0f) ? 4210704 : 16392);
		val = (MODE)(loop ? ((int)val | 2) : (int)val);
		Object objectFromAssetBundle = assetBundleUtils.GetObjectFromAssetBundle<AudioClip>(clipName, activeState: true);
		Sound val2 = AudioUtils.CreateSound((AudioClip)(object)((objectFromAssetBundle is AudioClip) ? objectFromAssetBundle : null), val);
		if (maxDistance >= 0f)
		{
			val2.set3DMinMaxDistance(minDistance, maxDistance);
		}
		if (fadeDuration > 0f)
		{
			FModExtensions.AddFadeOut(val2, fadeDuration);
		}
		if (loop)
		{
			uint num = default(uint);
			val2.getLength(out num, (TIMEUNIT)2);
			modLog.LogDebug($"Sound length: {num}");
			val2.setLoopPoints(0u, (TIMEUNIT)2, num, (TIMEUNIT)16);
		}
		MODE val3 = default(MODE);
		val2.getMode(out val3);
		uint num2 = default(uint);
		uint num3 = default(uint);
		val2.getLoopPoints(out num2, (TIMEUNIT)16, out num3, (TIMEUNIT)16);
		modLog.LogDebug($"Sound mode after loop: {val3}. Loop start: {num2}, Loop end: {num3}");
		CustomSoundHandler.RegisterCustomSound(clipName, val2, bus);
		modLog.LogDebug("Register clip done!");
	}

	public static void SetEmitterVolume(FMOD_CustomEmitter emitter, float volume, ModLog modLog)
	{
		modLog.LogDebug($"Setting volume on emitter: {((Object)((Component)emitter).gameObject).name} to {volume}");
		EventInstance eventInstance = (EventInstance)typeof(FMOD_CustomEmitter).GetField("evt", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(emitter);
		eventInstance.getDescription(out EventDescription val);
		val.createInstance(out EventInstance val2);
		val2.setVolume(volume);
		val2.start();
	}

	public static void DumpEmitterFields(FMOD_CustomEmitter emitter, ModLog modLog)
	{
		Type type = ((object)emitter).GetType();
		modLog.LogDebug("Emitter type: " + type.FullName);
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			try
			{
				object value = fieldInfo.GetValue(emitter);
				if (value == null)
				{
					modLog.LogDebug(fieldInfo.Name + " = null");
				}
				else
				{
					modLog.LogDebug($"{fieldInfo.Name} ({fieldInfo.FieldType.Name}) = {value}");
				}
			}
			catch (Exception ex)
			{
				modLog.LogDebug("Couldn't read field " + fieldInfo.Name + ": " + ex.Message);
			}
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			try
			{
				object value2 = propertyInfo.GetValue(emitter, null);
				if (value2 == null)
				{
					modLog.LogDebug(propertyInfo.Name + " = null");
				}
				else
				{
					modLog.LogDebug($"PROP {propertyInfo.Name} ({propertyInfo.PropertyType.Name}) = {value2}");
				}
			}
			catch
			{
			}
		}
	}
}
