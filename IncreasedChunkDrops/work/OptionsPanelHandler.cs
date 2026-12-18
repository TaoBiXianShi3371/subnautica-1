using System.Reflection;
using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;
using Nautilus.Patchers;
using Nautilus.Utility;

namespace Nautilus.Handlers;

/// <summary>
/// A handler class for registering your custom in-game mod options.
/// </summary>
public static class OptionsPanelHandler
{
	/// <summary>
	/// Registers your mod options to the in-game menu.
	/// </summary>
	/// <param name="options">The mod options. Create a new child class inheriting from this one
	/// and add your options to it.</param>
	/// <seealso cref="T:Nautilus.Options.ModOptions" />
	public static void RegisterModOptions(ModOptions options)
	{
		OptionsPanelPatcher.modOptions.Add(options.Name, options);
	}

	/// <summary>
	/// Generates an options menu based on the attributes and members declared in the <see cref="T:Nautilus.Json.ConfigFile" />
	/// and registers it to the in-game menu.
	/// </summary>
	/// <typeparam name="T">A class derived from <see cref="T:Nautilus.Json.ConfigFile" /> to generate the options menu from.</typeparam>
	/// <returns>An instance of the <typeparamref name="T" /> : <see cref="T:Nautilus.Json.ConfigFile" /> with values loaded
	/// from the config file on disk.</returns>
	public static T RegisterModOptions<T>() where T : ConfigFile, new()
	{
		OptionsMenuBuilder<T> optionsMenuBuilder = new OptionsMenuBuilder<T>();
		RegisterModOptions(optionsMenuBuilder);
		optionsMenuBuilder.ConfigFileMetadata.Registered = true;
		MenuAttribute obj = typeof(T).GetCustomAttribute<MenuAttribute>(inherit: true) ?? new MenuAttribute(optionsMenuBuilder.Name);
		if (obj.SaveOn.HasFlag(MenuAttribute.SaveEvents.SaveGame))
		{
			SaveUtils.RegisterOnSaveEvent(delegate
			{
				optionsMenuBuilder.ConfigFileMetadata.Config.Save();
			});
		}
		if (obj.SaveOn.HasFlag(MenuAttribute.SaveEvents.QuitGame))
		{
			SaveUtils.RegisterOnQuitEvent(delegate
			{
				optionsMenuBuilder.ConfigFileMetadata.Config.Save();
			});
		}
		return optionsMenuBuilder.ConfigFileMetadata.Config;
	}
}
You are not using the latest version of the tool, please update.
Latest version is '11.3.0.10298' (yours is '8.2.0.7535-95108c96')
