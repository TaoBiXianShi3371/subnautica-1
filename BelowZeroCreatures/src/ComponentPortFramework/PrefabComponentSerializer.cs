using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ComponentPortFramework;

public class PrefabComponentSerializer
{
	private readonly ILogger _logger;

	private readonly PrefabComponentSerializerSettings _settings;

	private static readonly Guid NullArrayEntry = new Guid(131094391, 9424, 2843, new byte[8] { 2, 127, 13, 34, 34, 11, 102, 49 });

	public PrefabComponentSerializer(ILogger logger, PrefabComponentSerializerSettings settings)
	{
		_logger = logger;
		_settings = settings;
		if (settings == null)
		{
			_settings = new PrefabComponentSerializerSettings();
		}
	}

	public JsonPrefab SavePrefabComponents(GameObject prefab)
	{
		JsonPrefab jsonPrefab = new JsonPrefab();
		Transform[] componentsInChildren = prefab.GetComponentsInChildren<Transform>(true);
		Dictionary<Guid, GameObject> dictionary = new Dictionary<Guid, GameObject>();
		Dictionary<GameObject, Guid> dictionary2 = new Dictionary<GameObject, Guid>();
		Transform[] array = componentsInChildren;
		foreach (Transform val in array)
		{
			Guid guid = Guid.NewGuid();
			dictionary.Add(guid, ((Component)val).gameObject);
			dictionary2.Add(((Component)val).gameObject, guid);
		}
		foreach (KeyValuePair<Guid, GameObject> item in dictionary)
		{
			JsonPrefab.GameObject gameObject = new JsonPrefab.GameObject();
			gameObject.id = item.Key;
			gameObject.name = ((Object)item.Value).name;
			Guid parent = Guid.Empty;
			if ((Object)(object)item.Value.transform.parent != (Object)null)
			{
				parent = SystemExtensions.GetOrDefault<GameObject, Guid>((IDictionary<GameObject, Guid>)dictionary2, ((Component)item.Value.transform.parent).gameObject, Guid.Empty);
			}
			gameObject.transform = new JsonPrefab.Transform
			{
				parent = parent,
				siblingIndex = item.Value.transform.GetSiblingIndex(),
				depth = GetDepth(item.Value.transform)
			};
			List<JsonPrefab.Component> list = new List<JsonPrefab.Component>();
			Component[] components = item.Value.GetComponents<Component>();
			foreach (Component component in components)
			{
				if (TryWriteComponentToDto(component, out var result, dictionary2))
				{
					list.Add(result);
				}
			}
			gameObject.components = list;
			jsonPrefab.gameObjects.Add(gameObject);
		}
		return jsonPrefab;
	}

