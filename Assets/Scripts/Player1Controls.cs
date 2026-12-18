using UnityEngine;
using UnityEngine.InputSystem;

public class Player1Controls : MonoBehaviour
{
    public float speed = 5f;
    public float yLimits = 4.2f;
    private float currentDirection = 0f;
    private Rigidbody2D rb;
    void Start() // initializes the rigidbody
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()  // reads keys
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {
            currentDirection = 1f;
        }
        else if (Keyboard.current.downArrowKey.isPressed)
        {
            currentDirection = -1f;
        }
        else
        {
            currentDirection = 0f;
        }
    }

    void FixedUpdate() // moves player
    {
        float distance = currentDirection * speed * Time.fixedDeltaTime;
        float newY = Mathf.Clamp(rb.position.y + distance, -yLimits, yLimits);
        Vector2 target = new Vector2(rb.position.x, newY);
        rb.MovePosition(target);
    }
}
