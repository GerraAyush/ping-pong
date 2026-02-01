using System.Collections;

using UnityEngine;

using PongGame;

public class Boundary : MonoBehaviour
{
    private Color original;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        original = spriteRenderer.color;
    }

    public void Flash()
    {
        StartCoroutine(FlashRed());
    }

    IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitUntil(GameManager.HasCountDownBegun);
        spriteRenderer.color = original;
    }
}