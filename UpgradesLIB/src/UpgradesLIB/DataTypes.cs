using System.Collections.Generic;
using UnityEngine;

namespace UpgradesLIB;

public class DataTypes
{
    public static readonly List<DataTypes> Slots = new List<DataTypes>();

    public static readonly Dictionary<TechType, string[]> Equipment = new Dictionary<TechType, string[]>();

    public static readonly Dictionary<TechType, string> Labels = new Dictionary<TechType, string>();

    public static readonly Dictionary<TechType, string> ChildObjects = new Dictionary<TechType, string>();

    public string[] Strings;

    public TechType TechType;

    public DataTypes(string[] strings, TechType techType)
    {
        Strings = strings;
        TechType = techType;
    }
}
