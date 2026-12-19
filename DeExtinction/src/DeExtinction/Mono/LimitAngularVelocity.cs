using UnityEngine;

namespace DeExtinction.Mono;

public class LimitAngularVelocity : MonoBehaviour
{
    public float maxAngularVelocity = 1f;

    private void Start()
    {
        GetComponent<Rigidbody>().maxAngularVelocity = maxAngularVelocity;
    }
}
