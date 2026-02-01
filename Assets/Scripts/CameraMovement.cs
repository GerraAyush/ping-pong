using System.Collections;

using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private Vector3 originalPos;

    public void Awake()
    {
        originalPos = this.transform.position;
    }

    public IEnumerator Shake(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            this.transform.position = originalPos + (Vector3)Random.insideUnitCircle * magnitude;
            yield return null;
            elapsed += Time.deltaTime;
        }

        transform.position = originalPos;
    }
}