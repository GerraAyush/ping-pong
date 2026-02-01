using UnityEngine;

using PongGame;

public class GoalZone : MonoBehaviour
{
    private Boundary boundary;
    [SerializeField] private GameObject goalBlastPrefab;

    void Start()
    {
        boundary = GetComponentInParent<Boundary>();
    }

    public void Flash()
    {
        boundary.Flash();
    }    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball"))
            return;

        Vector2 contactPoint = other.ClosestPoint(transform.position);
        Instantiate(goalBlastPrefab, contactPoint, Quaternion.identity);
    }
}