	public void ReconstructComponentsOnGameObject(GameObject instance, JsonPrefab data)
	{
		Transform[] componentsInChildren = instance.GetComponentsInChildren<Transform>(true);
		Dictionary<Guid, GameObject> gameObjectById = new Dictionary<Guid, GameObject>();
		Dictionary<GameObject, Guid> idByGameObject = new Dictionary<GameObject, Guid>();
		gameObjectById.Clear();
		idByGameObject.Clear();
		JsonPrefab.GameObject goData2 = data.gameObjects.Single((JsonPrefab.GameObject go) => go.transform.parent == Guid.Empty);
		Transform transform2 = componentsInChildren.Single((Transform t) => (Object)(object)t.parent == (Object)null);
		ReconstructAssociationsRecursive(goData2, transform2);
		List<(Component, JsonPrefab.Component)> list = new List<(Component, JsonPrefab.Component)>();
		foreach (JsonPrefab.GameObject gameObject2 in data.gameObjects)
		{
			GameObject obj = gameObjectById[gameObject2.id];
			foreach (JsonPrefab.Component component in gameObject2.components)
			{
				Component val = AddComponentFromDto(obj, component);
				if ((Object)(object)val != (Object)null)
				{
					list.Add((val, component));
				}
			}
		}
		HashSet<Component> hashSet = new HashSet<Component>();
		foreach (var item2 in list)
		{
			hashSet.Add(item2.Item1);
		}
		Component[] componentsInChildren2 = instance.GetComponentsInChildren<Component>(true);
		foreach (Component val2 in componentsInChildren2)
		{
			if (!hashSet.Contains(val2) && Sn1TypeDatabase.TypeDatabase.TryGetNameForType(((object)val2).GetType(), includeUnityTypes: false, out var typeName))
			{
				list.Add((val2, new JsonPrefab.Component
				{
					type = typeName,
					serializedUnityJson = "{}"
				}));
			}
		}
		foreach (var item3 in list)
		{
			ResolveComponentReferencesAtRuntime(gameObjectById, item3.Item2, item3.Item1);
		}
		foreach (var item4 in list)
		{
			if ((Object)(object)item4.Item1 == (Object)null)
			{
				continue;
			}
			if (_settings.EnableAllComponents)
			{
				Component item = item4.Item1;
				Behaviour val3 = (Behaviour)(object)((item is Behaviour) ? item : null);
				if (val3 != null)
				{
					val3.enabled = true;
				}
			}
			if (_settings.EnableCreatureFixes)
			{
				CreatureFixUtils.FixCreatureComponentIssues(item4.Item1, _logger);
			}
		}
		void ReconstructAssociationsRecursive(JsonPrefab.GameObject goData, Transform transform, int c = 0)
		{
			c++;
			if (c > _settings.RecursionDepthLimit)
			{
				_logger.Log((LogLevel)2, "Stack overflow while reconstructing " + (object)instance);
			}
			else
			{
				gameObjectById.Add(goData.id, ((Component)transform).gameObject);
				idByGameObject.Add(((Component)transform).gameObject, goData.id);
				JsonPrefab.GameObject[] array = (from go in data.gameObjects
					where go.transform.parent == goData.id
					orderby go.transform.siblingIndex
					select go).ToArray();
				JsonPrefab.GameObject[] array2 = array;
				foreach (JsonPrefab.GameObject gameObject in array2)
				{
					Transform child = transform.GetChild(gameObject.transform.siblingIndex);
					if (((Object)child).name != gameObject.name)
					{
						_logger.Log((LogLevel)2, $"Expected '{gameObject.name}' at sibling index {gameObject.transform.siblingIndex} under child " + "'" + ((Object)transform).name + "', but instead found '" + ((Object)child).name + "'");
					}
					else
					{
						ReconstructAssociationsRecursive(gameObject, child, c);
					}
				}
			}
		}
	}

	private static int GetDepth(Transform transform)
	{
		int num = 0;
		while ((Object)(object)transform.parent != (Object)null)
		{
			transform = transform.parent;
			num++;
		}
		return num;
	}

