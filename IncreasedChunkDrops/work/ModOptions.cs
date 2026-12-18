using System;
using System.Collections.Generic;
using System.Linq;
using Nautilus.Utility;
using UnityEngine;

namespace Nautilus.Options;

/// <summary>
/// Abstract class that provides the framework for your mod's in-game configuration options.
/// </summary>
public abstract class ModOptions
{
	/// <summary>
	/// The name of this set of configuration options.
	/// </summary>
	public string Name;

	private readonly Dictionary<string, OptionItem> _options = new Dictionary<string, OptionItem>();

	/// <summary>
	/// Obtains the <see cref="T:Nautilus.Options.OptionItem" />s that belong to this instance. Can be null.
	/// </summary>
	public IReadOnlyCollection<OptionItem> Options => _options.Values;

	/// <summary>
	/// The event that is called whenever an option is changed.
	/// </summary>
	public event EventHandler<OptionEventArgs> OnChanged;

	/// <summary> The event that is called whenever a game object created for the option </summary>
	protected event EventHandler<GameObjectCreatedEventArgs> GameObjectCreated;

	/// <summary>
	/// <para>Attaches a <see cref="T:Nautilus.Options.OptionItem" /> to the options menu.</para>
	/// </summary>
	/// <param name="option">The <see cref="T:Nautilus.Options.OptionItem" /> to add to the options menu.</param>
	public bool AddItem(OptionItem option)
	{
		if (_options.ContainsKey(option.Id))
		{
			return false;
		}
		_options.Add(option.Id, option);
		option.SetParent(this);
		return true;
	}

	/// <summary>
	/// <para>Attaches a <see cref="T:Nautilus.Options.OptionItem" /> to the options menu.</para>
	/// </summary>
	/// <param name="id">The id of the <see cref="T:Nautilus.Options.OptionItem" /> to remove from the options menu.</param>
	public bool RemoveItem(string id)
	{
		if (!_options.TryGetValue(id, out var value))
		{
			return false;
		}
		_options.Remove(id);
		value.SetParent(null);
		if ((Object)(object)value.OptionGameObject != (Object)null)
		{
			Object.Destroy((Object)(object)value.OptionGameObject);
		}
		return true;
	}

	internal void AddOptionsToPanel(uGUI_TabbedControlsPanel panel, int modsTabIndex)
	{
		try
		{
			BuildModOptions(panel, modsTabIndex, Options);
		}
		catch (Exception arg)
		{
			InternalLogger.Error($"{Name} Failed to BuildModOptions with exception: \n {arg}");
		}
	}

	/// <summary>
	/// Creates a new instance of <see cref="T:Nautilus.Options.ModOptions" />.
	/// </summary>
	/// <param name="name">The name that will display above this section of options in the in-game menu.</param>
	public ModOptions(string name)
	{
		Name = name;
	}

	/// <summary>
	/// Builds up the configuration the options.
	/// </summary>
	public virtual void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		panel.AddHeading(modsTabIndex, Name);
		SystemExtensions.ForEach<OptionItem>((IEnumerable<OptionItem>)options, (Action<OptionItem>)delegate(OptionItem option)
		{
			option.AddToPanel(panel, modsTabIndex);
		});
	}

	/// <summary>
	/// Gets the Invocation List for the OnChanged event or returns null if none present.
	/// </summary>
	public List<EventHandler<OptionEventArgs>> GetDelegates()
	{
		return this.OnChanged?.GetInvocationList().Cast<EventHandler<OptionEventArgs>>().ToList();
	}

	/// <summary>
	/// Notifies an option change to all subscribed event handlers.
	/// </summary>
	/// <param name="id"></param>
	/// <param name="value"></param>
	public void OnChange<T, E>(string id, T value) where E : ConfigOptionEventArgs<T>
	{
		if (_options.TryGetValue(id, out var value2) && value2 is ModChoiceOption<T> modChoiceOption)
		{
			this.OnChanged?.Invoke(this, (E)Activator.CreateInstance(typeof(E), id, modChoiceOption.Index, value));
		}
		else
		{
			this.OnChanged?.Invoke(this, (E)Activator.CreateInstance(typeof(E), id, value));
		}
	}

	internal void OnGameObjectCreated(string id, GameObject gameObject)
	{
		this.GameObjectCreated?.Invoke(this, new GameObjectCreatedEventArgs(id, gameObject));
	}
}
You are not using the latest version of the tool, please update.
Latest version is '11.3.0.10298' (yours is '8.2.0.7535-95108c96')
