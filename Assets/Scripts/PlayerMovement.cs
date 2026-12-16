using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float movementSpeed = 500f;
    private Rigidbody2D rigidbody2D;
    private Vector2 movement;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float ruchX = Input.GetAxisRaw("Horizontal");
        float ruchY = Input.GetAxisRaw("Vertical");

        // unikniêcie szybszego ruchu po skosie
        movement = new Vector2(ruchX, ruchY).normalized;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Wyjœcie z gry");
        }
    }

    void FixedUpdate()
    {
        rigidbody2D.linearVelocity = movement * movementSpeed;
    }
}