	private bool TryWriteComponentToDto(Component component, out JsonPrefab.Component result, Dictionary<GameObject, Guid> guidByGameObject)
	{
		if (!Sn1TypeDatabase.TypeDatabase.TryGetNameForType(((object)component).GetType(), includeUnityTypes: false, out var typeName))
		{
			result = null;
			return false;
		}
		string text = JsonUtility.ToJson((object)component);
		JObject val = JObject.Parse(text);
		Dictionary<string, JsonPrefab.UnityComponentAssetReference> dictionary = (from p in val.Properties()
			where ((int)p.Value.Type == 1 && p.Value[(object)"m_FileID"] != null) || (int)p.Value.Type == 2
			select p).ToDictionary((JProperty p) => p.Name, delegate(JProperty p)
		{
			JsonPrefab.UnityComponentAssetReference result2;
			if ((int)p.Value.Type != 2)
			{
				result2 = p.Value.ToObject<JsonPrefab.UnityComponentAssetReference>();
			}
			else
			{
				JsonPrefab.UnityComponentAssetReference unityComponentAssetReference = default(JsonPrefab.UnityComponentAssetReference);
				unityComponentAssetReference.m_FileID = "ARRAY_PLACEHOLDER";
				result2 = unityComponentAssetReference;
			}
			return result2;
		});
		Dictionary<string, JsonPrefab.ComponentAssetReference> dictionary2 = new Dictionary<string, JsonPrefab.ComponentAssetReference>();
		foreach (KeyValuePair<string, JsonPrefab.UnityComponentAssetReference> item in dictionary)
		{
			if (string.IsNullOrEmpty(item.Value.m_FileID))
			{
				continue;
			}
			FieldInfo field = ((object)component).GetType().GetField(item.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				_logger.Log((LogLevel)2, "Failed to find field " + item.Key);
			}
			else if (field.FieldType == typeof(GameObject))
			{
				object value = field.GetValue(component);
				GameObject val2 = (GameObject)((value is GameObject) ? value : null);
				Guid value2;
				if (val2 != null && guidByGameObject.TryGetValue(val2, out value2))
				{
					dictionary2[item.Key] = new JsonPrefab.ComponentAssetReference
					{
						referenceType = JsonPrefab.ComponentAssetReference.Type.GameObject,
						identifier = value2.ToString()
					};
				}
			}
			else if (field.FieldType == typeof(Transform))
			{
				object value3 = field.GetValue(component);
				Transform val3 = (Transform)((value3 is Transform) ? value3 : null);
				Guid value4;
				if (val3 != null && guidByGameObject.TryGetValue(val3.gameObject, out value4))
				{
					dictionary2[item.Key] = new JsonPrefab.ComponentAssetReference
					{
						referenceType = JsonPrefab.ComponentAssetReference.Type.Transform,
						identifier = value4.ToString()
					};
				}
			}
			else if (field.FieldType == typeof(Transform[]))
			{
				object value5 = field.GetValue(component);
				if (!(value5 is Transform[] array))
				{
					continue;
				}
				string text2 = "";
				for (int i = 0; i < array.Length; i++)
				{
					text2 = ((!guidByGameObject.TryGetValue(((Component)array[i]).gameObject, out var value6)) ? (text2 + NullArrayEntry.ToString()) : (text2 + value6.ToString()));
					if (i < array.Length - 1)
					{
						text2 += "::";
					}
				}
				dictionary2[item.Key] = new JsonPrefab.ComponentAssetReference
				{
					referenceType = JsonPrefab.ComponentAssetReference.Type.TransformArray,
					identifier = text2
				};
			}
			else if (field.FieldType == typeof(GameObject[]))
			{
				object value7 = field.GetValue(component);
				if (!(value7 is GameObject[] array2))
				{
					continue;
				}
				string text3 = "";
				for (int j = 0; j < array2.Length; j++)
				{
					text3 = ((!guidByGameObject.TryGetValue(array2[j], out var value8)) ? (text3 + NullArrayEntry.ToString()) : (text3 + value8.ToString()));
					if (j < array2.Length - 1)
					{
						text3 += "::";
					}
				}
				dictionary2[item.Key] = new JsonPrefab.ComponentAssetReference
				{
					referenceType = JsonPrefab.ComponentAssetReference.Type.GameObjectArray,
					identifier = text3
				};
			}
			else
			{
				if (!typeof(Component).IsAssignableFrom(field.FieldType))
				{
					continue;
				}
				object value9 = field.GetValue(component);
				if (value9 == null)
				{
					continue;
				}
				Component val4 = (Component)((value9 is Component) ? value9 : null);
				if (!Sn1TypeDatabase.TypeDatabase.TryGetNameForType(value9.GetType(), includeUnityTypes: true, out var typeName2))
				{
					_logger.Log((LogLevel)4, "Failed to find name for type (or substitution): " + value9.GetType());
					continue;
				}
				string identifier = $"{typeName2}::{guidByGameObject[val4.gameObject]}";
				dictionary2[item.Key] = new JsonPrefab.ComponentAssetReference
				{
					referenceType = JsonPrefab.ComponentAssetReference.Type.LocalComponent,
					identifier = identifier
				};
			}
		}
		result = new JsonPrefab.Component
		{
			type = typeName,
			serializedUnityJson = text,
			objectReferences = dictionary2
		};
		return true;
	}

	private Component AddComponentFromDto(GameObject obj, JsonPrefab.Component componentData)
	{
		if (_settings.EnableCreatureFixes)
		{
			if (componentData.type == "LiveMixin")
			{
				return null;
			}
			if (componentData.type == "CreatureUtils")
			{
				return null;
			}
			if (componentData.type == "AnimatorLink")
			{
				return null;
			}
		}
		if (_settings.SkipFmodComponents)
		{
			if (componentData.type == "FMOD_CustomEmitter")
			{
				return null;
			}
			if (componentData.type == "FMOD_StudioEventEmitter")
			{
				return null;
			}
			if (componentData.type == "FMOD_CustomLoopingEmitterWithCallback")
			{
				return null;
			}
			if (componentData.type == "FMOD_CustomLoopingEmitter")
			{
				return null;
			}
			if (componentData.type == "SoundOnDamage")
			{
				return null;
			}
		}
		if (!Sn1TypeDatabase.TypeDatabase.TryGetTypeByName(componentData.type, includeUnityTypes: false, out var type))
		{
			_logger.Log((LogLevel)2, "Failed to load component by name: " + componentData.type);
			return null;
		}
		Component val = obj.AddComponent(type);
		if (!_settings.TryPreventCrashes || (type != typeof(SkyApplier) && type != typeof(VFXController)))
		{
			JsonUtility.FromJsonOverwrite(componentData.serializedUnityJson, (object)val);
		}
		return val;
	}

