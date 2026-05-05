using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D body;
    public float jumpForce = 2f;
    public float jumpCooldown = 0.5f;
    private float jumpCooldownTimer = 0f;
    //public bool isGrounded;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");
        body.linearVelocity = new Vector2(move * 2f, body.linearVelocity.y);
    }

    void Update()
    {
        if (jumpCooldownTimer > 0f)
            jumpCooldownTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (jumpCooldownTimer <= 0f)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
                jumpCooldownTimer = jumpCooldown;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FireCoin"))
        {
            Destroy(other.gameObject);
        }

        if (other.CompareTag("SunCoin"))
        {
            Destroy(other.gameObject);
        }

        if (other.CompareTag("WaterCoin"))
        {
            Destroy(other.gameObject);
        }
    }
}