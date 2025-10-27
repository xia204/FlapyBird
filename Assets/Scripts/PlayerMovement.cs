using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    Rigidbody2D rb;
    private float yInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        yInput = Input.GetAxisRaw("Vertical");
        rb.AddForce(new Vector2(0f, speed * yInput));

    }

    private void FixedUpdated()
    {
    }
}