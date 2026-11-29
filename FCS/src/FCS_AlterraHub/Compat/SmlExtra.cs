using System;

namespace SMLHelper.V2.Commands
{
    /// <summary>Marker used by the original FCS debug command classes.</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public sealed class ConsoleCommandAttribute : Attribute
    {
        public string Command { get; }
        public ConsoleCommandAttribute(string command) { Command = command; }
    }
}

/// <summary>
/// SoundChannel was removed from the current game build. The FCS code only uses
/// it as a volume hint for FMOD playback, so a compatible enum is sufficient.
/// </summary>
public enum SoundChannel
{
    Master,
    Voice,
    Music,
    SFX,
    Ambient,
    Creature,
    UserInterface
}
