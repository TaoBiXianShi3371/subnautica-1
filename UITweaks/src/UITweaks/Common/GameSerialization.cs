using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Common.GameSerialization
{
	internal static class SaveLoad
	{
		class SaveContractResolver : DefaultContractResolver
		{
			// serialize fields only (including private and readonly, except static and [NonSerialized])
			protected override List<MemberInfo> GetSerializableMembers(Type objectType)
			{
				var fields = objectType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				var result = new List<MemberInfo>();

				foreach (var field in fields)
					if (!field.IsStatic && !field.IsDefined(typeof(NonSerializedAttribute), false))
						result.Add(field);

				return result;
			}

			protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
			{
				var property = base.CreateProperty(member, memberSerialization);
				property.Writable = property.Readable = true;
				return property;
			}
		}

		static readonly JsonSerializerSettings srzSettings = new()
		{
			Formatting = Formatting.None,
			ContractResolver = new SaveContractResolver()
		};

		public static void save<T>(string id, T saveData)
		{
			try
			{
				File.WriteAllText(getPath(id), JsonConvert.SerializeObject(saveData, srzSettings));
			}
			catch (Exception e) { Log.msg(e, "SaveLoad.save"); }
		}

		public static T load<T>(string id)
		{
			try
			{
				string filePath = getPath(id);
				return File.Exists(filePath) ? JsonConvert.DeserializeObject<T>(File.ReadAllText(filePath), srzSettings) : default;
			}
			catch (Exception e)
			{
				Log.msg(e, "SaveLoad.load");
				return default;
			}
		}

		static string getPath(string id) => Path.Combine(Paths.savesPath, id + ".json");
	}

	internal class SaveLoadHelper
	{
		bool handledLoad, handledSave;
		readonly Action onLoad, onSave;

		public SaveLoadHelper(Action onLoad, Action onSave)
		{
			this.onLoad = onLoad;
			this.onSave = onSave;
		}

		public void update()
		{
			if (!SaveLoadManager.main)
				return;

			if (onLoad != null)
			{
				if (SaveLoadManager.main.isLoading && !handledLoad)
				{
					handledLoad = true;
					UnityHelper.startCoroutine(_load());
				}

				IEnumerator _load()
				{
					// wait while files are copied from the save slot to the temporary path
					yield return new WaitWhile(() => SaveLoadManager.main && SaveLoadManager.main.isLoading);

					if (!SaveLoadManager.GetTemporarySavePath().isNullOrEmpty())
						onLoad();

					handledLoad = false;
				}
			}

			if (onSave != null)
			{
				if (!SaveLoadManager.main.isSaving)
				{
					handledSave = false;
				}
				else if (!handledSave)
				{
					handledSave = true;
					onSave();
				}
			}
		}
	}
}
