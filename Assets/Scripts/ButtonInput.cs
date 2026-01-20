// using UnityEngine;
// using UnityEngine.UI;

// public class ButtonInput : MonoBehaviour
// {
//     public Button button;          // Assign UI Button
//     public KeyCode key;             // Assign Key (L, R, A, etc.)

//     void Update()
//     {
//         if (Input.GetKeyDown(key))
//         {
//             button.onClick.Invoke();
//         }
//           if (Input.anyKeyDown)
//         Debug.Log("Key pressed");
//     }
// }

using UnityEngine;
using UnityEngine.UI;

public class ButtonInput : MonoBehaviour
{
    public MoveOnClick hand;
    public KeyCode key;
      //public HealthBarController opponentHealth;

    void Update()
    {
        if (Input.GetKeyDown(key))
        {
                      hand.RotateIn();
                     //opponentHealth.TakeDamage();
        }

        if (Input.GetKeyUp(key))
            hand.RotateOut();
    }
}
