using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace DrillTool;

internal class BetterStringEnumConverter : StringEnumConverter
{
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (!objectType.IsEnum)
        {
            return existingValue;
        }

        return ParseEnum(objectType, reader.Value?.ToString());
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        string text = value.ToString();
        writer.WriteValue(text);
    }

    private static object ParseEnum(Type type, string value)
    {
        if (!type.IsEnum)
        {
            throw new ArgumentException("Type argument must be an enum!");
        }

        List<FieldInfo> declaredFields = AccessTools.GetDeclaredFields(type);
        FieldInfo match = declaredFields.FirstOrDefault(f => f.Name.Equals(value, StringComparison.InvariantCultureIgnoreCase));
        return (match ?? declaredFields[0]).GetValue(type);
    }
}
