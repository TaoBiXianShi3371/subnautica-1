using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EasyCraft
{
    public class Settings
    {
        /// <summary>Automatically craft missing ingredients when a nearby fabricator can make them.</summary>
        public bool autoCraft = true;

        /// <summary>Which lockers count as "nearby" when pulling ingredients.</summary>
        public NeighboringStorage useStorage = NeighboringStorage.Range100;

        /// <summary>Where leftover ingredients from a sub-craft go.</summary>
        public ReturnSurplus returnSurplus = ReturnSurplus.Inventory;

        /// <summary>TechType names (case sensitive) that must never be auto-crafted.</summary>
        public List<string> disableAutoCraftRecipes = new List<string>();

        /// <summary>Resolved form of <see cref="disableAutoCraftRecipes"/>, shared with the crafting checks.</summary>
        internal static readonly List<TechType> DisabledRecipes = new List<TechType>();

        private static string FilePath => Path.Combine(Main.Dir, "settings.json");

        public void Save()
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(this, true));
        }

        public void Load()
        {
            var loaded = new Settings();
            string path = FilePath;
            if (File.Exists(path))
            {
                try
                {
                    loaded = JsonUtility.FromJson<Settings>(File.ReadAllText(path));
                }
                catch (Exception ex)
                {
                    QMod.Log.LogError(ex);
                    loaded = new Settings();
                    loaded.Save();
                }
            }

            // Other mods may drop an "easycraft.json" next to their own DLL to opt specific
            // recipes out of auto-crafting. Merge every one of them into our list.
            foreach (string dir in Directory.GetDirectories(Main.ModsDir))
            {
                if (dir == Main.Dir)
                {
                    continue;
                }

                path = Path.Combine(dir, "easycraft.json");
                if (!File.Exists(path))
                {
                    continue;
                }

                try
                {
                    var extra = JsonUtility.FromJson<Settings>(File.ReadAllText(path));
                    if (extra?.disableAutoCraftRecipes != null)
                    {
                        loaded.disableAutoCraftRecipes.AddRange(extra.disableAutoCraftRecipes);
                    }
                }
                catch (Exception ex)
                {
                    QMod.Log.LogError(ex);
                }
            }

            autoCraft = loaded.autoCraft;
            useStorage = loaded.useStorage;
            returnSurplus = loaded.returnSurplus;
            disableAutoCraftRecipes = loaded.disableAutoCraftRecipes ?? new List<string>();

            DisabledRecipes.Clear();
            foreach (string name in disableAutoCraftRecipes)
            {
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }

                TechTypeExtensions.FromString(name, out TechType techType, false);
                if (techType != TechType.None && !DisabledRecipes.Contains(techType))
                {
                    DisabledRecipes.Add(techType);
                }
                else
                {
                    QMod.Log.LogWarning($"disableAutoCraftRecipes: unknown TechType '{name}'");
                }
            }
        }
    }
}
