using System;
using System.Collections;
using System.Collections.Generic;

namespace SuitLib.API;

public static class CacheHoldManager
{
    private static readonly List<Func<IEnumerator>> AsyncWaitTasks = new List<Func<IEnumerator>>();

    private static readonly List<Func<bool>> SynchronousWaitTasks = new List<Func<bool>>();

    private static readonly HashSet<object> GenericWaitTasks = new HashSet<object>();

    internal static void OnHoldRequested(object[] input)
    {
        if (input == null || input.Length != 1 || input[0] == null)
        {
            return;
        }
        switch (input[0])
        {
            case Func<IEnumerator> asyncTask:
                RegisterCacheHold(asyncTask);
                break;
            case Func<bool> syncTask:
                RegisterCacheHold(syncTask);
                break;
            default:
                RegisterCacheHold(input[0]);
                break;
        }
    }

    internal static void OnHoldFreed(object[] input)
    {
        if (input == null || input.Length != 1 || input[0] == null)
        {
            return;
        }
        FreeCacheHold(input[0]);
    }

    internal static IEnumerator WaitForHoldsAsync()
    {
        // Snapshot the lists so tasks registering/freeing holds while being awaited cannot
        // invalidate the enumeration.
        Func<IEnumerator>[] asyncTasks = AsyncWaitTasks.ToArray();
        foreach (Func<IEnumerator> task in asyncTasks)
        {
            if (task == null)
            {
                continue;
            }
            IEnumerator routine = null;
            try
            {
                routine = task();
            }
            catch (Exception ex)
            {
                Main.logger?.LogError("Cache hold coroutine failed to start: " + ex);
                continue;
            }
            if (routine == null)
            {
                continue;
            }
            // Drive the task coroutine manually so one failing hold cannot abort the whole
            // texture cache initialization.
            while (true)
            {
                bool moved;
                try
                {
                    moved = routine.MoveNext();
                }
                catch (Exception ex)
                {
                    Main.logger?.LogError("Cache hold coroutine failed: " + ex);
                    break;
                }
                if (!moved)
                {
                    break;
                }
                yield return routine.Current;
            }
        }

        Func<bool>[] syncTasks = SynchronousWaitTasks.ToArray();
        foreach (Func<bool> task in syncTasks)
        {
            if (task == null)
            {
                continue;
            }
            while (true)
            {
                bool done;
                try
                {
                    done = task();
                }
                catch (Exception ex)
                {
                    Main.logger?.LogError("Cache hold predicate failed: " + ex);
                    break;
                }
                if (done)
                {
                    break;
                }
                yield return null;
            }
        }

        while (GenericWaitTasks.Count > 0)
        {
            yield return null;
        }
        ClearAllHolds();
    }

    internal static void ClearAllHolds()
    {
        AsyncWaitTasks.Clear();
        SynchronousWaitTasks.Clear();
        GenericWaitTasks.Clear();
    }

    public static void RegisterCacheHold(Func<IEnumerator> waitTask)
    {
        AsyncWaitTasks.Add(waitTask);
    }

    public static void RegisterCacheHold(Func<bool> waitTask)
    {
        SynchronousWaitTasks.Add(waitTask);
    }

    public static void RegisterCacheHold(object owner)
    {
        GenericWaitTasks.Add(owner);
    }

    public static void FreeCacheHold(object owner)
    {
        GenericWaitTasks.Remove(owner);
    }
}
