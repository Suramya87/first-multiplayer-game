using UnityEngine;

public class Player_control : MonoBehaviour
{
    public float motorForce = 100f;
    public float turnForce = 50f;
    public float maxSpeed = 19f;
    public float grip = 0.9f;
    // float speedFactor = rb.linearVelocity.magnitude / maxSpeed;

    Rigidbody rb;
    float moveInput;
    float turnInput;  
    // float speedFactor = rb.linearVelocity.magnitude / maxSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // adding mass the car
        rb.centerOfMass = new Vector3(0,-0.9f,0);

    }

    // Update is called once per frame
    void Update()
    {
      moveInput = Input.GetAxis("Vertical");
      turnInput = Input.GetAxis("Horizontal");   
    //   float speedFactor = rb.linearVelocity.magnitude / maxSpeed;
    }

    void FixedUpdate()
    {
        if(!isGrounded()) return;

            if(rb.linearVelocity.magnitude < maxSpeed)
            {
                rb.AddForce(transform.forward * moveInput * motorForce);
            }

            // float speedFactor = rb.velocity.magnitude / maxSpeed;
            float speed = rb.linearVelocity.magnitude;

            if (speed > 0.1f)
                {
                    float speedFactor = Mathf.Clamp01(speed / maxSpeed);
                    float turnAmount = turnInput * turnForce * speedFactor * Time.fixedDeltaTime;
                    rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turnAmount,0f));
                }
            Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);
            localVel.x *= grip;
            rb.linearVelocity = transform.TransformDirection(localVel);

    }
    bool isGrounded()
    {
        return Physics.Raycast(transform.position,-transform.up,1.1f);
    }
}
