using UnityEngine;
using System.Collections;

public class ButtonClashManager : MonoBehaviour
{
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.L;
    public PlayerReset leftPlayer;
     public PlayerReset rightPlayer;


    public HealthBarController leftHealth;
    public HealthBarController rightHealth;

    private float leftPressTime = -1f;
    private float rightPressTime = -1f;

    private bool clashResolved = false;
    void Update()
    {
        // Record first press times
        if (Input.GetKeyDown(leftKey))
            leftPressTime = Time.time;

        if (Input.GetKeyDown(rightKey))
            rightPressTime = Time.time;

        // If both have pressed and clash not resolved
        if (leftPressTime > 0 && rightPressTime > 0 && !clashResolved)
        {
            ResolveClash();
        }

            if (!Input.GetKey(leftKey) && !Input.GetKey(rightKey))
        {
            ResetClash();
        }

    }

    void ResolveClash()
    {
        clashResolved = true;

        if (leftPressTime < rightPressTime)
        {
            leftHealth.TakeDamage();
            leftPlayer.ResetPosition();
        }
        else if (rightPressTime < leftPressTime)
        {
            // Right pressed first → Right loses health
            rightHealth.TakeDamage();
             rightPlayer.ResetPosition();
        }
    }

    void ResetClash()
    {
        leftPressTime = -1f;
        rightPressTime = -1f;
        clashResolved = false;
    }
}
