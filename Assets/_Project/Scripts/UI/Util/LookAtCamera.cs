using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    void Start()
    {
        transform.forward = Camera.main.transform.forward;
    }
}
