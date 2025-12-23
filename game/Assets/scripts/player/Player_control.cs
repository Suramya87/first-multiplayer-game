using UnityEngine;
using Unity.Netcode;

public class Player_control : NetworkBehaviour
{
    public float motorForce = 100f;
    public float turnForce = 50f;
    public float maxSpeed = 19f;
    public float grip = 0.9f;

    Rigidbody rb;

    float moveInput;
    float turnInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.9f, 0);
    }

    void Update()
    {
        if (!IsOwner) return;

        float move = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");

        SendInputServerRpc(move, turn);
    }

    [ServerRpc]
    void SendInputServerRpc(float move, float turn)
    {
        moveInput = move;
        turnInput = turn;
    }

    void FixedUpdate()
    {
        if (!IsServer) return;
        if (!IsGrounded()) return;

        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(transform.forward * moveInput * motorForce);
        }

        float speed = rb.linearVelocity.magnitude;

        if (speed > 0.1f)
        {
            float speedFactor = Mathf.Clamp01(speed / maxSpeed);
            float turnAmount = turnInput * turnForce * speedFactor * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turnAmount, 0f));
        }

        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
        localVel.x *= grip;
        rb.linearVelocity = transform.TransformDirection(localVel);
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, -transform.up, 1.1f);
    }
}
