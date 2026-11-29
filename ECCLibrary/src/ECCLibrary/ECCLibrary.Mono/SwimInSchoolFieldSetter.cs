using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary.Mono;

internal class SwimInSchoolFieldSetter : MonoBehaviour
{
	public SwimInSchool behaviour;

	public float breakDistance;

	public float percentFindLeaderRespond;

	public float chanceLoseLeader;

	private void Start()
	{
		if ((Object)(object)behaviour != (Object)null)
		{
			PrivateAccess.SwimInSchoolBreakDistance(behaviour) = breakDistance;
			PrivateAccess.SwimInSchoolFindLeaderRespond(behaviour) = percentFindLeaderRespond;
			PrivateAccess.SwimInSchoolChanceLoseLeader(behaviour) = chanceLoseLeader;
		}
	}
}
