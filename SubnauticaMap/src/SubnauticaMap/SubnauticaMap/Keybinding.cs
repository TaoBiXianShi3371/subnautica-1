using System;
using UnityEngine;

namespace SubnauticaMap;

public class Keybinding : MonoBehaviour
{
	public Func<KeyCode> key;

	public Action action;

	private void Update()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (key != null && action != null && Input.GetKeyDown(key()))
			{
				action();
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}
}
