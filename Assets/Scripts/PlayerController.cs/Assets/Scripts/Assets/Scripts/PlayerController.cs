
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;

    private Rigidbody rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    public void SetMovement(Vector2 input)
    {
        movement = Vector2.ClampMagnitude(input, 1f);
    }

    void FixedUpdate()
    {
        Vector3 direction = new Vector3(
            movement.x, 0f, movement.y
        );

        rb.MovePosition(
            rb.position + direction * moveSpeed * Time.fixedDeltaTime
        );

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(
                rb.rotation, target,
                rotationSpeed * Time.fixedDeltaTime
            ));
        }
    }
}
