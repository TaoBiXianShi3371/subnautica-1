using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TorpedoImprovements;

internal class PrimaryTorpedo : MonoBehaviour
{
    private int index;

    public List<TechType> Types { get; set; }

    public TechType PrimaryTorpedoType
    {
        get
        {
            if (Types == null || Types.Count == 0)
            {
                return TechType.None;
            }
            return Types[index % Types.Count];
        }
    }

    public void Next()
    {
        if (Types == null || Types.Count == 0)
        {
            return;
        }

        index = (index + 1) % Types.Count;

        SeaMoth seamoth = GetComponent<SeaMoth>();
        if (seamoth == null || seamoth.torpedoTypes == null)
        {
            return;
        }

        TechType primary = PrimaryTorpedoType;
        List<TorpedoType> sorted = seamoth.torpedoTypes.ToList();
        sorted.Sort((a, b) => TorpedoSortOrder(a, primary).CompareTo(TorpedoSortOrder(b, primary)));
        seamoth.torpedoTypes = sorted.ToArray();
    }

    internal static int TorpedoSortOrder(TorpedoType torpedoType, TechType primary)
    {
        if (torpedoType == null)
        {
            return int.MaxValue;
        }
        return torpedoType.techType == primary ? 0 : 1;
    }
}
