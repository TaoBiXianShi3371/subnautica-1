using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace StealthModule;

internal class StealthModuleLogger : MonoBehaviour
{
    private Dictionary<Creature, LogEntry> LogDict = new Dictionary<Creature, LogEntry>();

    private bool waiting = false;

    internal void Add(Creature creat, string name, float distance)
    {
        LogEntry value = new LogEntry(name, distance);
        if (LogDict.ContainsKey(creat))
        {
            if (value.distance < LogDict[creat].distance)
            {
                LogDict[creat] = value;
            }
        }
        else
        {
            LogDict[creat] = value;
        }
    }

    private void Update()
    {
        if (!waiting && LogDict.Count() != 0)
        {
            CoroutineHost.StartCoroutine(LogOnce());
        }
    }

    public static BasicText Output(string msg, float time = 4f, int x = 500, int y = 0)
    {
        if ((int)GUIController.main.GetHidePhase() < 2)
        {
            BasicText val = new BasicText(x, y);
            val.ShowMessage(msg, time);
            return val;
        }
        return null;
    }

    private IEnumerator LogOnce()
    {
        waiting = true;
        List<LogEntry> entryList = LogDict.Values.ToList();
        entryList.Sort();
        LogEntry entry = entryList.First();
        Output(entry.name + Mathf.RoundToInt(entry.distance) + Language.main.Get("StealthUnitMeters"), 1f);
        LogDict.Clear();
        yield return new WaitForSeconds(1f);
        waiting = false;
    }
}
