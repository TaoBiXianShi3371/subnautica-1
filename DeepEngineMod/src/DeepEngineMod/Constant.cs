using System;

namespace DeepEngineMod;

public class Constant
{
    public const string AssetName = "deepengineasset";

    public const string PrefabName = "DeepEngine";

    public const string FriendlyName = "Deep Engine MK1";

    public const string PDAKey = "DeepEngine";

    public static string PDADescription(int MaxPower)
    {
        return $"The Deep Engine MK1 is a depth pressure generator, helps to provide electricity for new bases in hostile territory where sun or wind don't reach.{Environment.NewLine}Producing a max power of {MaxPower}W is capabilities is pretty much unlimited, since no maintenance is required is even pretty autonomous.{Environment.NewLine}You can place it outside the base or on a 15m range from the base.";
    }
}
