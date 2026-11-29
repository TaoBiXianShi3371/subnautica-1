using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace EasyCraft
{
    public class Main : MonoBehaviour
    {
        /// <summary>Energy charged per sub-craft when the recipe has no energy cost of its own.</summary>
        public const float DefaultRecipeEnergyCost = 5f;

        /// <summary>Deepest nesting of auto-crafted ingredients (fibermesh -> glass -> quartz is 2).</summary>
        private const int MaxDepth = 5;

        private const float MessageInterval = 1f;
        private static float _lastMessageTime;

        private static readonly Settings settings = new Settings();
        private static bool _reflectionOk;

        public static Settings Settings => settings;

        /// <summary>False until the game members the mod reflects on have all been found.</summary>
        public static bool ReflectionReady => _reflectionOk;

        public static string Dir => Path.GetDirectoryName(typeof(Main).Assembly.Location);
        public static string ModsDir => Path.GetDirectoryName(Dir);

        public static void Load()
        {
            settings.Load();
            _reflectionOk = Reflection.Validate();
            new GameObject("EasyCraft.Controller").AddComponent<Main>();
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1f);
            while (!uGUI.isInitialized || WaitScreen.IsWaiting)
            {
                yield return null;
            }

            Run();
        }

        private void Run()
        {
            uGUI_OptionsPanel optionsPanel = null;
            foreach (uGUI_OptionsPanel panel in IngameMenu.main.GetComponentsInChildren<uGUI_OptionsPanel>(true))
            {
                if (panel.name == "Options")
                {
                    optionsPanel = panel;
                    break;
                }
            }

            if (optionsPanel != null)
            {
                optionsPanel.gameObject.AddComponent<Options>();
            }

            QMod.Log.LogInfo("Run");
        }

        private static bool ShowMessage(string message)
        {
            // At most one HUD warning per second, and never one that is still fading.
            if (_lastMessageTime + MessageInterval < Time.unscaledTime || _lastMessageTime > Time.unscaledTime)
            {
                ErrorMessage.AddWarning(message);
                _lastMessageTime = Time.unscaledTime;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Craft trees whose fabricators may craft on the player's behalf. Constructor, centrifuge,
        /// rocket and the two unused trees are excluded (they either build vehicles or have no craftable list).
        /// </summary>
        public static bool IsAutoCraftTree(CraftTree.Type tree)
        {
            switch (tree)
            {
                case CraftTree.Type.None:
                case CraftTree.Type.Constructor:
                case CraftTree.Type.Unused1:
                case CraftTree.Type.Unused2:
                case CraftTree.Type.Centrifuge:
                case CraftTree.Type.Rocket:
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Equipment is never auto-crafted: it would have to be equipped rather than stored, and
        /// sub-crafting it from a fabricator without a slot to put it in loses the item.
        /// </summary>
        private static bool IsNeverAutoCrafted(TechType techType)
        {
            switch (TechData.GetEquipmentType(techType))
            {
                case EquipmentType.Head:
                case EquipmentType.Body:
                case EquipmentType.Gloves:
                case EquipmentType.Foots:
                case EquipmentType.Tank:
                case EquipmentType.Chip:
                case EquipmentType.CyclopsModule:
                case EquipmentType.VehicleModule:
                case EquipmentType.SeamothModule:
                case EquipmentType.ExosuitModule:
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsCraftRecipeFulfilledAdvanced(TechType techType)
        {
            if (Inventory.main == null)
            {
                return false;
            }

            if (!GameModeUtils.RequiresIngredients())
            {
                return true;
            }

            return IsFulfilledAdvanced(techType, techType, new Dictionary<TechType, int>(), new Dictionary<TechType, int>(), 0);
        }

        /// <summary>
        /// Decides whether <paramref name="techType"/> can be made from nearby lockers plus auto-crafted
        /// sub-ingredients. <paramref name="consumable"/> ends up holding what has to be taken from the
        /// lockers (positive) and what a sub-craft produces in excess (negative); <paramref name="crafted"/>
        /// counts every sub-craft so the caller can bill energy and time.
        /// </summary>
        private static bool IsFulfilledAdvanced(TechType parent, TechType techType, Dictionary<TechType, int> consumable, Dictionary<TechType, int> crafted, int depth)
        {
            if (depth >= MaxDepth)
            {
                return false;
            }

            var ingredients = TechData.GetIngredients(techType);
            if (ingredients == null || ingredients.Count == 0)
            {
                return false;
            }

            crafted.Inc(techType);
            foreach (Ingredient ingredient in ingredients)
            {
                TechType required = ingredient.techType;
                if (parent == required)
                {
                    return false;
                }

                int inLockers = ClosestItemContainers.GetPickupCount(required);
                int alreadyTaken = consumable.GetValueOrDefault(required);
                int takeable = Mathf.Max(0, inLockers - alreadyTaken);
                int amount = ingredient.amount;

                if (takeable < amount)
                {
                    if (!settings.autoCraft || IsNeverAutoCrafted(required) || EasyCraft.Settings.DisabledRecipes.Contains(required))
                    {
                        return false;
                    }

                    consumable.Inc(required, takeable);
                    for (int i = 0; i < amount - takeable; i++)
                    {
                        if (!IsFulfilledAdvanced(parent, required, consumable, crafted, depth + 1)
                            || !ClosestFabricators.CanCraft(required))
                        {
                            return false;
                        }

                        int craftAmount = TechData.GetCraftAmount(required);
                        if (craftAmount <= 0)
                        {
                            continue;
                        }

                        // One craft yields several units; skip the ones it covers.
                        i += craftAmount - 1;
                        consumable.Inc(required, -craftAmount);
                        var linkedItems = TechData.GetLinkedItems(required);
                        if (linkedItems == null)
                        {
                            continue;
                        }

                        // Linked items (e.g. the empty battery returned by a recipe) come out as well.
                        foreach (TechType linked in linkedItems)
                        {
                            consumable.Inc(linked, -1);
                        }
                    }

                    consumable.Inc(required, amount - takeable);
                    if (inLockers < consumable.GetValueOrDefault(required))
                    {
                        return false;
                    }
                }
                else
                {
                    consumable.Inc(required, ingredient.amount);
                }
            }

            return true;
        }

        private static float AddCraftTime(float duration, Dictionary<TechType, int> crafted)
        {
            foreach (KeyValuePair<TechType, int> entry in crafted)
            {
                if (TechData.GetCraftTime(entry.Key, out float time))
                {
                    duration += time * entry.Value;
                }
            }

            return duration;
        }

        public static void GhostCraft(GhostCrafter crafter, TechType techType, float duration)
        {
            if (!_reflectionOk || crafter == null)
            {
                return;
            }

            QMod.Log.LogInfo($"Craft {techType}");
            PowerRelay relay = crafter.GetPowerRelay();
            float spawnDelay = (float)Reflection.GhostSpawnDelay.GetValue(crafter);
            float spawnDuration = (float)Reflection.GhostSpawnDuration.GetValue(crafter);
            CrafterLogic logic = crafter.logic;

            var consumable = new Dictionary<TechType, int>();
            var crafted = new Dictionary<TechType, int>();
            if (GameModeUtils.RequiresIngredients())
            {
                if (!IsFulfilledAdvanced(techType, techType, consumable, crafted, 0))
                {
                    ShowMessage(Language.main.Get("DontHaveNeededIngredients"));
                    return;
                }

                duration = AddCraftTime(duration, crafted);
            }
            else
            {
                crafted.Add(techType, 1);
            }

            duration = Mathf.Clamp(duration, spawnDelay + spawnDuration, 20f);
            if (settings.autoCraft && crafted.Count > 1)
            {
                // Sub-crafts are billed to whichever fabricators perform them; the one in hand
                // must be on the list even when locker sharing is off.
                if (settings.useStorage == NeighboringStorage.Off)
                {
                    ClosestFabricators.Add(crafter);
                }

                if (!ConsumeEnergy(crafted))
                {
                    return;
                }
            }
            else
            {
                if (!TechData.GetEnergyCost(techType, out float energyCost))
                {
                    energyCost = DefaultRecipeEnergyCost;
                }

                if (!CrafterLogic.ConsumeEnergy(relay, energyCost))
                {
                    if (ShowMessage(Language.main.Get("NoPower")))
                    {
                        QMod.Log.LogInfo($"Not enough energy {energyCost}");
                    }

                    return;
                }

                QMod.Log.LogInfo($"Consume energy {energyCost}");
            }

            ConsumeIngredients(consumable);
            if (logic != null && logic.Craft(techType, duration))
            {
                QMod.Log.LogInfo("Craft permitted");
                Reflection.CrafterState.SetValue(crafter, true, null);
                Reflection.GhostOnCraftingBegin.Invoke(crafter, new object[] { techType, duration });
            }
        }

        public static void ConstructorCraft(ConstructorInput crafter, TechType techType, float duration)
        {
            if (!_reflectionOk || crafter == null || crafter.constructor == null)
            {
                return;
            }

            QMod.Log.LogInfo($"Craft {techType}");
            CrafterLogic logic = crafter.logic;
            Transform spawnPoint = crafter.constructor.GetItemSpawnPoint(techType);
            if (techType == TechType.Cyclops && !(bool)Reflection.ConstructorValidPosition.Invoke(crafter, new object[] { spawnPoint.position }))
            {
                crafter.invalidNotification.Play();
                return;
            }

            // Vanilla build times per hull type.
            duration = 10f;
            if (techType == TechType.Cyclops)
            {
                duration = 20f;
            }
            else if (techType == TechType.RocketBase)
            {
                duration = 25f;
            }

            var consumable = new Dictionary<TechType, int>();
            var crafted = new Dictionary<TechType, int>();
            if (GameModeUtils.RequiresIngredients())
            {
                if (!IsFulfilledAdvanced(techType, techType, consumable, crafted, 0))
                {
                    ShowMessage(Language.main.Get("DontHaveNeededIngredients"));
                    return;
                }

                // The hull itself is not a sub-craft.
                crafted.Remove(techType);
                duration = AddCraftTime(duration, crafted);
            }

            duration = Mathf.Clamp(duration, 3f, 50f);
            if (settings.autoCraft && crafted.Values.Sum() > 0)
            {
                // The constructor has no power supply of its own; only freeplay-style modes skip the check.
                if (settings.useStorage != NeighboringStorage.Range100 && GameModeUtils.RequiresPower())
                {
                    if (ShowMessage(Language.main.Get("NoPower")))
                    {
                        QMod.Log.LogInfo("Not enough energy");
                    }

                    return;
                }

                if (!ConsumeEnergy(crafted))
                {
                    return;
                }
            }

            ConsumeIngredients(consumable);
            if (logic != null && logic.Craft(techType, duration))
            {
                QMod.Log.LogInfo("Craft permitted");
                Reflection.CrafterState.SetValue(crafter, true, null);
                Reflection.ConstructorOnCraftingBegin.Invoke(crafter, new object[] { techType, duration });
            }
        }

        /// <summary>Replaces Constructable.Construct so building may pull materials from lockers and craft them.</summary>
        public static bool Construct(Constructable construct)
        {
            if (!_reflectionOk || construct == null)
            {
                return false;
            }

            var resourceMap = (List<TechType>)Reflection.ConstructableResourceMap.GetValue(construct);
            if (resourceMap == null)
            {
                return false;
            }

            if (construct._constructed)
            {
                return false;
            }

            int count = resourceMap.Count;
            int before = (int)Reflection.ConstructableGetResourceId.Invoke(construct, null);
            float interval = (float)Reflection.ConstructableGetInterval.Invoke(construct, null);
            construct.constructedAmount += Time.deltaTime / (count * interval);
            construct.constructedAmount = Mathf.Clamp01(construct.constructedAmount);
            int after = (int)Reflection.ConstructableGetResourceId.Invoke(construct, null);

            if (after != before)
            {
                TechType resource = resourceMap[after - 1];
                if (GameModeUtils.RequiresIngredients())
                {
                    if (!TakeOrCraftResource(construct, resource, before, count))
                    {
                        return false;
                    }
                }
            }

            Reflection.ConstructableUpdateMaterial.Invoke(construct, null);
            if (construct.constructedAmount >= 1f)
            {
                construct.SetState(true, true);
            }

            return true;
        }

        private static bool TakeOrCraftResource(Constructable construct, TechType resource, int before, int count)
        {
            if (ClosestItemContainers.GetPickupCount(resource) > 0)
            {
                if (!ClosestItemContainers.DestroyItem(resource))
                {
                    construct.constructedAmount = (float)before / count;
                    return false;
                }

                uGUI_IconNotifier.main.Play(resource, uGUI_IconNotifier.AnimationType.To, null);
                return true;
            }

            // Nothing in the lockers: try to craft the material on a nearby fabricator.
            if (!settings.autoCraft || settings.useStorage == NeighboringStorage.Off)
            {
                construct.constructedAmount = (float)before / count;
                return false;
            }

            var consumable = new Dictionary<TechType, int>();
            var crafted = new Dictionary<TechType, int>();
            if (!IsFulfilledAdvanced(resource, resource, consumable, crafted, 0) || !ClosestFabricators.CanCraft(resource))
            {
                construct.constructedAmount = (float)before / count;
                return false;
            }

            if (!ConsumeEnergy(crafted))
            {
                construct.constructedAmount = (float)before / count;
                return false;
            }

            int craftAmount = TechData.GetCraftAmount(resource);
            if (craftAmount > 0)
            {
                // Only one unit is needed; the rest of the batch goes back to the lockers.
                consumable.Inc(resource, -(craftAmount - 1));
                var linkedItems = TechData.GetLinkedItems(resource);
                if (linkedItems != null)
                {
                    foreach (TechType linked in linkedItems)
                    {
                        consumable.Inc(linked, -1);
                    }
                }
            }

            ConsumeIngredients(consumable);
            return true;
        }

        private static void ConsumeIngredients(Dictionary<TechType, int> consumable)
        {
            if (!GameModeUtils.RequiresIngredients())
            {
                return;
            }

            foreach (KeyValuePair<TechType, int> entry in consumable)
            {
                if (entry.Value > 0)
                {
                    ClosestItemContainers.DestroyItem(entry.Key, entry.Value);
                    uGUI_IconNotifier.main.Play(entry.Key, uGUI_IconNotifier.AnimationType.To, null);
                }
            }

            foreach (KeyValuePair<TechType, int> entry in consumable)
            {
                if (entry.Value < 0)
                {
                    ClosestItemContainers.AddItem(entry.Key, Mathf.Abs(entry.Value));
                    uGUI_IconNotifier.main.Play(entry.Key, uGUI_IconNotifier.AnimationType.From, null);
                }
            }
        }

        private static bool ConsumeEnergy(Dictionary<TechType, int> crafted)
        {
            if (GameModeUtils.RequiresPower() && crafted.Count > 0)
            {
                if (!ClosestFabricators.HasEnergy(crafted, out float needed))
                {
                    if (ShowMessage(Language.main.Get("NoPower")))
                    {
                        QMod.Log.LogInfo($"Not enough energy {needed}");
                    }

                    return false;
                }

                if (!ClosestFabricators.ConsumeEnergy(crafted, out float consumed))
                {
                    ShowMessage(Language.main.Get("NoPower"));
                    return false;
                }

                QMod.Log.LogInfo($"Consume energy {consumed}");
            }

            return true;
        }

        /// <summary>Tooltip line per ingredient: green when available, red when not, with "have/need" in brackets.</summary>
        public static void WriteIngredients(IList<Ingredient> ingredients, List<TooltipIcon> icons)
        {
            if (ingredients == null)
            {
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < ingredients.Count; i++)
            {
                sb.Length = 0;
                Ingredient ingredient = ingredients[i];
                TechType techType = ingredient.techType;
                int inLockers = ClosestItemContainers.GetPickupCount(techType);
                int amount = ingredient.amount;
                bool haveIt = inLockers >= amount || !GameModeUtils.RequiresIngredients();
                Sprite sprite = SpriteManager.Get(techType);

                sb.Append(haveIt ? "<color=#94DE00FF>" : "<color=#DF4026FF>");
                sb.Append(TechTypeExtensions.GetOrFallback(Language.main, TooltipFactory.techTypeIngredientStrings.Get(techType), techType));
                if (amount > 1)
                {
                    sb.Append(" x").Append(amount);
                }

                if (inLockers > 0 && inLockers < amount)
                {
                    sb.Append(" (").Append(inLockers).Append(")");
                }

                sb.Append("</color>");
                icons.Add(new TooltipIcon(sprite, sb.ToString()));
            }
        }
    }
}
