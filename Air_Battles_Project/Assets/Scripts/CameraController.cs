using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform playerPos;

    private void Update()
    {
        transform.position = playerPos.position;
    }
}
