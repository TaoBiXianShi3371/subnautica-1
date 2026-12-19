using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Fmod5Sharp.Util;

[JsonSerializable(typeof(Dictionary<uint, FmodVorbisData>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.13.7005")]
internal class Fmod5SharpJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<byte[]>? _ByteArray;

	private JsonTypeInfo<FmodVorbisData>? _FmodVorbisData;

	private JsonTypeInfo<Dictionary<uint, FmodVorbisData>>? _DictionaryUInt32FmodVorbisData;

	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<uint>? _UInt32;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions();

	private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private static readonly JsonEncodedText PropName_headerBytes = JsonEncodedText.Encode("headerBytes", (JavaScriptEncoder)null);

	private static readonly JsonEncodedText PropName_seekBit = JsonEncodedText.Encode("seekBit", (JavaScriptEncoder)null);

	public JsonTypeInfo<byte[]> ByteArray => _ByteArray ?? (_ByteArray = (JsonTypeInfo<byte[]>)(object)((JsonSerializerContext)this).Options.GetTypeInfo(typeof(byte[])));

	public JsonTypeInfo<FmodVorbisData> FmodVorbisData => _FmodVorbisData ?? (_FmodVorbisData = (JsonTypeInfo<FmodVorbisData>)(object)((JsonSerializerContext)this).Options.GetTypeInfo(typeof(FmodVorbisData)));

	public JsonTypeInfo<Dictionary<uint, FmodVorbisData>> DictionaryUInt32FmodVorbisData => _DictionaryUInt32FmodVorbisData ?? (_DictionaryUInt32FmodVorbisData = (JsonTypeInfo<Dictionary<uint, FmodVorbisData>>)(object)((JsonSerializerContext)this).Options.GetTypeInfo(typeof(Dictionary<uint, FmodVorbisData>)));

	public JsonTypeInfo<int> Int32 => _Int32 ?? (_Int32 = (JsonTypeInfo<int>)(object)((JsonSerializerContext)this).Options.GetTypeInfo(typeof(int)));

	public JsonTypeInfo<uint> UInt32 => _UInt32 ?? (_UInt32 = (JsonTypeInfo<uint>)(object)((JsonSerializerContext)this).Options.GetTypeInfo(typeof(uint)));

	public static Fmod5SharpJsonContext Default { get; } = new Fmod5SharpJsonContext(new JsonSerializerOptions(s_defaultOptions));


	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;


	private JsonTypeInfo<byte[]> Create_ByteArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter<byte[]>(options, out JsonTypeInfo<byte[]> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<byte[]>(options, (JsonConverter)(object)JsonMetadataServices.ByteArrayConverter);
		}
		((JsonTypeInfo)jsonTypeInfo).OriginatingResolver = (IJsonTypeInfoResolver)(object)this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<FmodVorbisData> Create_FmodVorbisData(JsonSerializerOptions options)
	{
		JsonSerializerOptions options2 = options;
		if (!TryGetTypeInfoForRuntimeCustomConverter<FmodVorbisData>(options2, out JsonTypeInfo<FmodVorbisData> jsonTypeInfo))
		{
			JsonObjectInfoValues<FmodVorbisData> val = new JsonObjectInfoValues<FmodVorbisData>
			{
				ObjectCreator = (Func<FmodVorbisData>)null,
				ObjectWithParameterizedConstructorCreator = (Func<object[], FmodVorbisData>)((object[] args) => new FmodVorbisData((byte[])args[0], (int)args[1])),
				PropertyMetadataInitializer = (Func<JsonSerializerContext, JsonPropertyInfo[]>)((JsonSerializerContext _) => FmodVorbisDataPropInit(options2)),
				ConstructorParameterMetadataInitializer = (Func<JsonParameterInfoValues[]>)FmodVorbisDataCtorParamInit,
				ConstructorAttributeProviderFactory = (Func<ICustomAttributeProvider>)(() => typeof(FmodVorbisData).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(byte[]),
				typeof(int)
			}, null)),
				SerializeHandler = (Action<Utf8JsonWriter, FmodVorbisData>)FmodVorbisDataSerializeHandler
			};

			JsonObjectInfoValues<FmodVorbisData> val2 = val;
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo<FmodVorbisData>(options2, val2);
			((JsonTypeInfo)jsonTypeInfo).NumberHandling = null;
		}
		((JsonTypeInfo)jsonTypeInfo).OriginatingResolver = (IJsonTypeInfoResolver)(object)this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] FmodVorbisDataPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = (JsonPropertyInfo[])(object)new JsonPropertyInfo[2];
		JsonPropertyInfoValues<byte[]> val = new JsonPropertyInfoValues<byte[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(FmodVorbisData),
			Converter = (JsonConverter<byte[]>)null,
			Getter = (Func<object, byte[]>)((object obj) => ((FmodVorbisData)obj).HeaderBytes),
			Setter = (Action<object, byte[]>)delegate(object obj, byte[]? value)
		{
			((FmodVorbisData)obj).HeaderBytes = value;
		},
			IgnoreCondition = (JsonIgnoreCondition?)null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = (JsonNumberHandling?)null,
			PropertyName = "HeaderBytes",
			JsonPropertyName = "headerBytes",
			AttributeProviderFactory = (Func<ICustomAttributeProvider>)(() => typeof(FmodVorbisData).GetProperty("HeaderBytes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(byte[]), Array.Empty<Type>(), null))
		};

		JsonPropertyInfoValues<byte[]> val2 = val;
		array[0] = JsonMetadataServices.CreatePropertyInfo<byte[]>(options, val2);
		array[0].IsGetNullable = false;
		array[0].IsSetNullable = false;
		JsonPropertyInfoValues<int> val3 = new JsonPropertyInfoValues<int>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(FmodVorbisData),
			Converter = (JsonConverter<int>)null,
			Getter = (Func<object, int>)((object obj) => ((FmodVorbisData)obj).SeekBit),
			Setter = (Action<object, int>)delegate(object obj, int value)
		{
			((FmodVorbisData)obj).SeekBit = value;
		},
			IgnoreCondition = (JsonIgnoreCondition?)null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = (JsonNumberHandling?)null,
			PropertyName = "SeekBit",
			JsonPropertyName = "seekBit",
			AttributeProviderFactory = (Func<ICustomAttributeProvider>)(() => typeof(FmodVorbisData).GetProperty("SeekBit", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null))
		};

		JsonPropertyInfoValues<int> val4 = val3;
		array[1] = JsonMetadataServices.CreatePropertyInfo<int>(options, val4);
		return array;
	}

	private void FmodVorbisDataSerializeHandler(Utf8JsonWriter writer, FmodVorbisData? value)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteBase64String(PropName_headerBytes, (System.ReadOnlySpan<byte>)(value.HeaderBytes));
		writer.WriteNumber(PropName_seekBit, value.SeekBit);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] FmodVorbisDataCtorParamInit()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		JsonParameterInfoValues[] array = new JsonParameterInfoValues[2];
		JsonParameterInfoValues val = new JsonParameterInfoValues
		{
			Name = "headerBytes",
			ParameterType = typeof(byte[]),
			Position = 0,
			HasDefaultValue = false,
			DefaultValue = (object)null,
			IsNullable = false
		};

		array[0] = val;
		val = new JsonParameterInfoValues
		{
			Name = "seekBit",
			ParameterType = typeof(int),
			Position = 1,
			HasDefaultValue = false,
			DefaultValue = (object)null,
			IsNullable = false
		};
		array[1] = val;
		return (JsonParameterInfoValues[])(object)array;
	}

	private JsonTypeInfo<Dictionary<uint, FmodVorbisData>> Create_DictionaryUInt32FmodVorbisData(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter<Dictionary<uint, FmodVorbisData>>(options, out JsonTypeInfo<Dictionary<uint, FmodVorbisData>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<Dictionary<uint, FmodVorbisData>> obj = new JsonCollectionInfoValues<Dictionary<uint, FmodVorbisData>>
			{
				ObjectCreator = (Func<Dictionary<uint, FmodVorbisData>>)(() => new Dictionary<uint, FmodVorbisData>()),
				SerializeHandler = (Action<Utf8JsonWriter, Dictionary<uint, FmodVorbisData>>)null
			};

			JsonCollectionInfoValues<Dictionary<uint, FmodVorbisData>> val = obj;
			jsonTypeInfo = JsonMetadataServices.CreateDictionaryInfo<Dictionary<uint, FmodVorbisData>, uint, FmodVorbisData>(options, val);
			((JsonTypeInfo)jsonTypeInfo).NumberHandling = null;
		}
		((JsonTypeInfo)jsonTypeInfo).OriginatingResolver = (IJsonTypeInfoResolver)(object)this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter<int>(options, out JsonTypeInfo<int> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, (JsonConverter)(object)JsonMetadataServices.Int32Converter);
		}
		((JsonTypeInfo)jsonTypeInfo).OriginatingResolver = (IJsonTypeInfoResolver)(object)this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<uint> Create_UInt32(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter<uint>(options, out JsonTypeInfo<uint> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<uint>(options, (JsonConverter)(object)JsonMetadataServices.UInt32Converter);
		}
		((JsonTypeInfo)jsonTypeInfo).OriginatingResolver = (IJsonTypeInfoResolver)(object)this;
		return jsonTypeInfo;
	}

	public Fmod5SharpJsonContext()
		: base((JsonSerializerOptions)null)
	{
	}

	public Fmod5SharpJsonContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter runtimeConverterForType = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (runtimeConverterForType != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, runtimeConverterForType);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter val = options.Converters[i];
			if (val != null && val.CanConvert(type))
			{
				return ExpandConverter(type, val, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{((object)converter).GetType()}' is not compatible with the type '{type}'.");
		}
		JsonConverterFactory val = (JsonConverterFactory)(object)((converter is JsonConverterFactory) ? converter : null);
		if (val != null)
		{
			converter = val.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{((object)val).GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		JsonTypeInfo result = default(JsonTypeInfo);
		((JsonSerializerContext)this).Options.TryGetTypeInfo(type, out result);
		return result;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(byte[]))
		{
			return (JsonTypeInfo?)(object)Create_ByteArray(options);
		}
		if (type == typeof(FmodVorbisData))
		{
			return (JsonTypeInfo?)(object)Create_FmodVorbisData(options);
		}
		if (type == typeof(Dictionary<uint, FmodVorbisData>))
		{
			return (JsonTypeInfo?)(object)Create_DictionaryUInt32FmodVorbisData(options);
		}
		if (type == typeof(int))
		{
			return (JsonTypeInfo?)(object)Create_Int32(options);
		}
		if (type == typeof(uint))
		{
			return (JsonTypeInfo?)(object)Create_UInt32(options);
		}
		return null;
	}
}
