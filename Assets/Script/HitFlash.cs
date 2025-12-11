using UnityEngine;

public class HitFlash : MonoBehaviour
{
    SpriteRenderer sr;
    Color originalColor;

    public float flashDuration = 0.1f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    System.Collections.IEnumerator FlashRoutine()
    {
        sr.color = Color.purple;
        yield return new WaitForSeconds(flashDuration);
        sr.color = originalColor;
    }
}
