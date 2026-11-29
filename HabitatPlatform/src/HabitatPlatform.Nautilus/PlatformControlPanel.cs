using System;

using UnityEngine;

namespace HabitatPlatform
{
	// floating control panel for moving/rotating/removing the platform.
	// opened with F while the vanilla Builder is held near a platform,
	// the hbpl_panel console command forces it on/off
	public class PlatformControlPanel: MonoBehaviour
	{
		static PlatformControlPanel instance;

		bool shown;        // toggled with F
		bool forced;       // toggled with hbpl_panel
		bool renderedOnce;
		bool confirmRemove;

		float step = 1f;
		Rect window = new Rect(24f, 24f, 440f, 380f);

		HabitatPlatformTag platform;
		float nextSearch;
		float nextDiag;
		int diagCount;

		static bool togglePressed()
		{
			try
			{
				UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;

				if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
					return true;
			}
			catch
			{
				// ignored
			}

			try
			{
				return Input.GetKeyDown(KeyCode.F);
			}
			catch
			{
				return false;
			}
		}

		public static void create(GameObject host)
		{
			if (instance || !host)
				return;

			instance = host.AddComponent<PlatformControlPanel>();

			"control panel: created".logInfo();
		}

		public static void toggle()
		{
			if (!instance)
				return;

			instance.forced = !instance.forced;
			$"control panel: forced {(instance.forced? "on": "off")}".logInfo();
		}

		static bool isHoldingBuilder()
		{
			Inventory inventory = Inventory.main;

			return inventory && inventory.GetHeldTool() is BuilderTool;
		}

		void Update()
		{
			if (togglePressed() && isHoldingBuilder())
			{
				shown = !shown;
				confirmRemove = false;

				$"control panel: {(shown? "shown": "hidden")} (F key)".logInfo();
			}

			if (Time.time >= nextSearch)
			{
				nextSearch = Time.time + 0.5f;
				platform = Commands.nearestPlatform();

				if (platform && Player.main &&
					(platform.transform.position - Player.main.transform.position).sqrMagnitude > 50f * 50f)
				{
					platform = null;
				}
			}

			if (Time.time >= nextDiag && diagCount < 6 && Player.main)
			{
				nextDiag = Time.time + 2f;
				diagCount++;

				PlayerTool tool = Inventory.main? Inventory.main.GetHeldTool(): null;
				string toolName = tool? tool.GetType().Name: "null";

				string diag =
					$"control panel: platform={(platform? platform.name: "null")} heldTool={toolName} " +
					$"player={Player.main.transform.position.ToString("F1")}";

				diag.logInfo();
			}
		}

		void OnGUI()
		{
			if (!platform || !Player.main)
				return;

			if (!forced && !isHoldingBuilder())
				return;

			if (!shown && !forced)
				return;

			if (!renderedOnce)
			{
				renderedOnce = true;
				"control panel: drawing".logInfo();
			}

			try
			{
				Cursor.visible = true;
				Cursor.lockState = CursorLockMode.None;
			}
			catch
			{
				// ignored
			}

			GUI.skin.label.fontSize = 20;
			GUI.skin.button.fontSize = 20;
			GUI.skin.window.fontSize = 20;

			window = GUILayout.Window(GetInstanceID(), window, drawWindow, Localization.get("PanelTitle"));
		}

		void drawWindow(int id)
		{
			GUILayout.Label($"{Localization.get("PanelPos")}: {platform.transform.position.ToString("F1")}");
			GUILayout.Label($"{Localization.get("PanelRot")}: {platform.transform.eulerAngles.y:F0}");

			GUILayout.BeginHorizontal();
			GUILayout.Label(Localization.get("PanelStep"));
			if (GUILayout.Button("0.2")) step = 0.2f;
			if (GUILayout.Button("1")) step = 1f;
			if (GUILayout.Button("5")) step = 5f;
			GUILayout.Label($"{step:0.#} m");
			GUILayout.EndHorizontal();

			GUILayout.Space(4f);

			GUILayout.BeginHorizontal();
			if (GUILayout.Button("<<")) move(-platform.transform.right * step);
			if (GUILayout.Button("^^")) move(platform.transform.forward * step);
			if (GUILayout.Button("vv")) move(-platform.transform.forward * step);
			if (GUILayout.Button(">>")) move(platform.transform.right * step);
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			if (GUILayout.Button("Rot-")) rotate(-15f);
			if (GUILayout.Button("Rot+")) rotate(15f);
			GUILayout.EndHorizontal();

			GUILayout.Space(6f);

			if (GUILayout.Button(Localization.get("PanelAlign")))
				Commands.alignPlatformBase(platform);

			GUILayout.Space(14f);
			GUILayout.Label("------------------------------");

			if (!confirmRemove)
			{
				if (GUILayout.Button(Localization.get("PanelRemove")))
					confirmRemove = true;
			}
			else
			{
				GUILayout.Label(Localization.get("PanelRemoveWarning"));

				if (GUILayout.Button(Localization.get("PanelRemoveConfirm")))
				{
					Commands.removePlatform(platform);
					confirmRemove = false;
					shown = false;
					platform = null;
				}

				if (GUILayout.Button(Localization.get("PanelCancel")))
					confirmRemove = false;
			}

			if (GUILayout.Button(Localization.get("PanelClose")))
			{
				shown = false;
				forced = false;
			}

			GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
		}

		void move(Vector3 delta)
		{
			Commands.freezePlatform(platform);
			platform.transform.position += delta;
			$"control panel: platform moved to {platform.transform.position.ToString("F2")}".logInfo();
		}

		void rotate(float angle)
		{
			Commands.freezePlatform(platform);
			platform.transform.Rotate(Vector3.up, angle, Space.World);
			$"control panel: platform rotated to {platform.transform.eulerAngles.y:F1}".logInfo();
		}
	}
}
