using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;

namespace ComponentPortFramework;

public class Sn1TypeDatabase
{
	private static Dictionary<string, Type> _types = new Dictionary<string, Type>();

	private static Dictionary<Type, string> _typeNames = new Dictionary<Type, string>();

	private static Dictionary<string, Type> _unityTypes = new Dictionary<string, Type>();

	private static Dictionary<Type, string> _unityTypeNames = new Dictionary<Type, string>();

	private static readonly List<string> AllUnityAssemblies = new List<string> { "UnityEngine.CoreModule", "UnityEngine.PhysicsModule", "UnityEngine.ParticleSystemModule", "UnityEngine.UIModule", "UnityEngine.UIElementsModule", "UnityEngine.VFXModule", "UnityEngine.AnimationModule" };

	internal static Sn1TypeDatabase TypeDatabase { get; } = new Sn1TypeDatabase();


	public static void Initialize(ILogger logger)
	{
		string name = "ComponentPortFramework.SN1Classes";
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
		using StreamReader streamReader = new StreamReader(stream);
		string text = streamReader.ReadToEnd();
		TypeDatabase.InitializeInternal(text.Split('\n'), logger);
	}

	private void InitializeInternal(string[] types, ILogger logger)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		Assembly assembly = assemblies.First((Assembly asm) => asm.GetName().Name == "Assembly-CSharp");
		Assembly assembly2 = assemblies.First((Assembly asm) => asm.GetName().Name == "Assembly-CSharp-firstpass");
		foreach (string text in types)
		{
			string text2 = text.Trim();
			Type type = assembly.GetType(text2);
			if (type == null)
			{
				type = assembly2.GetType(text2);
				if (type == null)
				{
					logger.Log((LogLevel)4, "Failed to find type by name: " + text2);
					continue;
				}
			}
			_types[text2] = type;
			_typeNames[type] = text2;
		}
		Assembly[] array = assemblies;
		foreach (Assembly assembly3 in array)
		{
			string name = assembly3.GetName().Name;
			bool flag = false;
			foreach (string allUnityAssembly in AllUnityAssemblies)
			{
				if (allUnityAssembly.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Type[] types2 = assembly3.GetTypes();
				foreach (Type type2 in types2)
				{
					string name2 = type2.Name;
					_unityTypes[name2] = type2;
					_unityTypeNames[type2] = name2;
				}
			}
		}
	}

	public bool TryGetTypeByName(string name, bool includeUnityTypes, out Type type)
	{
		if (includeUnityTypes && _unityTypes.TryGetValue(name, out type))
		{
			return true;
		}
		if (name == "DropTool")
		{
			type = typeof(LazyDropToolFix);
			return true;
		}
		return _types.TryGetValue(name, out type);
	}

	public bool TryGetNameForType(Type type, bool includeUnityTypes, out string typeName)
	{
		if (includeUnityTypes && _unityTypeNames.TryGetValue(type, out typeName))
		{
			return true;
		}
		if (_typeNames.TryGetValue(type, out typeName))
		{
			return true;
		}
		return false;
	}
}
