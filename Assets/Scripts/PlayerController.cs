using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    // Modification: jump with Space, as long as the ball is touching the ground.
    public float jumpForce = 5f;

    private Rigidbody rb;
    private float movementX;
    private float movementY;
    private int count;
    private int totalPickUps;
    private bool jumpRequested;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        totalPickUps = GameObject.FindGameObjectsWithTag("PickUp").Length;
        winTextObject.SetActive(false);
        SetCountText();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed && IsGrounded())
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);

        if (jumpRequested)
        {
            jumpRequested = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!\nPress R to restart";
            Destroy(gameObject);
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count + " / " + totalPickUps;

        if (count >= totalPickUps)
        {
            winTextObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!\nPress R to restart";

            GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
    }

    bool IsGrounded()
    {
        // Slightly longer than the ball's radius; ignore the PickUp triggers.
        return Physics.Raycast(transform.position, Vector3.down, 0.6f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}
