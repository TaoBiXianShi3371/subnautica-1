using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class PlaylistNode
{
	public readonly EPlaylistPlayMode PlayMode;

	public readonly EPlaylistSelectionMode SelectionMode;

	public readonly FPlaylistEntry[] Entries;

	public PlaylistNode(BinaryReader Ar)
	{
		PlayMode = (EPlaylistPlayMode)Ar.ReadInt32();
		SelectionMode = (EPlaylistSelectionMode)Ar.ReadInt32();
		Entries = FModReader.ReadElemListImp<FPlaylistEntry>(Ar);
		if (FModReader.Version >= 101 && FModReader.Version <= 103)
		{
			Ar.ReadBoolean();
		}
	}
}
