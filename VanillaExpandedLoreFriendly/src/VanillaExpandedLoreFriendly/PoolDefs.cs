using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public static class PoolDefs
{
	[CompilerGenerated]
	private sealed class _003CIPoolObjectLifetime_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PoolObject poolObject;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CIPoolObjectLifetime_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = poolObject.assignedPool.objectLifeTimeDelay;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if ((poolObject) != null && poolObject.gameObject.activeSelf)
				{
					poolObject.AddObjectToPool();
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static Dictionary<string, PoolContainer> pools = new Dictionary<string, PoolContainer>();

	public static void AddObjectToPool(this PoolObject poolObject)
	{
		poolObject.gameObject.SetActive(false);
		PoolContainer assignedPool = poolObject.assignedPool;
		assignedPool.poolObjects.Enqueue(poolObject);
		int num = assignedPool.activeObjects.IndexOf(poolObject);
		if (num != -1)
		{
			assignedPool.activeObjects.Remove(poolObject);
		}
		poolObject.StopPoolObjectLifetimeCoroutine();
	}

	public static void StartPoolObjectLifetimeCoroutine(this PoolObject poolObject)
	{
		if (poolObject.assignedPool.objectLifetime != -1f)
		{
			poolObject.StopPoolObjectLifetimeCoroutine();
			poolObject.coroutine_lifeTime = poolObject.StartCoroutine(IPoolObjectLifetime(poolObject));
		}
	}

	public static void StopPoolObjectLifetimeCoroutine(this PoolObject poolObject)
	{
		Coroutine coroutine_lifeTime = poolObject.coroutine_lifeTime;
		if (coroutine_lifeTime != null)
		{
			poolObject.StopCoroutine(coroutine_lifeTime);
			poolObject.coroutine_lifeTime = null;
		}
	}

	public static PoolObject TakeObjectFromPool(this PoolContainer pool, Vector3 position, Quaternion rotation, object[] params_onPoolObjectTake = null)
	{
		List<PoolObject> activeObjects = pool.activeObjects;
		Queue<PoolObject> poolObjects = pool.poolObjects;
		if (poolObjects.Count == 0)
		{
			switch (pool.takeAction)
			{
			case PoolObjectTakeAction.REUSE_OLD_IF_MAX_REACHED:
				if (activeObjects.Count > 0)
				{
					activeObjects[0].AddObjectToPool();
					return pool.TakeObjectFromPool(position, rotation);
				}
				break;
			case PoolObjectTakeAction.CREATE_NEW_IF_MAX_REACHED:
				CreatePoolObject(pool.prefab, pool, pool.poolObjects.Count + 1, pool.params_onObjectCreate);
				return pool.TakeObjectFromPool(position, rotation);
			}
			return null;
		}
		PoolObject poolObject = poolObjects.Dequeue();
		Transform transform = poolObject.transform;
		transform.position = position;
		transform.rotation = rotation;
		poolObject.gameObject.SetActive(true);
		pool.activeObjects.Add(poolObject);
		pool.onPoolObjectTake?.Invoke(poolObject, params_onPoolObjectTake);
		return poolObject;
	}

	[IteratorStateMachine(typeof(_003CIPoolObjectLifetime_003Ed__5))]
	public static IEnumerator IPoolObjectLifetime(PoolObject poolObject)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIPoolObjectLifetime_003Ed__5(0)
		{
			poolObject = poolObject
		};
	}

	public static void CreatePool(string poolName, GameObject prefab, int size, float objectLifetime = -1f, PoolObjectTakeAction takeAction = PoolObjectTakeAction.REUSE_OLD_IF_MAX_REACHED, Type objectType = null, Action<PoolObject, object[]> onPoolObjectCreate = null, Action<PoolObject, object[]> onPoolObjectTake = null, object[] params_onObjectCreate = null)
	{
		if (objectType == null)
		{
			objectType = typeof(PoolObject);
		}
		PoolContainer poolContainer = new PoolContainer
		{
			prefab = prefab,
			size = size,
			objectLifetime = objectLifetime,
			objectLifeTimeDelay = ((objectLifetime == -1f) ? ((WaitForSeconds)null) : new WaitForSeconds(objectLifetime)),
			takeAction = takeAction,
			objectType = objectType,
			onPoolObjectCreate = onPoolObjectCreate,
			onPoolObjectTake = onPoolObjectTake,
			params_onObjectCreate = params_onObjectCreate
		};
		pools.Add(poolName, poolContainer);
		string name = prefab.name;
		for (int i = 0; i < size; i++)
		{
			CreatePoolObject(prefab, poolContainer, i, poolContainer.params_onObjectCreate);
		}
	}

	public static PoolObject CreatePoolObject(GameObject prefab, PoolContainer pool, int i, object[] onPoolObjectCreateParams = null)
	{
		PoolObject poolObject = Object.Instantiate<GameObject>(prefab).AddComponent(pool.objectType) as PoolObject;
		string name = prefab.name;
		poolObject.assignedPool = pool;
		poolObject.name = $"po_{name}[{i + 1}]";
		Object.DontDestroyOnLoad((poolObject));
		if (pool.onPoolObjectCreate != null)
		{
			pool.onPoolObjectCreate(poolObject, onPoolObjectCreateParams);
		}
		poolObject.AddObjectToPool();
		return poolObject;
	}
}
