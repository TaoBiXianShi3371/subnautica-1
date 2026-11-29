using HarmonyLib;

namespace CustomizedStorage2;

/// <summary>
/// Upstream compiled against a publicized Assembly-CSharp and read BaseBioReactor._container directly.
/// On the real assembly that field is private (so is its property), so it goes through a cached FieldRef.
/// </summary>
internal static class StorageAccess
{
    public static readonly AccessTools.FieldRef<BaseBioReactor, ItemsContainer> BioReactorContainer =
        AccessTools.FieldRefAccess<BaseBioReactor, ItemsContainer>("_container");
}
