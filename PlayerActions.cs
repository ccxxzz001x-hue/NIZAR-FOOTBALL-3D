
using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    public PlayerController player;
    public BallController ball;

    public float passPower = 0.65f;
    public float shootPower = 1.4f;
    public float kickRange = 2f;
    public float sprintSpeed = 9f;

    private float normalSpeed;

    void Start()
    {
        if (player != null)
            normalSpeed = player.moveSpeed;
    }

    public void Pass()
    {
        KickBall(passPower);
    }

    public void Shoot()
    {
        KickBall(shootPower);
    }

    void KickBall(float power)
    {
        if (player == null || ball == null)
            return;

        float distance = Vector3.Distance(
            player.transform.position,
            ball.transform.position
        );

        if (distance > kickRange)
            return;

        ball.Kick(player.transform.forward, power);
    }

    public void StartSprint()
    {
        if (player != null)
            player.moveSpeed = sprintSpeed;
    }

    public void StopSprint()
    {
        if (player != null)
            player.moveSpeed = normalSpeed;
    }
}
