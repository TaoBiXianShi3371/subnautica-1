namespace UITweaks
{
	using Common;

	internal class ConsoleCommands : PersistentConsoleCommands
	{
		public void ui_setpingenabled(PingType pingType, int colorIndex, bool enabled) =>
			PingToggles.setPingEnabled(pingType, colorIndex, enabled);

		public void ui_setoptionsspacing(float spacing) => OptionsSpacing.apply(spacing);
	}
}
