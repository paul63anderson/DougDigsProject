using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D body;
    public float jumpForce = 10;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");
        Debug.Log(move); // IMPORTANT
        body.linearVelocity = new Vector2(move * 2f, body.linearVelocity.y);

        if(Input.GetButtonDown("Jump"))
        {
            body.AddForce(new Vector2(body.linearVelocityY, jumpForce));
        }
    }
}
