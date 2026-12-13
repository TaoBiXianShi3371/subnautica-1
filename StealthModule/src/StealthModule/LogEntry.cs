using System;

namespace StealthModule;

internal struct LogEntry : IComparable<LogEntry>
{
    internal string name;

    internal float distance;

    internal LogEntry(string nam, float dist)
    {
        name = nam;
        distance = dist;
    }

    public int CompareTo(LogEntry otherEntry)
    {
        return distance.CompareTo(otherEntry.distance);
    }
}
