using System.Collections;

using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool launched = false;
    private Vector3 startPos;
    private Vector3 startScale;
    private GameManager gameManager;

    [SerializeField] private float speed = 18f;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;

        gameManager = GameManager.GetInstance();
        startPos = transform.position;
        startScale = transform.localScale;
    }

    public void Launch()
    {
        if (!launched)
        {
            launched = true;

            Vector2 direction = new Vector2(
                Random.Range(-1f, 1f),
                Random.Range(-0.5f, 0.5f)
            ).normalized;

            rb.linearVelocity = direction * speed;
        }
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
        launched = false;
    }

    public void Reset(bool zoomIn)
    {
        Stop();
        transform.position = startPos;
        if (zoomIn) StartCoroutine(ZoomIn());
    }

    IEnumerator ZoomIn()
    {
        transform.localScale = Vector3.one * 10f;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.one * 10f, startScale, t);
            yield return null;
        }
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("LeftGoal"))
        {
            gameManager.Scored(false);
        }
        else if (collider.CompareTag("RightGoal"))
        {
            gameManager.Scored(true);
        }
    }
}
