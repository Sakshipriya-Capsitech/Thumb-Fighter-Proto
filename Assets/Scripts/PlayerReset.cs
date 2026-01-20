using UnityEngine;

public class PlayerReset : MonoBehaviour
{
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
    }

    public void ResetPosition()
    {
        transform.position = originalPosition;
    }


}
