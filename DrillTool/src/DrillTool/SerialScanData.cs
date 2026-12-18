using System;

namespace DrillTool;

[Serializable]
public class SerialScanData
{
    public string techType;

    public int amount;

    public SerialScanData()
    {
    }

    public SerialScanData(string techType, int amount)
    {
        this.techType = techType;
        this.amount = amount;
    }
}
