using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D body;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Horizontal");
        Debug.Log(move); // IMPORTANT
        body.linearVelocity = new Vector2(move * 10f, body.linearVelocity.y);
    }
}
