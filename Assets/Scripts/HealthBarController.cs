using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HealthBarController : MonoBehaviour
{
    public Image greenBar;
    public Image pinkBar;
    private int count = 0;

    public int maxHealth = 4;
    int currentHealth;

    public float pinkSpeed = 1.5f;

    Coroutine pinkRoutine;

    void Start()
    {
        currentHealth = maxHealth;
        greenBar.fillAmount = 1f;
        pinkBar.fillAmount = 1f;
    }

    public void TakeDamage()
    {
        if (currentHealth <= 0) return;

        currentHealth--;
        Debug.Log(count+1);

        float target = (float)currentHealth / maxHealth;
        greenBar.fillAmount = target;

        if (pinkRoutine != null)
            StopCoroutine(pinkRoutine);

        pinkRoutine = StartCoroutine(AnimatePink(target));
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
}
