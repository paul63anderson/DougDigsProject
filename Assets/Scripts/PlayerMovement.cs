using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D body;

    public float jumpForce = 10f;
    private bool isGrounded;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");
        Debug.Log(move); // IMPORTANT
        body.linearVelocity = new Vector2(move * 10f, body.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
