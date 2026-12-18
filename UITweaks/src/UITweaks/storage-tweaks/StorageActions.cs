using System;
using UnityEngine;

namespace UITweaks.StorageTweaks
{
	using Common;
	using Common.Harmony;

	internal interface IStorageActions
	{
		string actions { get; }
		void processActions();
	}

	internal static partial class StorageActions
	{
		static bool tweakEnabled => Settings.StorageEnabled.Value && Settings.AllInOneActions.Value;

		public static void updateStorages()
		{
			bool tweak = tweakEnabled;

			setCollidersEnabled<ColoredLabel>(!tweak);
			setCollidersEnabled<PickupableStorage>(!tweak);

			if (tweak)
				UnityHelper.FindObjectsOfTypeAll<StorageContainer>().ForEach(StorageHandlerProcessor.ensureHandlers);
		}

		static void setColliderEnabled(MonoBehaviour cmp, bool enabled)
		{
			if (cmp == null)
				return;

			if (cmp.GetComponent<BoxCollider>() is BoxCollider collider)
				collider.enabled = enabled;
		}

		public static void setCollidersEnabled<T>(bool enabled) where T : MonoBehaviour =>
			UnityHelper.FindObjectsOfTypeAll<T>().ForEach(cmp => setColliderEnabled(cmp, enabled));

		abstract class StorageAction : MonoBehaviour, IStorageActions
		{
			protected StorageContainer container;

			protected string _actions;
			public virtual string actions => _actions;

			void clearCachedActions() => _actions = null;

			void Awake()
			{
				GameInput.OnBindingsChanged += clearCachedActions;
				Language.OnLanguageChanged += clearCachedActions;
			}

			void OnDestroy()
			{
				GameInput.OnBindingsChanged -= clearCachedActions;
				Language.OnLanguageChanged -= clearCachedActions;
			}

			protected virtual void Start()
			{
				container = GetComponent<StorageContainer>();
			}

			public abstract void processActions();
		}

		abstract class StorageOpenAction : StorageAction
		{
			public override string actions =>
				_actions ??= HandReticle.main != null ?
					HandReticle.main.GetText(container.hoverText, true, GameInput.Button.LeftHand) : "";
		}

		[StorageHandler(TechType.SmallLocker)]
		class StorageRenameAction : StorageOpenAction
		{
			const GameInput.Button actionButton = GameInput.Button.RightHand;

			ColoredLabel label;

			protected override void Start()
			{
				base.Start();
				label = gameObject.GetComponent<IStorageLabel>()?.label;
			}

			public override string actions =>
				_actions ??= base.actions + (label == null || HandReticle.main == null ? "" :
					$"\n{HandReticle.main.GetText(label.stringEditLabel, true, actionButton)}");

			public override void processActions()
			{
				if (GameInput.GetButtonDown(actionButton) && label != null && Player.main != null)
					label.OnHandClick(Player.main.GetComponent<GUIHand>());
			}
		}

		[StorageHandler(TechType.LuggageBag)]
		[StorageHandler(TechType.SmallStorage)]
		class StoragePickupAction : StorageRenameAction
		{
			const GameInput.Button actionButton = GameInput.Button.AltTool;
			PickupableStorage storage;

			public override string actions
			{
				get
				{
					if (_actions == null)
					{
						if (storage?.pickupable == null || container == null || HandReticle.main == null)
							return _actions = base.actions;

						var techType = storage.pickupable.GetTechType();
						string packOrPick = storage.pickupable.usePackUpIcon ? LanguageCache.GetPackUpText(techType) : LanguageCache.GetPickupText(techType);
						string action = $"\n{HandReticle.main.GetText(packOrPick, false, actionButton)}";

						_actionDisabled = base.actions + $"<color=#888888>{action}</color>";
						_actions += action;
					}

					bool allowedToPickUp = storage?.pickupable != null && container != null && container.IsEmpty();
					return allowedToPickUp ? _actions : _actionDisabled;
				}
			}
			string _actionDisabled;

			protected override void Start()
			{
				base.Start();
				storage = gameObject.getParent()?.GetComponentInChildren<PickupableStorage>(true);
			}

			public override void processActions()
			{
				base.processActions();

				if (storage?.pickupable == null || !GameInput.GetButtonDown(actionButton) || Player.main == null)
					return;

				if (!Player.main.HasInventoryRoom(storage.pickupable))
					ErrorMessage.AddMessage(Language.main.Get("InventoryFull"));
				else
					storage.OnHandClick(Player.main.GetComponent<GUIHand>());
			}
		}
	}
}
