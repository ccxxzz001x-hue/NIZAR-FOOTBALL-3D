
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    public float kickForce = 12f;
    public float liftForce = 3f;
    public float maxSpeed = 25f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;
    }

    public void Kick(Vector3 direction, float power)
    {
        direction.y = 0f;
        direction.Normalize();

        rb.AddForce(
            direction * kickForce * power +
            Vector3.up * liftForce * power,
            ForceMode.Impulse
        );

        rb.linearVelocity = Vector3.ClampMagnitude(
            rb.linearVelocity, maxSpeed
        );
    }

    public void StopBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
