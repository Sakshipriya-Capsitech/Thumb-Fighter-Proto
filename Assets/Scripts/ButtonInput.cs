using UnityEngine;
using UnityEngine.UI;

public class ButtonInput : MonoBehaviour
{
    public Button button;          // Assign UI Button
    public KeyCode key;             // Assign Key (L, R, A, etc.)

    void Update()
    {
        if (Input.GetKeyDown(key))
        {
            button.onClick.Invoke();
        }
    }
}

