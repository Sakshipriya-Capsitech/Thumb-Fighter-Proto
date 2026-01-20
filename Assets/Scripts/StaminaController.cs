using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    public MoveOnClick hand;
    public Slider slider;
    [Header("Settings")]
    public float drainRate = 0.5f;  
    public float regenRate = 0.3f;

    private float currentValue;

    void Start()
    {
        if (slider != null)
        {
            currentValue = 1f;
            slider.value = currentValue;
        }
    }

    void Update()
    {
        if (slider == null || hand == null) return;

        // Drain stamina while hand is rotated (attacking)
        if (IsHandRotated())
        {
            currentValue -= drainRate * Time.deltaTime;
        }
        else
        {
            // Optional: regen when not rotated
            currentValue += regenRate * Time.deltaTime;
        }

        // Clamp between 0 and 1
        currentValue = Mathf.Clamp01(currentValue);

        // Update slider
        slider.value = currentValue;
        if (hand.isRotated)
    currentValue -= drainRate * Time.deltaTime;
else
    currentValue += regenRate * Time.deltaTime;
    }

    bool IsHandRotated()
    {
        return Quaternion.Angle(hand.transform.rotation, hand.transform.rotation) > 0.01f;
    }
}
