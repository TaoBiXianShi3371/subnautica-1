using UnityEngine;

namespace SlotExtender;

internal sealed class UiSlot
{
	internal string NodeName;

	internal string SlotName;

	internal Vector2 Position;

	internal SlotTemplate Template;

	internal bool Clone;

	internal int LabelIndex = -1;
}
