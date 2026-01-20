// using UnityEngine;
// using UnityEngine.UI;
// using System.Collections;

// public class HealthBarController : MonoBehaviour
// {
//     public Image greenBar;
//     public Image pinkBar;
//     private int count = 0;

//     public int maxHealth = 4;
//     int currentHealth;

//     public float pinkSpeed = 1.5f;

//     Coroutine pinkRoutine;

//     void Start()
//     {
//         currentHealth = maxHealth;
//         greenBar.fillAmount = 1f;
//         pinkBar.fillAmount = 1f;
//     }

//     public void TakeDamage()
//     {
//         if (currentHealth <= 0) return;

//         currentHealth--;
//         count++;
//         Debug.Log(count+1);

//         float target = (float)currentHealth / maxHealth;
//         greenBar.fillAmount = target;

//         if (pinkRoutine != null)
//             StopCoroutine(pinkRoutine);

//         pinkRoutine = StartCoroutine(AnimatePink(target));
//     }

//     IEnumerator AnimatePink(float target)
//     {
//         yield return new WaitForSeconds(0.15f); 

//         while (pinkBar.fillAmount > target)
//         {
//             pinkBar.fillAmount = Mathf.MoveTowards(
//                 pinkBar.fillAmount,
//                 target,
//                 pinkSpeed * Time.deltaTime
//             );
//             yield return null;
//         }
//     }
// }


using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // <-- Needed for scene reload
using System.Collections;

public class HealthBarController : MonoBehaviour
{
    public Image greenBar;
    public Image pinkBar;
    public Slider staminaSlider;

    public int maxHealth = 8;  // Set to 8 for 8 hits
    private int currentHealth;

    public float pinkSpeed = 1.5f;

    private Coroutine pinkRoutine;

    void Start()
    {
        currentHealth = maxHealth;
        greenBar.fillAmount = 1f;
        pinkBar.fillAmount = 1f;
    }

    public void TakeDamage()
    {
        if (staminaSlider != null && staminaSlider.value <= 0f)
        return;
        if (currentHealth <= 0) return;

        currentHealth--;
        Debug.Log("Health: " + currentHealth);

        float target = (float)currentHealth / maxHealth;
        greenBar.fillAmount = target;

        if (pinkRoutine != null)
            StopCoroutine(pinkRoutine);

        pinkRoutine = StartCoroutine(AnimatePink(target));

        // Check if health is 0
        if (currentHealth <= 0)
        {
            StartCoroutine(RestartScene());
        }
    }

    IEnumerator AnimatePink(float target)
    {
        yield return new WaitForSeconds(0.15f);

        while (pinkBar.fillAmount > target)
        {
            pinkBar.fillAmount = Mathf.MoveTowards(
                pinkBar.fillAmount,
                target,
                pinkSpeed * Time.deltaTime
            );
            yield return null;
        }
    }

    IEnumerator RestartScene()
    {
        // Optional: add a short delay before restart
        yield return new WaitForSeconds(0.5f);

        // Reload the active scene
        SceneManager.LoadScene("SampleScene");
    }
}
