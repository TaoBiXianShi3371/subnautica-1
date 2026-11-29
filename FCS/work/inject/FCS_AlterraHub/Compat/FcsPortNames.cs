using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Optional friendly names for drone ports. Keys are the UnitID shown in the
/// destination dialog (for example DPP001); values come from
/// Configurations/port-names.json so players can rename pads without a rebuild.
/// </summary>
public static class FcsPortNames
{
    private static Dictionary<string, string> _names;

    public static void Set(string unitId, string name)
    {
        if (string.IsNullOrEmpty(unitId) || string.IsNullOrWhiteSpace(name)) return;
        if (_names == null) Load();
        _names[unitId] = name.Trim();
        Save(unitId, name.Trim());
    }

    private static void Save(string unitId, string name)
    {
        try
        {
            string path = System.IO.Path.Combine(
                FCS_AlterraHub.Configuration.Mod.GetModDirectory(), "Configurations", "port-names.json");
            Newtonsoft.Json.Linq.JObject root;
            if (System.IO.File.Exists(path))
                root = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(path));
            else
                root = new Newtonsoft.Json.Linq.JObject();
            if (root["_readme"] == null)
                root["_readme"] = "Drone port names: key = UnitID shown in the destination list, value = display name.";
            root[unitId] = name;
            System.IO.File.WriteAllText(path, root.ToString());
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] port-names.json write failed: " + ex.Message);
        }
    }

    public static string Get(string unitId)
    {
        if (string.IsNullOrEmpty(unitId)) return null;
        if (_names == null) Load();
        return _names.TryGetValue(unitId, out string name) && !string.IsNullOrEmpty(name)
            ? name : null;
    }

    private static void Load()
    {
        _names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            string path = System.IO.Path.Combine(
                FCS_AlterraHub.Configuration.Mod.GetModDirectory(), "Configurations", "port-names.json");
            if (!System.IO.File.Exists(path)) return;
            var root = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(path));
            foreach (var pair in root)
            {
                if (pair.Key.StartsWith("_")) continue;
                string value = pair.Value?.ToString();
                if (!string.IsNullOrEmpty(value)) _names[pair.Key] = value;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] port-names.json read failed: " + ex.Message);
        }
    }
}
