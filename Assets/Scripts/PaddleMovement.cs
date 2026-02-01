using UnityEngine;

public class PaddleMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool canMove;
    private Vector3 startPos;

    [SerializeField] private float speed = 300f;
    [SerializeField] private float minY = -150f;
    [SerializeField] private float maxY = 80f;
    [SerializeField] private bool isLeftPaddle = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    void Update()
    {
        if (!canMove)
        {
            return;
        }

        float move = 0f;

        if (isLeftPaddle)
        {
            if (Input.GetKey(KeyCode.W)) move = 1;
            if (Input.GetKey(KeyCode.S)) move = -1;
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow)) move = 1;
            if (Input.GetKey(KeyCode.DownArrow)) move = -1;
        }

        Vector2 newPos = rb.position + Vector2.up * move * speed * Time.fixedDeltaTime;
        newPos.y = Mathf.Clamp(newPos.y, minY, maxY);
        rb.MovePosition(newPos);
    }

    public bool CanMove()
    {
        return canMove;
    }

    public void SetMove(bool canMove)
    {
        this.canMove = canMove;
    }

    public void Reset() {
        transform.position = startPos;
    }
}