	private void ResolveComponentReferencesAtRuntime(Dictionary<Guid, GameObject> gameObjectsByGuid, JsonPrefab.Component componentData, Component component)
	{
		if (componentData.objectReferences == null)
		{
			return;
		}
		foreach (KeyValuePair<string, JsonPrefab.ComponentAssetReference> objectReference in componentData.objectReferences)
		{
			string key = objectReference.Key;
			FieldInfo field = ((object)component).GetType().GetField(key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				continue;
			}
			switch (objectReference.Value.referenceType)
			{
			case JsonPrefab.ComponentAssetReference.Type.GameObject:
			{
				Guid guid = Guid.Parse(objectReference.Value.identifier);
				if (gameObjectsByGuid.TryGetValue(guid, out var value))
				{
					field.SetValue(component, value);
				}
				else
				{
					ILogger logger = _logger;
					Guid guid2 = guid;
					logger.Log((LogLevel)2, "Failed to find GameObject of ID " + guid2.ToString());
				}
				break;
			}
			case JsonPrefab.ComponentAssetReference.Type.Transform:
			{
				Guid guid5 = Guid.Parse(objectReference.Value.identifier);
				if (gameObjectsByGuid.TryGetValue(guid5, out var value4))
				{
					Transform transform = value4.transform;
					field.SetValue(component, transform);
				}
				else
				{
					ILogger logger4 = _logger;
					Guid guid2 = guid5;
					logger4.Log((LogLevel)4, "Failed to find Transform of ID " + guid2.ToString());
				}
				break;
			}
			case JsonPrefab.ComponentAssetReference.Type.TransformArray:
			{
				string[] array2 = objectReference.Value.identifier.Split(new string[1] { "::" }, StringSplitOptions.RemoveEmptyEntries);
				Transform[] array3 = (Transform[])(object)new Transform[array2.Length];
				for (int i = 0; i < array3.Length; i++)
				{
					Guid guid3 = Guid.Parse(array2[i]);
					if (!(guid3 == NullArrayEntry))
					{
						if (gameObjectsByGuid.TryGetValue(guid3, out var value2))
						{
							array3[i] = value2.transform;
						}
						else
						{
							ILogger logger2 = _logger;
							Guid guid2 = guid3;
							logger2.Log((LogLevel)4, "Failed to find Transform of ID " + guid2.ToString());
						}
					}
				}
				field.SetValue(component, array3);
				break;
			}
			case JsonPrefab.ComponentAssetReference.Type.GameObjectArray:
			{
				string[] array4 = objectReference.Value.identifier.Split(new string[1] { "::" }, StringSplitOptions.RemoveEmptyEntries);
				GameObject[] array5 = (GameObject[])(object)new GameObject[array4.Length];
				for (int j = 0; j < array5.Length; j++)
				{
					Guid guid4 = Guid.Parse(array4[j]);
					if (!(guid4 == NullArrayEntry))
					{
						if (gameObjectsByGuid.TryGetValue(guid4, out var value3))
						{
							array5[j] = value3;
						}
						else
						{
							ILogger logger3 = _logger;
							Guid guid2 = guid4;
							logger3.Log((LogLevel)4, "Failed to find GameObject of ID " + guid2.ToString());
						}
					}
				}
				field.SetValue(component, array5);
				break;
			}
			case JsonPrefab.ComponentAssetReference.Type.LocalComponent:
			{
				string[] array = objectReference.Value.identifier.Split(new string[1] { "::" }, StringSplitOptions.None);
				if (!Sn1TypeDatabase.TypeDatabase.TryGetTypeByName(array[0], includeUnityTypes: true, out var type))
				{
					_logger.Log((LogLevel)4, "Could not find type by name " + array[0]);
					break;
				}
				Guid key2 = Guid.Parse(array[1]);
				GameObject val = gameObjectsByGuid[key2];
				Component component2 = val.GetComponent(type);
				field.SetValue(component, component2);
				break;
			}
			default:
				throw new ArgumentException("Unexpected reference type: " + objectReference.Value.referenceType);
			}
		}
	}
}
