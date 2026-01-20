
// using UnityEngine;
// using System.Collections;

// public class MoveOnClick : MonoBehaviour
// {
//     public float rotationAngle = 70f;
//     public float duration = 0.02f;
//     private bool canTakeDamage = true;
//      public float damageCooldown = 0.3f;


//     public HealthBarController healthBar; // assign the hand's health bar in Inspector

//     private Quaternion originalRotation;

//     void Start()
//     {
//         originalRotation = transform.rotation;

//         if (gameObject.name == "LeftHand")
//             rotationAngle = -Mathf.Abs(rotationAngle);
//         else if (gameObject.name == "RightHand")
//             rotationAngle = Mathf.Abs(rotationAngle);
//     }

//     public void RotateAndReturn()
//     {
//         StopAllCoroutines();
//         StartCoroutine(RotateCoroutine());
//     }

//     private IEnumerator RotateCoroutine()
//     {
//         Quaternion targetRotation = Quaternion.Euler(0, 0, rotationAngle);
//         float halfDuration = duration / 2f;
//         float elapsed = 0f;

//         // Rotate forward
//         while (elapsed < halfDuration)
//         {
//             float t = Mathf.SmoothStep(0f, 1f, elapsed / halfDuration);
//             transform.rotation = Quaternion.Lerp(originalRotation, targetRotation, t);
//             elapsed += Time.deltaTime;
//             yield return null;
//         }

//         transform.rotation = targetRotation;

//         // Rotate back
//         elapsed = 0f;
//         while (elapsed < halfDuration)
//         {
//             float t = Mathf.SmoothStep(0f, 1f, elapsed / halfDuration);
//             transform.rotation = Quaternion.Lerp(targetRotation, originalRotation, t);
//             elapsed += Time.deltaTime;
//             yield return null;
//         }

//         transform.rotation = originalRotation;
//     }

//     // Collision detection
//     // private void OnTriggerEnter2D(Collider2D other)
//     // {
//     //     // Check if other object is a hand
//     //     MoveOnClick otherHand = other.GetComponent<MoveOnClick>();
//     //     if (otherHand != null)
//     //     {
//     //         // Determine which hand is lower
//     //         if (transform.position.y < other.transform.position.y)
//     //         {
//     //             // This hand is lower → take damage
//     //             if (healthBar != null)
//     //                 healthBar.TakeDamage();
//     //         }
//     //     }
//     // }

//     private void OnTriggerEnter2D(Collider2D other)
// {
//     MoveOnClick otherHand = other.GetComponent<MoveOnClick>();
//     if (otherHand == null) return;

//     // If this hand is LOWER, it takes damage
//     if (transform.position.y < other.transform.position.y)
//     {
//         TryTakeDamage();
//     }
// }


// void TryTakeDamage()
// {
//     if (!canTakeDamage) return;

//     canTakeDamage = false;

//     if (healthBar != null)
//         healthBar.TakeDamage();

//     Invoke(nameof(ResetDamage), damageCooldown);
// }

// void ResetDamage()
// {
//     canTakeDamage = true;
// }

// }


using UnityEngine;
using System.Collections;

public class MoveOnClick : MonoBehaviour
{

    public float rotationAngle = 70f;
    public float duration = 0.1f;
    [HideInInspector] public bool isRotated = false;
  
    private bool canTakeDamage = true;
    public float damageCooldown = 0.3f;

    public HealthBarController healthBar;

    private Quaternion originalRotation;
    private Quaternion attackRotation;
    private Coroutine rotateRoutine;
    public Quaternion OriginalRotation { get; private set; }

     public delegate void HandCollisionHandler(MoveOnClick self, MoveOnClick other);
    public event HandCollisionHandler OnHandCollide;


    void Start()
    {
        originalRotation = transform.rotation;
         OriginalRotation = transform.rotation;

        if (gameObject.name == "LeftHand")
            rotationAngle = -Mathf.Abs(rotationAngle);
        else if (gameObject.name == "RightHand")
            rotationAngle = Mathf.Abs(rotationAngle);

        attackRotation = Quaternion.Euler(0, 0, rotationAngle);
    }

    public void RotateIn()
    {
        isRotated = true;
        StartRotate(attackRotation);
    }

    public void RotateOut()
    {
        
        isRotated = false;
        StartRotate(originalRotation);
    }

    void StartRotate(Quaternion target)
    {
        if (rotateRoutine != null)
            StopCoroutine(rotateRoutine);

        rotateRoutine = StartCoroutine(RotateTo(target));
    }

    IEnumerator RotateTo(Quaternion target)
    {
        Quaternion start = transform.rotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.rotation = Quaternion.Lerp(start, target, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = target;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        MoveOnClick otherHand = other.GetComponent<MoveOnClick>();
        if (otherHand == null) return;

        if (transform.position.y < other.transform.position.y)
            TryTakeDamage();
    }



    void TryTakeDamage()
    {
        if (!canTakeDamage) return;

        canTakeDamage = false;

        if (healthBar != null)
            healthBar.TakeDamage();

        Invoke(nameof(ResetDamage), damageCooldown);
    }

    void ResetDamage()
    {
        canTakeDamage = true;
    }
}
