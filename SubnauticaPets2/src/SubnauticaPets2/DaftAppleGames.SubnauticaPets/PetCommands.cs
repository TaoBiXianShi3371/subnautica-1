using DaftAppleGames.SubnauticaPets.Pets;
using Nautilus.Commands;
using Nautilus.Handlers;

namespace DaftAppleGames.SubnauticaPets;

public class PetCommands
{
	public class KillAllPetsCommand
	{
		[ConsoleCommand("killallpets")]
		public static void KillAllPets()
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Killing all pets...");
			ErrorMessage.AddMessage(Language.main.Get("SubnauticaPets_KillingAllPets"));
			Pet.KillAllPets();
		}
	}

	public static void RegisterAll()
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Registering KillAllPetsCommand...");
		ConsoleCommandsHandler.RegisterConsoleCommands(typeof(KillAllPetsCommand));
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Done Registering KillAllPetsCommand.");
	}
}
