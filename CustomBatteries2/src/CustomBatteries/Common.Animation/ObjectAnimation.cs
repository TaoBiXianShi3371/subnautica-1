using System;
using System.Collections.Generic;
using BepInEx.Logging;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Common.Animation;

public abstract class ObjectAnimation<TActor> where TActor : Object
{
	private static readonly Dictionary<TActor, ObjectAnimation<TActor>> animations;

	private static readonly List<TActor> toRemove;

	static ObjectAnimation()
	{
		animations = new Dictionary<TActor, ObjectAnimation<TActor>>();
		toRemove = new List<TActor>();
		Updater.updated = (Action)Delegate.Combine(Updater.updated, new Action(OnAnimationsUpdate));
	}

	private static void OnAnimationsUpdate()
	{
		foreach (KeyValuePair<TActor, ObjectAnimation<TActor>> animation in animations)
		{
			TActor key = animation.Key;
			ObjectAnimation<TActor> value = animation.Value;
			try
			{
				if (!value.OnUpdate(key))
				{
					toRemove.Add(key);
				}
			}
			catch (Exception ex)
			{
				Logging.Logger.Log((LogLevel)2, (object)($"{value}.OnUpdate({key}).\n" + ex));
				toRemove.Add(key);
			}
		}
		toRemove.ForEach(delegate(TActor x)
		{
			animations.Remove(x);
		});
		toRemove.Clear();
	}

	public void Play(TActor actor)
	{
		if ((Object)(object)actor == (Object)null)
		{
			throw new ArgumentException("actor is null or destroyed");
		}
		if (animations.ContainsKey(actor))
		{
			try
			{
				animations[actor].OnStop(actor);
			}
			catch (Exception ex)
			{
				Logging.Logger.Log((LogLevel)2, (object)($"{animations[actor]}.OnStop({actor}).\n" + ex));
			}
		}
		try
		{
			OnStart(actor);
		}
		catch (Exception ex2)
		{
			Logging.Logger.Log((LogLevel)2, (object)($"{this}.OnStart({actor}).\n" + ex2));
			return;
		}
		animations[actor] = this;
	}

	protected abstract void OnStart(TActor actor);

	protected abstract bool OnUpdate(TActor actor);

	protected abstract void OnStop(TActor actor);
}
