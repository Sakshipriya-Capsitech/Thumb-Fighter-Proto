using UnityEngine;
using System.Collections;

public class MoveOnClick : MonoBehaviour
{
    public float rotationAngle = 70f;   // base rotation
    public float duration = 0.02f;      // total time for rotate there and back (very fast!)

    private Quaternion originalRotation;

    void Start()
    {
        originalRotation = transform.rotation;

        // Determine rotation direction based on GameObject name
        if (gameObject.name == "LeftHand")
            rotationAngle = -Mathf.Abs(rotationAngle);
        else if (gameObject.name == "RightHand")
            rotationAngle = Mathf.Abs(rotationAngle);
        else
            Debug.LogWarning("GameObject name should be LeftHand or RightHand");
    }

    public void RotateAndReturn()
    {
        StopAllCoroutines();
        StartCoroutine(RotateCoroutine());
    }

    private IEnumerator RotateCoroutine()
    {
        Quaternion targetRotation = Quaternion.Euler(0, 0, rotationAngle);
        float halfDuration = duration / 2f;
        float elapsed = 0f;

        // Rotate to target with smooth easing
        while (elapsed < halfDuration)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / halfDuration);
            transform.rotation = Quaternion.Lerp(originalRotation, targetRotation, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = targetRotation;

        // Rotate back with smooth easing
        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / halfDuration);
            transform.rotation = Quaternion.Lerp(targetRotation, originalRotation, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.rotation = originalRotation; // exact original rotation
    }
}
