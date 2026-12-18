using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class PoolContainer
{
	public GameObject prefab;

	public int size;

	public PoolObjectTakeAction takeAction;

	public float objectLifetime = -1f;

	public WaitForSeconds objectLifeTimeDelay;

	public Type objectType;

	public Queue<PoolObject> poolObjects = new Queue<PoolObject>();

	public Action<PoolObject, object[]> onPoolObjectCreate;

	public object[] params_onObjectCreate;

	public Action<PoolObject, object[]> onPoolObjectTake;

	public List<PoolObject> activeObjects = new List<PoolObject>();
}
