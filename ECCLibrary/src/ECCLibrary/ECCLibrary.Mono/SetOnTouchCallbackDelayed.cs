using System;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;

namespace ECCLibrary.Mono;

/// <summary>
/// Sets the <see cref="F:OnTouch.onTouch" /> callback in the Start method.
/// </summary>
public class SetOnTouchCallbackDelayed : MonoBehaviour
{
	private delegate void OnTouchCallback(Collider collider);

	/// <summary>
	/// Component to affect.
	/// </summary>
	public OnTouch onTouch;

	/// <summary>
	/// GameObject holding the callback component.
	/// </summary>
	public GameObject callbackGameObject;

	/// <summary>
	/// Callback method type name.
	/// </summary>
	public string callbackTypeName;

	/// <summary>
	/// Callback method name.
	/// </summary>
	public string callbackMethodName;

	private void Start()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		OnTouch.OnTouchEvent val = new OnTouch.OnTouchEvent();
		UnityAction<Collider> callbackAction = GetCallbackAction();
		if (callbackAction != null)
		{
			((UnityEvent<Collider>)(object)val).AddListener(callbackAction);
			onTouch.onTouch = val;
		}
	}

	private UnityAction<Collider> GetCallbackAction()
	{
		Component[] components = callbackGameObject.GetComponents<Component>();
		foreach (Component val in components)
		{
			if (((object)val).GetType().Name == callbackTypeName)
			{
				Delegate action = Delegate.CreateDelegate(typeof(OnTouchCallback), val, callbackMethodName);
				return delegate(Collider collider)
				{
					action.Method.Invoke(action.Target, new object[1] { collider });
				};
			}
		}
		ECCPlugin.logger.LogError((object)$"Error in SetOnTouchCallbackDelayed.GetCallbackAction: Failed to find correct OnTouch target! Search parameters: {callbackGameObject}, {callbackTypeName}, {callbackMethodName}.");
		return null;
	}
}
